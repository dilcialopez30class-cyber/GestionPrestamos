using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    /// <summary>
    /// Operaciones financieras centralizadas (pagos, mora y abonos a capital).
    /// Todas reciben la conexión y la transacción del llamador para que el
    /// formulario controle COMMIT / ROLLBACK y para poder probarlas de forma
    /// aislada sobre una base de datos de pruebas.
    ///
    /// Regla de saldo usada en todo el sistema:
    ///   Pendiente cuota = (capital - capitalPagado)
    ///                   + (interes - interesPagado)
    ///                   + (seguro  - seguroPagado)
    ///                   + (gastoCierre - gastoCierrePagado)
    ///                   + (moraAcumulada - moraPagada)
    /// El campo PrestamosCuotas.balance guarda exactamente ese pendiente.
    /// Prestamo.capitalPendiente guarda SOLO capital pendiente.
    /// </summary>
    public static class FinanzasService
    {
        public const decimal Tolerancia = 0.005m;
        private static int _secuenciaRecibo;

        // =================================================================
        //  CONSULTAS DE SALDO
        // =================================================================
        public static decimal ObtenerPendienteTotal(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            return EsSaldoFijo(cn, tx, idPrestamo)
                ? ObtenerPendienteSaldoFijo(cn, tx, idPrestamo)
                : ObtenerPendienteEnCuotas(cn, tx, idPrestamo);
        }

        private static decimal ObtenerPendienteEnCuotas(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            const string sql = @"
SELECT ISNULL(SUM(ROUND(
       (ISNULL(capital,0)      - ISNULL(capitalPagado,0))
     + (ISNULL(interes,0)      - ISNULL(interesPagado,0))
     + (ISNULL(seguro,0)       - ISNULL(seguroPagado,0))
     + (ISNULL(gastoCierre,0)  - ISNULL(gastoCierrePagado,0))
     + (ISNULL(moraAcumulada,0)- ISNULL(moraPagada,0)), 2)), 0)
FROM PrestamosCuotas
WHERE idPrestamo = @id AND estado <> 'Cancelada'";
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o);
            }
        }

        /// <summary>
        /// Saldo cobrable hasta una fecha, incluidos todos los conceptos y las
        /// cuotas virtuales de saldo fijo que vencen dentro del período.
        /// </summary>
        public static decimal ObtenerPendienteHastaFecha(SqlConnection cn, SqlTransaction tx,
            int idPrestamo, DateTime fechaCorte)
        {
            const string sql = @"
SELECT ISNULL(SUM(ROUND(
       (ISNULL(capital,0)      - ISNULL(capitalPagado,0))
     + (ISNULL(interes,0)      - ISNULL(interesPagado,0))
     + (ISNULL(seguro,0)       - ISNULL(seguroPagado,0))
     + (ISNULL(gastoCierre,0)  - ISNULL(gastoCierrePagado,0))
     + (ISNULL(moraAcumulada,0)- ISNULL(moraPagada,0)), 2)), 0)
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado<>'Cancelada' AND fechaPago<=@corte";
            decimal total;
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                cmd.Parameters.AddWithValue("@corte", fechaCorte.Date);
                object valor = cmd.ExecuteScalar();
                total = valor == null || valor == DBNull.Value ? 0m : Convert.ToDecimal(valor);
            }

            if (EsSaldoFijo(cn, tx, idPrestamo))
            {
                foreach (var cuota in CalcularCuotasNoGeneradasSaldoFijo(cn, tx, idPrestamo))
                    if (cuota.FechaPago.Date <= fechaCorte.Date) total += cuota.ValorCuota;
            }
            return AmortizacionService.Redondear(total);
        }

        /// <summary>
        /// Materializa el resto del cronograma solamente al liquidar por
        /// renovación. Los cobros normales conservan la generación progresiva.
        /// </summary>
        public static void MaterializarCuotasSaldoFijo(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            if (tx == null) throw new InvalidOperationException("La liquidación requiere una transacción activa.");
            if (!EsSaldoFijo(cn, tx, idPrestamo)) return;

            foreach (var c in CalcularCuotasNoGeneradasSaldoFijo(cn, tx, idPrestamo))
            {
                using (var cmd = new SqlCommand(@"
INSERT INTO PrestamosCuotas
(idPrestamo,numeroCuota,fechaPago,capital,interes,seguro,gastoCierre,moraAcumulada,moraPeriodos,
 valorCuota,capitalPagado,interesPagado,seguroPagado,moraPagada,gastoCierrePagado,balance,estado)
VALUES (@idPrestamo,@numero,@fecha,@capital,@interes,@seguro,@gasto,0,0,@valor,0,0,0,0,0,@balance,'Pendiente');", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@idPrestamo", idPrestamo);
                    cmd.Parameters.AddWithValue("@numero", c.NumeroCuota);
                    cmd.Parameters.AddWithValue("@fecha", c.FechaPago.Date);
                    cmd.Parameters.AddWithValue("@capital", c.Capital);
                    cmd.Parameters.AddWithValue("@interes", c.Interes);
                    cmd.Parameters.AddWithValue("@seguro", c.Seguro);
                    cmd.Parameters.AddWithValue("@gasto", c.GastoCierre);
                    cmd.Parameters.AddWithValue("@valor", c.ValorCuota);
                    cmd.Parameters.AddWithValue("@balance", c.ValorCuota);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static decimal ObtenerCapitalPendiente(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            if (EsSaldoFijo(cn, tx, idPrestamo))
            {
                using (var cmd = new SqlCommand(
                    "SELECT ISNULL(capitalPendiente,0) FROM Prestamo WHERE idPrestamo=@id", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", idPrestamo);
                    object o = cmd.ExecuteScalar();
                    return o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o);
                }
            }
            return ObtenerCapitalEnCuotas(cn, tx, idPrestamo);
        }

        private static decimal ObtenerCapitalEnCuotas(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            const string sql = @"
SELECT ISNULL(SUM(ROUND(ISNULL(capital,0) - ISNULL(capitalPagado,0), 2)), 0)
FROM PrestamosCuotas
WHERE idPrestamo = @id AND estado <> 'Cancelada'";
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o);
            }
        }

        public static decimal ObtenerMoraPendiente(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            const string sql = @"
SELECT ISNULL(SUM(ROUND(ISNULL(moraAcumulada,0) - ISNULL(moraPagada,0), 2)), 0)
FROM PrestamosCuotas
WHERE idPrestamo = @id AND estado <> 'Cancelada'";
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o);
            }
        }

        /// <summary>
        /// Recalcula balance y estado de una cuota a partir de sus componentes.
        /// No toca cuotas Canceladas.
        /// </summary>
        public static void RecalcularCuota(SqlConnection cn, SqlTransaction tx, int idCuota)
        {
            const string sql = @"
UPDATE PrestamosCuotas SET
    balance = ROUND(
        (ISNULL(capital,0)      - ISNULL(capitalPagado,0))
      + (ISNULL(interes,0)      - ISNULL(interesPagado,0))
      + (ISNULL(seguro,0)       - ISNULL(seguroPagado,0))
      + (ISNULL(gastoCierre,0)  - ISNULL(gastoCierrePagado,0))
      + (ISNULL(moraAcumulada,0)- ISNULL(moraPagada,0)), 2),
    estado = CASE
        WHEN (ISNULL(capital,0)      - ISNULL(capitalPagado,0))
           + (ISNULL(interes,0)      - ISNULL(interesPagado,0))
           + (ISNULL(seguro,0)       - ISNULL(seguroPagado,0))
           + (ISNULL(gastoCierre,0)  - ISNULL(gastoCierrePagado,0))
           + (ISNULL(moraAcumulada,0)- ISNULL(moraPagada,0)) <= 0.005 THEN 'Pagada'
        WHEN fechaPago < CAST(GETDATE() AS DATE) THEN 'Vencida'
        WHEN (ISNULL(capitalPagado,0) + ISNULL(interesPagado,0)
            + ISNULL(seguroPagado,0)  + ISNULL(moraPagada,0)
            + ISNULL(gastoCierrePagado,0)) > 0 THEN 'Parcial'
        ELSE 'Pendiente'
    END
WHERE idCuota = @id AND estado <> 'Cancelada'";
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idCuota);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Recalcula el capital pendiente del préstamo a partir de sus cuotas y
        /// actualiza el estado macro (Saldado cuando no queda nada pendiente).
        /// Devuelve el capital pendiente resultante.
        /// </summary>
        public static decimal ActualizarEstadoPrestamo(SqlConnection cn, SqlTransaction tx, int idPrestamo, int idUsuario,
            decimal? capitalPosterior = null)
        {
            decimal capital = capitalPosterior.HasValue
                ? capitalPosterior.Value
                : (EsSaldoFijo(cn, tx, idPrestamo)
                    ? ObtenerCapitalPendiente(cn, tx, idPrestamo)
                    : ObtenerCapitalEnCuotas(cn, tx, idPrestamo));
            using (var cmdCapital = new SqlCommand(
                "UPDATE Prestamo SET capitalPendiente=@cap WHERE idPrestamo=@id", cn, tx))
            {
                cmdCapital.Parameters.AddWithValue("@cap", capital <= Tolerancia ? 0m : capital);
                cmdCapital.Parameters.AddWithValue("@id", idPrestamo);
                cmdCapital.ExecuteNonQuery();
            }
            decimal pendiente = ObtenerPendienteTotal(cn, tx, idPrestamo);

            string estadoActual;
            using (var cmd = new SqlCommand("SELECT ISNULL(estado,'') FROM Prestamo WHERE idPrestamo=@id", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                estadoActual = Convert.ToString(cmd.ExecuteScalar());
            }

            // Los préstamos cerrados por renovación/cancelación conservan su estado.
            string nuevoEstado;
            if (estadoActual == "Renovado" || estadoActual == "Cancelado")
                nuevoEstado = estadoActual;
            else if (pendiente <= Tolerancia && capital <= Tolerancia)
                nuevoEstado = "Saldado";
            else
                nuevoEstado = "Activo";

            using (var cmd = new SqlCommand(@"
UPDATE Prestamo SET
    capitalPendiente = @cap,
    estado = @estado,
    fechaModificacion = GETDATE(),
    idUsuarioModificacion = @usuario
WHERE idPrestamo = @id", cn, tx))
            {
                cmd.Parameters.AddWithValue("@cap", capital <= Tolerancia ? 0m : capital);
                cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@usuario", idUsuario > 0 ? (object)idUsuario : DBNull.Value);
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                cmd.ExecuteNonQuery();
            }
            return capital <= Tolerancia ? 0m : capital;
        }

        // =================================================================
        //  PAGO NORMAL
        // =================================================================
        public static int AplicarPagoNormal(SqlConnection cn, SqlTransaction tx, int idPrestamo,
            DateTime fechaPago, decimal monto, int idUsuario, out decimal balancePosterior)
        {
            ValidarOperacion(cn, tx, fechaPago);
            monto = AmortizacionService.Redondear(monto);
            if (monto <= 0) throw new InvalidOperationException("El monto debe ser mayor que cero.");

            // La mora se genera dentro de la operación y a la fecha del recibo.
            AmortizacionService.GenerarMoraPendiente(cn, tx, idPrestamo, fechaPago.Date);

            decimal pendienteTotal = ObtenerPendienteTotal(cn, tx, idPrestamo);
            decimal capitalAntes = ObtenerCapitalPendiente(cn, tx, idPrestamo);
            bool esSaldoFijo = EsSaldoFijo(cn, tx, idPrestamo);
            if (monto > pendienteTotal)
            {
                throw new InvalidOperationException(
                    "El monto recibido (" + monto.ToString("N2") + ") supera el total adeudado (" +
                    pendienteTotal.ToString("N2") + "). No se permite un sobrepago; ajuste el monto.");
            }

            var cuotas = CargarCuotasConPendiente(cn, tx, idPrestamo);
            decimal restante = monto;
            decimal totalSeguro = 0m, totalMora = 0m, totalInteres = 0m, totalCapital = 0m, totalGasto = 0m;
            var detalles = new List<AplicacionDetalle>();

            for (int indice = 0; indice < cuotas.Count; indice++)
            {
                var c = cuotas[indice];
                if (restante <= 0m) break;

                decimal aplicarSeg = 0m, aplicarMora = 0m, aplicarInt = 0m, aplicarCap = 0m, aplicarGasto = 0m;
                if (restante > 0 && c.SeguroPend > 0) { aplicarSeg = Math.Min(restante, c.SeguroPend); restante -= aplicarSeg; }
                if (restante > 0 && c.MoraPend > 0) { aplicarMora = Math.Min(restante, c.MoraPend); restante -= aplicarMora; }
                if (restante > 0 && c.InteresPend > 0) { aplicarInt = Math.Min(restante, c.InteresPend); restante -= aplicarInt; }
                if (restante > 0 && c.CapitalPend > 0) { aplicarCap = Math.Min(restante, c.CapitalPend); restante -= aplicarCap; }
                // Concepto adicional: se conserva intacto el orden Seguro, Mora,
                // Interés y Capital; el gasto financiado se cobra al final.
                if (restante > 0 && c.GastoCierrePend > 0) { aplicarGasto = Math.Min(restante, c.GastoCierrePend); restante -= aplicarGasto; }

                decimal aplicadoCuota = aplicarSeg + aplicarMora + aplicarInt + aplicarCap + aplicarGasto;
                if (aplicadoCuota <= 0) continue;

                using (var cmd = new SqlCommand(@"
UPDATE PrestamosCuotas SET
    seguroPagado  = ISNULL(seguroPagado,0)  + @seg,
    moraPagada    = ISNULL(moraPagada,0)    + @mora,
    interesPagado = ISNULL(interesPagado,0) + @int,
    capitalPagado = ISNULL(capitalPagado,0) + @cap,
    gastoCierrePagado = ISNULL(gastoCierrePagado,0) + @gasto
WHERE idCuota = @id", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@seg", aplicarSeg);
                    cmd.Parameters.AddWithValue("@mora", aplicarMora);
                    cmd.Parameters.AddWithValue("@int", aplicarInt);
                    cmd.Parameters.AddWithValue("@cap", aplicarCap);
                    cmd.Parameters.AddWithValue("@gasto", aplicarGasto);
                    cmd.Parameters.AddWithValue("@id", c.IdCuota);
                    cmd.ExecuteNonQuery();
                }
                RecalcularCuota(cn, tx, c.IdCuota);
                CuotaPendiente generada = GenerarSiguienteSaldoFijo(cn, tx, idPrestamo, c.IdCuota, aplicarCap, idUsuario);
                if (generada != null) cuotas.Add(generada);

                detalles.Add(new AplicacionDetalle(c.IdCuota, aplicarMora, aplicarInt, aplicarSeg, aplicarCap, aplicarGasto));
                totalSeguro += aplicarSeg;
                totalMora += aplicarMora;
                totalInteres += aplicarInt;
                totalCapital += aplicarCap;
                totalGasto += aplicarGasto;
            }

            if (restante != 0m)
                throw new InvalidOperationException("No se pudo aplicar todo el monto; intente nuevamente.");

            ActualizarEstadoPrestamo(cn, tx, idPrestamo, idUsuario,
                esSaldoFijo ? (decimal?)AmortizacionService.Redondear(capitalAntes - totalCapital) : null);
            balancePosterior = ObtenerPendienteTotal(cn, tx, idPrestamo);

            decimal totalAplicado = totalSeguro + totalMora + totalInteres + totalCapital + totalGasto;
            int idRecibo = CrearRecibo(cn, tx, idPrestamo, fechaPago, "Pago normal",
                totalAplicado, totalMora, totalInteres, totalSeguro, totalCapital, balancePosterior, idUsuario, totalGasto);
            InsertarDetalles(cn, tx, idRecibo, detalles);
            return idRecibo;
        }

        // =================================================================
        //  SOLO MORA
        // =================================================================
        public static int AplicarSoloMora(SqlConnection cn, SqlTransaction tx, int idPrestamo,
            DateTime fechaPago, decimal monto, int idUsuario, out decimal balancePosterior)
        {
            ValidarOperacion(cn, tx, fechaPago);
            monto = AmortizacionService.Redondear(monto);
            if (monto <= 0) throw new InvalidOperationException("El monto debe ser mayor que cero.");

            AmortizacionService.GenerarMoraPendiente(cn, tx, idPrestamo, fechaPago.Date);

            decimal moraTotal = ObtenerMoraPendiente(cn, tx, idPrestamo);
            if (monto > moraTotal)
            {
                throw new InvalidOperationException(
                    "El monto supera la mora pendiente total (" + moraTotal.ToString("N2") + ").");
            }

            var detalles = new List<AplicacionDetalle>();
            decimal restante = monto;
            decimal totalMora = 0m;

            using (var cmdSel = new SqlCommand(@"
SELECT idCuota, (ISNULL(moraAcumulada,0) - ISNULL(moraPagada,0)) AS moraPend
FROM PrestamosCuotas WITH (UPDLOCK, HOLDLOCK)
WHERE idPrestamo=@id AND estado <> 'Cancelada'
  AND (ISNULL(moraAcumulada,0) - ISNULL(moraPagada,0)) > 0
ORDER BY numeroCuota", cn, tx))
            {
                cmdSel.Parameters.AddWithValue("@id", idPrestamo);
                var lista = new List<Tuple<int, decimal>>();
                using (var rd = cmdSel.ExecuteReader())
                {
                    while (rd.Read())
                        lista.Add(Tuple.Create(Convert.ToInt32(rd["idCuota"]), Convert.ToDecimal(rd["moraPend"])));
                }

                foreach (var it in lista)
                {
                    if (restante <= Tolerancia) break;
                    decimal aplicar = Math.Min(restante, it.Item2);
                    using (var cmdUp = new SqlCommand(
                        "UPDATE PrestamosCuotas SET moraPagada = ISNULL(moraPagada,0) + @aplicar WHERE idCuota=@id", cn, tx))
                    {
                        cmdUp.Parameters.AddWithValue("@aplicar", aplicar);
                        cmdUp.Parameters.AddWithValue("@id", it.Item1);
                        cmdUp.ExecuteNonQuery();
                    }
                    RecalcularCuota(cn, tx, it.Item1);
                    GenerarSiguienteSaldoFijo(cn, tx, idPrestamo, it.Item1, 0m, idUsuario);
                    detalles.Add(new AplicacionDetalle(it.Item1, aplicar, 0m, 0m, 0m));
                    totalMora += aplicar;
                    restante -= aplicar;
                }
            }

            if (restante != 0m)
                throw new InvalidOperationException("No se pudo aplicar toda la mora; intente nuevamente.");

            ActualizarEstadoPrestamo(cn, tx, idPrestamo, idUsuario);
            balancePosterior = ObtenerPendienteTotal(cn, tx, idPrestamo);

            int idRecibo = CrearRecibo(cn, tx, idPrestamo, fechaPago, "Solo mora",
                totalMora, totalMora, 0m, 0m, 0m, balancePosterior, idUsuario);
            InsertarDetalles(cn, tx, idRecibo, detalles);
            return idRecibo;
        }

        // =================================================================
        //  ABONO A CAPITAL
        // =================================================================
        public static int AplicarAbonoCapital(SqlConnection cn, SqlTransaction tx, int idPrestamo,
            DateTime fechaPago, decimal monto, int idUsuario, string modo, out decimal balancePosterior)
        {
            ValidarOperacion(cn, tx, fechaPago);
            monto = AmortizacionService.Redondear(monto);
            if (monto <= 0) throw new InvalidOperationException("El abono debe ser mayor que cero.");

            AmortizacionService.GenerarMoraPendiente(cn, tx, idPrestamo, fechaPago.Date);
            decimal moraPendiente = ObtenerMoraPendiente(cn, tx, idPrestamo);
            if (moraPendiente > Tolerancia)
            {
                throw new InvalidOperationException(
                    "No se permite abono a capital mientras existan moras pendientes (" +
                    moraPendiente.ToString("N2") + "). Regularice la mora primero.");
            }

            int cuotasVencidas;
            using (var cmdVencidas = new SqlCommand(@"
SELECT COUNT(*) FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado NOT IN ('Pagada','Cancelada') AND fechaPago < @hoy
  AND (ISNULL(capital,0)-ISNULL(capitalPagado,0))
    + (ISNULL(interes,0)-ISNULL(interesPagado,0))
    + (ISNULL(seguro,0)-ISNULL(seguroPagado,0))
    + (ISNULL(gastoCierre,0)-ISNULL(gastoCierrePagado,0))
    + (ISNULL(moraAcumulada,0)-ISNULL(moraPagada,0)) > 0.005", cn, tx))
            {
                cmdVencidas.Parameters.AddWithValue("@id", idPrestamo);
                cmdVencidas.Parameters.AddWithValue("@hoy", DateTime.Today);
                cuotasVencidas = Convert.ToInt32(cmdVencidas.ExecuteScalar());
            }
            if (cuotasVencidas > 0)
                throw new InvalidOperationException("No se permite abono a capital con cuotas vencidas pendientes.");

            var prm = LeerParametrosPrestamo(cn, tx, idPrestamo);
            if (monto > prm.CapitalPendiente)
                throw new InvalidOperationException(
                    "El abono no puede ser mayor al capital pendiente (" + prm.CapitalPendiente.ToString("N2") + ").");

            // La elegibilidad de cuotas futuras se mide siempre contra la fecha
            // real de hoy, nunca contra una fecha de recibo retroactiva.
            var futuras = CargarCuotasFuturasElegibles(cn, tx, idPrestamo, DateTime.Today);
            if (futuras.Count == 0)
                throw new InvalidOperationException("No hay cuotas futuras pendientes para recalcular.");

            if (futuras.Count == 0 && prm.Tipo != TipoAmortizacion.SaldoFijo)
                throw new InvalidOperationException("No hay cuotas futuras pendientes para recalcular.");

            bool esFijo = prm.Tipo == TipoAmortizacion.SaldoFijo;
            decimal capitalNoElegible = ObtenerCapitalNoElegible(cn, tx, idPrestamo, DateTime.Today);
            decimal futuroCapital = AmortizacionService.Redondear(prm.CapitalPendiente - capitalNoElegible);
            if (monto > futuroCapital)
                throw new InvalidOperationException(
                    "El abono excede el capital futuro recalculable (" + futuroCapital.ToString("N2") +
                    "). No se modifican cuotas vencidas, parciales, pagadas o canceladas.");

            decimal nuevoCapital = AmortizacionService.Redondear(futuroCapital - monto);
            if (nuevoCapital == 0m && (ObtenerSeguroGastoPendiente(cn, tx, idPrestamo) > 0m))
                throw new InvalidOperationException("El abono cubre todo el capital, pero todavía existen seguros o gastos financiados pendientes. Cancele primero esos conceptos.");
            bool reducirPlazo = string.Equals(modo, "Reducir plazo", StringComparison.OrdinalIgnoreCase);
            if (!reducirPlazo && !string.Equals(modo, "Reducir cuota", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("El modo de abono debe ser Reducir cuota o Reducir plazo.");

            int primerNumero;
            DateTime primeraFecha;
            decimal pagoReferencia;
            int cantidadOriginal;
            decimal seguroTotal;
            decimal gastoTotal;
            int idCuotaReferencia;

            if (futuras.Count > 0)
            {
                primerNumero = futuras[0].NumeroCuota;
                primeraFecha = futuras[0].FechaPago;
                pagoReferencia = futuras[0].ValorCuota;
                idCuotaReferencia = futuras[0].IdCuota;
                cantidadOriginal = esFijo ? prm.Plazo - primerNumero + 1 : futuras.Count;
                seguroTotal = prm.SeguroRepartido
                    ? ObtenerSeguroRepartidoRestante(cn, tx, idPrestamo, primerNumero, prm.MontoSeguro)
                    : 0m;
                gastoTotal = prm.GastoCierreFinanciado
                    ? ObtenerGastoFinanciadoRestante(cn, tx, idPrestamo, primerNumero, prm.GastoCierre)
                    : 0m;
            }
            else
            {
                // En saldo fijo puede existir una cuota parcial y todavía no estar
                // materializada la siguiente. El abono se aplica al capital virtual
                // futuro sin alterar la cuota parcial ni insertar anticipadamente otra.
                CuotaFutura ultima = ObtenerUltimaCuota(cn, tx, idPrestamo);
                if (ultima == null || ultima.NumeroCuota >= prm.Plazo)
                    throw new InvalidOperationException("No hay capital futuro pendiente para recalcular.");
                primerNumero = ultima.NumeroCuota + 1;
                primeraFecha = AmortizacionService.CalcularFechaSiguientePago(
                    ultima.FechaPago, prm.DiasPeriodo, prm.IncluyeSabado, prm.IncluyeDomingo);
                pagoReferencia = ultima.ValorCuota;
                idCuotaReferencia = ultima.IdCuota;
                cantidadOriginal = prm.Plazo - ultima.NumeroCuota;
                seguroTotal = prm.SeguroRepartido
                    ? ObtenerSeguroRepartidoRestante(cn, tx, idPrestamo, primerNumero, prm.MontoSeguro)
                    : 0m;
                gastoTotal = prm.GastoCierreFinanciado
                    ? ObtenerGastoFinanciadoRestante(cn, tx, idPrestamo, primerNumero, prm.GastoCierre)
                    : 0m;
            }

            if (cantidadOriginal <= 0)
                throw new InvalidOperationException("No hay cuotas futuras pendientes para recalcular.");

            int cantidadNueva = nuevoCapital <= 0m ? 0 : cantidadOriginal;
            if (nuevoCapital > 0m && reducirPlazo && cantidadOriginal > 1)
                cantidadNueva = ElegirPlazoReducido(cn, tx, idPrestamo, prm, futuras, primerNumero,
                    primeraFecha, cantidadOriginal, nuevoCapital, pagoReferencia, seguroTotal, gastoTotal);

            List<PrestamoCuota> nuevas = cantidadNueva > 0
                ? ConstruirCuotasRecalculadas(cn, tx, idPrestamo, prm, futuras, primerNumero,
                    primeraFecha, cantidadNueva, nuevoCapital, seguroTotal, gastoTotal)
                : new List<PrestamoCuota>();

            int actualizables = Math.Min(futuras.Count, cantidadNueva);
            for (int i = 0; i < actualizables; i++)
            {
                var nc = nuevas[i];
                using (var cmd = new SqlCommand(@"
UPDATE PrestamosCuotas SET capital=@capital, interes=@interes, seguro=@seguro,
    gastoCierre=@gasto, valorCuota=@valor, balance=@balance, estado='Pendiente'
WHERE idCuota=@id AND estado='Pendiente'", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@capital", nc.Capital);
                    cmd.Parameters.AddWithValue("@interes", nc.Interes);
                    cmd.Parameters.AddWithValue("@seguro", nc.Seguro);
                    cmd.Parameters.AddWithValue("@gasto", nc.GastoCierre);
                    cmd.Parameters.AddWithValue("@valor", nc.ValorCuota);
                    cmd.Parameters.AddWithValue("@balance", nc.Balance);
                    cmd.Parameters.AddWithValue("@id", futuras[i].IdCuota);
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Una cuota cambió durante el abono. La operación fue revertida.");
                }
            }

            for (int i = cantidadNueva; i < futuras.Count; i++)
            {
                using (var cmd = new SqlCommand(
                    "UPDATE PrestamosCuotas SET estado='Cancelada', balance=0 WHERE idCuota=@id AND estado='Pendiente'", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", futuras[i].IdCuota);
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Una cuota cambió durante el abono. La operación fue revertida.");
                }
            }

            if (esFijo && reducirPlazo)
            {
                int nuevoPlazoTotal = primerNumero + cantidadNueva - 1;
                using (var cmd = new SqlCommand("UPDATE Prestamo SET plazo=@plazo WHERE idPrestamo=@id", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@plazo", nuevoPlazoTotal);
                    cmd.Parameters.AddWithValue("@id", idPrestamo);
                    cmd.ExecuteNonQuery();
                }
            }

            decimal? capitalPosterior = esFijo
                ? (decimal?)AmortizacionService.Redondear(prm.CapitalPendiente - monto) : null;
            ActualizarEstadoPrestamo(cn, tx, idPrestamo, idUsuario, capitalPosterior);
            balancePosterior = ObtenerPendienteTotal(cn, tx, idPrestamo);
            int idRecibo = CrearRecibo(cn, tx, idPrestamo, fechaPago,
                reducirPlazo ? "Abono capital - reducir plazo" : "Abono capital - reducir cuota",
                monto, 0m, 0m, 0m, monto, balancePosterior, idUsuario);

            var detalle = new List<AplicacionDetalle>();
            decimal capitalDetallado = 0m;
            for (int i = 0; i < futuras.Count; i++)
            {
                decimal capitalNuevo = i < cantidadNueva ? nuevas[i].Capital : 0m;
                decimal capitalAplicado = AmortizacionService.Redondear(futuras[i].Capital - capitalNuevo);
                if (capitalAplicado == 0m) continue;
                detalle.Add(new AplicacionDetalle(futuras[i].IdCuota, 0m, 0m, 0m, capitalAplicado));
                capitalDetallado += capitalAplicado;
            }

            // En saldo fijo el abono también puede reducir capital de cuotas
            // virtuales aún no generadas. Se asocia el remanente a la cuota de
            // referencia para conservar la conciliación del recibo sin crearlas.
            decimal diferencia = AmortizacionService.Redondear(monto - capitalDetallado);
            if (diferencia != 0m)
            {
                if (detalle.Count == 0)
                    detalle.Add(new AplicacionDetalle(idCuotaReferencia, 0m, 0m, 0m, diferencia));
                else
                {
                    var ultimo = detalle[detalle.Count - 1];
                    ultimo.Capital += diferencia;
                    detalle[detalle.Count - 1] = ultimo;
                }
            }
            InsertarDetalles(cn, tx, idRecibo, detalle);
            return idRecibo;
        }

        private static void ValidarOperacion(SqlConnection cn, SqlTransaction tx, DateTime fecha)
        {
            if (cn == null) throw new ArgumentNullException("cn");
            if (tx == null) throw new InvalidOperationException("La operación financiera requiere una transacción activa.");
            if (fecha.Date > DateTime.Today)
                throw new InvalidOperationException("La fecha de la operación no puede ser futura.");
        }

        private static bool EsSaldoFijo(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            using (var cmd = new SqlCommand(@"
SELECT ISNULL(a.nombre,'') FROM Prestamo p
INNER JOIN TiposAmortizacion a ON a.idTipoAmortizacion=p.idTipoAmortizacion
WHERE p.idPrestamo=@id", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                object o = cmd.ExecuteScalar();
                if (o == null) throw new InvalidOperationException("Préstamo no encontrado.");
                return AmortizacionService.ObtenerTipo(Convert.ToString(o)) == TipoAmortizacion.SaldoFijo;
            }
        }

        private static decimal ObtenerPendienteSaldoFijo(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            decimal total = ObtenerPendienteEnCuotas(cn, tx, idPrestamo);
            var virtuales = CalcularCuotasNoGeneradasSaldoFijo(cn, tx, idPrestamo);
            foreach (var c in virtuales) total += c.ValorCuota;
            return AmortizacionService.Redondear(total);
        }

        /// <summary>Calcula en memoria las cuotas de saldo fijo que aún no deben existir en BD.</summary>
        private static List<PrestamoCuota> CalcularCuotasNoGeneradasSaldoFijo(
            SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            int plazo, dias, ultimoNumero;
            decimal tasa, capitalCabecera, capitalMaterializado, montoSeguro, seguroMaterializado,
                gastoCierre, gastoMaterializado;
            bool sabado, domingo, seguroRepartido, gastoFinanciado;
            using (var cmd = new SqlCommand(@"
SELECT p.plazo, p.tasaInteres, ISNULL(t.dias,30) AS dias,
       ISNULL(p.incluyeSabado,0) AS sabado, ISNULL(p.incluyeDomingo,0) AS domingo,
       ISNULL(p.montoSeguro,0) AS montoSeguro, ISNULL(p.seguroRepartido,0) AS seguroRepartido,
       ISNULL(p.gastoCierre,0) AS gastoCierre, ISNULL(p.gastoCierreFinanciado,0) AS gastoFinanciado,
       ISNULL(p.capitalPendiente,0) AS capitalCabecera,
       ISNULL((SELECT MAX(c.numeroCuota) FROM PrestamosCuotas c
               WHERE c.idPrestamo=p.idPrestamo AND c.estado<>'Cancelada'),0) AS ultimoNumero,
       ISNULL((SELECT SUM(ISNULL(c.capital,0)-ISNULL(c.capitalPagado,0)) FROM PrestamosCuotas c
               WHERE c.idPrestamo=p.idPrestamo AND c.estado<>'Cancelada'),0) AS capitalMaterializado,
       ISNULL((SELECT SUM(ISNULL(c.seguro,0)) FROM PrestamosCuotas c
               WHERE c.idPrestamo=p.idPrestamo AND c.estado<>'Cancelada'),0) AS seguroMaterializado,
       ISNULL((SELECT SUM(ISNULL(c.gastoCierre,0)) FROM PrestamosCuotas c
               WHERE c.idPrestamo=p.idPrestamo AND c.estado<>'Cancelada'),0) AS gastoMaterializado
FROM Prestamo p
LEFT JOIN TiposPlazo t ON t.idTipoPLAZO=p.idTipoPlazo
WHERE p.idPrestamo=@id", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) throw new InvalidOperationException("Préstamo no encontrado.");
                    plazo = Convert.ToInt32(rd["plazo"]);
                    tasa = Convert.ToDecimal(rd["tasaInteres"]);
                    dias = Convert.ToInt32(rd["dias"]);
                    sabado = Convert.ToBoolean(rd["sabado"]);
                    domingo = Convert.ToBoolean(rd["domingo"]);
                    montoSeguro = Convert.ToDecimal(rd["montoSeguro"]);
                    seguroRepartido = Convert.ToBoolean(rd["seguroRepartido"]);
                    gastoCierre = Convert.ToDecimal(rd["gastoCierre"]);
                    gastoFinanciado = Convert.ToBoolean(rd["gastoFinanciado"]);
                    capitalCabecera = Convert.ToDecimal(rd["capitalCabecera"]);
                    ultimoNumero = Convert.ToInt32(rd["ultimoNumero"]);
                    capitalMaterializado = Convert.ToDecimal(rd["capitalMaterializado"]);
                    seguroMaterializado = Convert.ToDecimal(rd["seguroMaterializado"]);
                    gastoMaterializado = Convert.ToDecimal(rd["gastoMaterializado"]);
                }
            }

            var vacia = new List<PrestamoCuota>();
            if (ultimoNumero >= plazo) return vacia;
            int cantidad = plazo - ultimoNumero;
            decimal capitalVirtual = AmortizacionService.Redondear(capitalCabecera - capitalMaterializado);
            if (capitalVirtual < -Tolerancia)
                throw new InvalidOperationException("El capital del préstamo y sus cuotas no son consistentes.");
            if (capitalVirtual < 0m) capitalVirtual = 0m;

            DateTime ultimaFecha;
            if (ultimoNumero == 0)
            {
                using (var cmd = new SqlCommand("SELECT fechaPrimerPago FROM Prestamo WHERE idPrestamo=@id", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", idPrestamo);
                    ultimaFecha = Convert.ToDateTime(cmd.ExecuteScalar()).AddDays(-1);
                }
            }
            else
            {
                using (var cmd = new SqlCommand(@"SELECT fechaPago FROM PrestamosCuotas
WHERE idPrestamo=@id AND numeroCuota=@numero AND estado<>'Cancelada'", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", idPrestamo);
                    cmd.Parameters.AddWithValue("@numero", ultimoNumero);
                    ultimaFecha = Convert.ToDateTime(cmd.ExecuteScalar());
                }
            }

            var fechas = new List<DateTime>();
            for (int i = 0; i < cantidad; i++)
            {
                ultimaFecha = AmortizacionService.CalcularFechaSiguientePago(ultimaFecha, dias, sabado, domingo);
                fechas.Add(ultimaFecha);
            }

            var seguros = new List<decimal>();
            var gastos = new List<decimal>();
            decimal[] segurosRepartidos = seguroRepartido
                ? AmortizacionService.Repartir(montoSeguro - seguroMaterializado, cantidad) : null;
            decimal[] gastosRepartidos = gastoFinanciado
                ? AmortizacionService.Repartir(gastoCierre - gastoMaterializado, cantidad) : null;
            for (int i = 0; i < cantidad; i++)
            {
                seguros.Add(seguroRepartido ? segurosRepartidos[i] : AmortizacionService.Redondear(montoSeguro));
                gastos.Add(gastoFinanciado ? gastosRepartidos[i] : 0m);
            }

            var resultado = AmortizacionService.CalcularCuotasFuturas(capitalVirtual, tasa, dias,
                TipoAmortizacion.SaldoFijo, fechas, seguros, gastos);
            for (int i = 0; i < resultado.Count; i++) resultado[i].NumeroCuota = ultimoNumero + i + 1;
            return resultado;
        }

        private static CuotaPendiente GenerarSiguienteSaldoFijo(SqlConnection cn, SqlTransaction tx,
            int idPrestamo, int idCuota, decimal capitalAplicadoAhora, int idUsuario)
        {
            string estado;
            using (var cmd = new SqlCommand("SELECT ISNULL(estado,'') FROM PrestamosCuotas WHERE idCuota=@id", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idCuota);
                estado = Convert.ToString(cmd.ExecuteScalar());
            }
            if (estado != "Pagada" || !EsSaldoFijo(cn, tx, idPrestamo)) return null;

            int posteriores;
            using (var cmd = new SqlCommand(@"SELECT COUNT(*) FROM PrestamosCuotas c
WHERE c.idPrestamo=@id AND c.estado<>'Cancelada' AND c.numeroCuota>
      (SELECT numeroCuota FROM PrestamosCuotas WHERE idCuota=@idCuota)", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                cmd.Parameters.AddWithValue("@idCuota", idCuota);
                posteriores = Convert.ToInt32(cmd.ExecuteScalar());
            }
            if (posteriores > 0) return null;

            if (capitalAplicadoAhora != 0m)
            {
                using (var cmd = new SqlCommand(@"UPDATE Prestamo SET
    capitalPendiente=ROUND(ISNULL(capitalPendiente,0)-@aplicado,2),
    fechaModificacion=GETDATE(), idUsuarioModificacion=@usuario
WHERE idPrestamo=@id", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@aplicado", capitalAplicadoAhora);
                    cmd.Parameters.AddWithValue("@usuario", idUsuario > 0 ? (object)idUsuario : DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", idPrestamo);
                    cmd.ExecuteNonQuery();
                }
            }

            var futuras = CalcularCuotasNoGeneradasSaldoFijo(cn, tx, idPrestamo);
            if (futuras.Count == 0) return null;
            PrestamoCuota c = futuras[0];
            int nuevoId;
            using (var cmd = new SqlCommand(@"
INSERT INTO PrestamosCuotas
(idPrestamo,numeroCuota,fechaPago,capital,interes,seguro,gastoCierre,moraAcumulada,moraPeriodos,
 valorCuota,capitalPagado,interesPagado,seguroPagado,moraPagada,gastoCierrePagado,balance,estado)
VALUES (@idPrestamo,@numero,@fecha,@capital,@interes,@seguro,@gasto,0,0,@valor,0,0,0,0,0,@balance,'Pendiente');
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
            {
                cmd.Parameters.AddWithValue("@idPrestamo", idPrestamo);
                cmd.Parameters.AddWithValue("@numero", c.NumeroCuota);
                cmd.Parameters.AddWithValue("@fecha", c.FechaPago.Date);
                cmd.Parameters.AddWithValue("@capital", c.Capital);
                cmd.Parameters.AddWithValue("@interes", c.Interes);
                cmd.Parameters.AddWithValue("@seguro", c.Seguro);
                cmd.Parameters.AddWithValue("@gasto", c.GastoCierre);
                cmd.Parameters.AddWithValue("@valor", c.ValorCuota);
                cmd.Parameters.AddWithValue("@balance", c.ValorCuota);
                nuevoId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return new CuotaPendiente
            {
                IdCuota = nuevoId,
                CapitalPend = c.Capital,
                InteresPend = c.Interes,
                SeguroPend = c.Seguro,
                GastoCierrePend = c.GastoCierre,
                MoraPend = 0m
            };
        }

        private static decimal ObtenerSeguroGastoPendiente(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            using (var cmd = new SqlCommand(@"
SELECT ISNULL(SUM((ISNULL(seguro,0)-ISNULL(seguroPagado,0))
                +(ISNULL(gastoCierre,0)-ISNULL(gastoCierrePagado,0))),0)
FROM PrestamosCuotas WHERE idPrestamo=@id AND estado<>'Cancelada'", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private static decimal ObtenerCapitalNoElegible(SqlConnection cn, SqlTransaction tx, int idPrestamo, DateTime fecha)
        {
            using (var cmd = new SqlCommand(@"
SELECT ISNULL(SUM(ROUND(ISNULL(capital,0)-ISNULL(capitalPagado,0),2)),0)
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado<>'Cancelada'
  AND NOT (estado='Pendiente' AND fechaPago>=@fecha
           AND ISNULL(capitalPagado,0)=0 AND ISNULL(interesPagado,0)=0
           AND ISNULL(seguroPagado,0)=0 AND ISNULL(moraPagada,0)=0
           AND ISNULL(gastoCierrePagado,0)=0)", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private static decimal ObtenerSeguroRepartidoRestante(SqlConnection cn, SqlTransaction tx,
            int idPrestamo, int primerNumero, decimal montoSeguro)
        {
            return ObtenerCargoAnterior(cn, tx, idPrestamo, primerNumero, "seguro", montoSeguro);
        }

        private static decimal ObtenerGastoFinanciadoRestante(SqlConnection cn, SqlTransaction tx,
            int idPrestamo, int primerNumero, decimal gastoCierre)
        {
            return ObtenerCargoAnterior(cn, tx, idPrestamo, primerNumero, "gastoCierre", gastoCierre);
        }

        private static decimal ObtenerCargoAnterior(SqlConnection cn, SqlTransaction tx,
            int idPrestamo, int primerNumero, string columna, decimal total)
        {
            if (columna != "seguro" && columna != "gastoCierre") throw new ArgumentException("Cargo inválido.");
            using (var cmd = new SqlCommand("SELECT ISNULL(SUM(ISNULL(" + columna + @",0)),0) FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado<>'Cancelada' AND numeroCuota<@numero", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                cmd.Parameters.AddWithValue("@numero", primerNumero);
                decimal anterior = Convert.ToDecimal(cmd.ExecuteScalar());
                decimal restante = AmortizacionService.Redondear(total - anterior);
                return restante > 0m ? restante : 0m;
            }
        }

        private static CuotaFutura ObtenerUltimaCuota(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            using (var cmd = new SqlCommand(@"SELECT TOP 1 idCuota,numeroCuota,fechaPago,
       ISNULL(capital,0) AS capital,ISNULL(seguro,0) AS seguro,
       ISNULL(gastoCierre,0) AS gastoCierre,ISNULL(valorCuota,0) AS valorCuota
FROM PrestamosCuotas WHERE idPrestamo=@id AND estado<>'Cancelada' ORDER BY numeroCuota DESC", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new CuotaFutura
                    {
                        IdCuota = Convert.ToInt32(rd["idCuota"]),
                        NumeroCuota = Convert.ToInt32(rd["numeroCuota"]),
                        FechaPago = Convert.ToDateTime(rd["fechaPago"]),
                        Capital = Convert.ToDecimal(rd["capital"]),
                        Seguro = Convert.ToDecimal(rd["seguro"]),
                        GastoCierre = Convert.ToDecimal(rd["gastoCierre"]),
                        ValorCuota = Convert.ToDecimal(rd["valorCuota"])
                    };
                }
            }
        }

        private static int ElegirPlazoReducido(SqlConnection cn, SqlTransaction tx, int idPrestamo,
            ParametrosPrestamo prm, List<CuotaFutura> futuras, int primerNumero, DateTime primeraFecha,
            int cantidadOriginal, decimal nuevoCapital, decimal pagoReferencia,
            decimal seguroTotal, decimal gastoTotal)
        {
            int mejor = 1;
            decimal menorDiferencia = decimal.MaxValue;
            for (int n = 1; n < cantidadOriginal; n++)
            {
                var simulacion = ConstruirCuotasRecalculadas(cn, tx, idPrestamo, prm, futuras,
                    primerNumero, primeraFecha, n, nuevoCapital, seguroTotal, gastoTotal);
                decimal diferencia = Math.Abs(simulacion[0].ValorCuota - pagoReferencia);
                if (diferencia < menorDiferencia)
                {
                    menorDiferencia = diferencia;
                    mejor = n;
                }
            }
            return mejor;
        }

        private static List<PrestamoCuota> ConstruirCuotasRecalculadas(SqlConnection cn, SqlTransaction tx,
            int idPrestamo, ParametrosPrestamo prm, List<CuotaFutura> futuras, int primerNumero,
            DateTime primeraFecha, int cantidad, decimal nuevoCapital, decimal seguroTotal, decimal gastoTotal)
        {
            var fechas = new List<DateTime>();
            var seguros = new List<decimal>();
            var gastos = new List<decimal>();
            decimal[] segurosRepartidos = prm.SeguroRepartido
                ? AmortizacionService.Repartir(seguroTotal, cantidad) : null;
            decimal[] gastosRepartidos = prm.GastoCierreFinanciado
                ? AmortizacionService.Repartir(gastoTotal, cantidad) : null;
            DateTime fecha = primeraFecha.Date;
            for (int i = 0; i < cantidad; i++)
            {
                if (i > 0)
                    fecha = AmortizacionService.CalcularFechaSiguientePago(fecha, prm.DiasPeriodo,
                        prm.IncluyeSabado, prm.IncluyeDomingo);
                fechas.Add(fecha);
                if (prm.SeguroRepartido) seguros.Add(segurosRepartidos[i]);
                else seguros.Add(i < futuras.Count ? futuras[i].Seguro : (futuras.Count > 0 ? futuras[0].Seguro : 0m));
                if (prm.GastoCierreFinanciado) gastos.Add(gastosRepartidos[i]);
                else gastos.Add(0m);
            }
            return AmortizacionService.CalcularCuotasFuturas(nuevoCapital, prm.TasaMensual,
                prm.DiasPeriodo, prm.Tipo, fechas, seguros, gastos);
        }

        // =================================================================
        //  AUXILIARES
        // =================================================================
        private sealed class CuotaPendiente
        {
            public int IdCuota;
            public decimal SeguroPend;
            public decimal MoraPend;
            public decimal InteresPend;
            public decimal CapitalPend;
            public decimal GastoCierrePend;
        }

        private static List<CuotaPendiente> CargarCuotasConPendiente(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            var lista = new List<CuotaPendiente>();
            using (var cmd = new SqlCommand(@"
SELECT idCuota,
       (ISNULL(seguro,0)       - ISNULL(seguroPagado,0))  AS segPend,
       (ISNULL(moraAcumulada,0)- ISNULL(moraPagada,0))    AS moraPend,
       (ISNULL(interes,0)      - ISNULL(interesPagado,0)) AS intPend,
       (ISNULL(capital,0)      - ISNULL(capitalPagado,0)) AS capPend,
       (ISNULL(gastoCierre,0)  - ISNULL(gastoCierrePagado,0)) AS gastoPend
FROM PrestamosCuotas WITH (UPDLOCK, HOLDLOCK)
WHERE idPrestamo=@id AND estado NOT IN ('Pagada','Cancelada')
  AND (ISNULL(capital,0)-ISNULL(capitalPagado,0))
    + (ISNULL(interes,0)-ISNULL(interesPagado,0))
    + (ISNULL(seguro,0)-ISNULL(seguroPagado,0))
    + (ISNULL(gastoCierre,0)-ISNULL(gastoCierrePagado,0))
    + (ISNULL(moraAcumulada,0)-ISNULL(moraPagada,0)) > 0
ORDER BY numeroCuota", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new CuotaPendiente
                        {
                            IdCuota = Convert.ToInt32(rd["idCuota"]),
                            SeguroPend = Convert.ToDecimal(rd["segPend"]),
                            MoraPend = Convert.ToDecimal(rd["moraPend"]),
                            InteresPend = Convert.ToDecimal(rd["intPend"]),
                            CapitalPend = Convert.ToDecimal(rd["capPend"]),
                            GastoCierrePend = Convert.ToDecimal(rd["gastoPend"])
                        });
                    }
                }
            }
            return lista;
        }

        private sealed class CuotaFutura
        {
            public int IdCuota;
            public int NumeroCuota;
            public DateTime FechaPago;
            public decimal Capital;
            public decimal Seguro;
            public decimal GastoCierre;
            public decimal ValorCuota;
        }

        /// <summary>
        /// Cuotas estrictamente futuras y totalmente impagas. Nunca incluye
        /// vencidas, parciales, pagadas ni canceladas.
        /// </summary>
        private static List<CuotaFutura> CargarCuotasFuturasElegibles(SqlConnection cn, SqlTransaction tx,
            int idPrestamo, DateTime fecha)
        {
            var lista = new List<CuotaFutura>();
            using (var cmd = new SqlCommand(@"
SELECT idCuota, numeroCuota, fechaPago, ISNULL(capital,0) AS capital,
       ISNULL(seguro,0) AS seguro, ISNULL(gastoCierre,0) AS gastoCierre,
       ISNULL(valorCuota,0) AS valorCuota
FROM PrestamosCuotas WITH (UPDLOCK, HOLDLOCK)
WHERE idPrestamo=@id
  AND estado = 'Pendiente'
  AND fechaPago >= @fecha
  AND ISNULL(capitalPagado,0)=0
  AND ISNULL(interesPagado,0)=0
  AND ISNULL(seguroPagado,0)=0
  AND ISNULL(moraPagada,0)=0
  AND ISNULL(gastoCierrePagado,0)=0
ORDER BY numeroCuota", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new CuotaFutura
                        {
                            IdCuota = Convert.ToInt32(rd["idCuota"]),
                            NumeroCuota = Convert.ToInt32(rd["numeroCuota"]),
                            FechaPago = Convert.ToDateTime(rd["fechaPago"]),
                            Capital = Convert.ToDecimal(rd["capital"]),
                            Seguro = Convert.ToDecimal(rd["seguro"]),
                            GastoCierre = Convert.ToDecimal(rd["gastoCierre"]),
                            ValorCuota = Convert.ToDecimal(rd["valorCuota"])
                        });
                    }
                }
            }
            return lista;
        }

        private sealed class ParametrosPrestamo
        {
            public decimal CapitalPendiente;
            public decimal TasaMensual;
            public int DiasPeriodo;
            public int Plazo;
            public decimal MontoSeguro;
            public bool SeguroRepartido;
            public decimal GastoCierre;
            public bool GastoCierreFinanciado;
            public bool IncluyeSabado;
            public bool IncluyeDomingo;
            public TipoAmortizacion Tipo;
        }

        private static ParametrosPrestamo LeerParametrosPrestamo(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            var prm = new ParametrosPrestamo();
            string nombreAmort = "Saldo absoluto";
            using (var cmd = new SqlCommand(@"
SELECT ISNULL(p.capitalPendiente,0) AS capitalPendiente,
       p.tasaInteres, p.plazo, ISNULL(p.montoSeguro,0) AS montoSeguro,
       ISNULL(p.seguroRepartido,0) AS seguroRepartido,
       ISNULL(p.gastoCierre,0) AS gastoCierre,
       ISNULL(p.gastoCierreFinanciado,0) AS gastoFinanciado,
       ISNULL(p.incluyeSabado,0) AS sabado, ISNULL(p.incluyeDomingo,0) AS domingo,
       ISNULL(t.dias,30) AS dias,
       ISNULL(a.nombre,'Saldo absoluto') AS nombreAmort
FROM Prestamo p
LEFT JOIN TiposPlazo t ON t.idTipoPLAZO = p.idTipoPlazo
LEFT JOIN TiposAmortizacion a ON a.idTipoAmortizacion = p.idTipoAmortizacion
WHERE p.idPrestamo=@id", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) throw new InvalidOperationException("Préstamo no encontrado.");
                    prm.CapitalPendiente = Convert.ToDecimal(rd["capitalPendiente"]);
                    prm.TasaMensual = Convert.ToDecimal(rd["tasaInteres"]);
                    prm.DiasPeriodo = Convert.ToInt32(rd["dias"]);
                    prm.Plazo = Convert.ToInt32(rd["plazo"]);
                    prm.MontoSeguro = Convert.ToDecimal(rd["montoSeguro"]);
                    prm.SeguroRepartido = Convert.ToBoolean(rd["seguroRepartido"]);
                    prm.GastoCierre = Convert.ToDecimal(rd["gastoCierre"]);
                    prm.GastoCierreFinanciado = Convert.ToBoolean(rd["gastoFinanciado"]);
                    prm.IncluyeSabado = Convert.ToBoolean(rd["sabado"]);
                    prm.IncluyeDomingo = Convert.ToBoolean(rd["domingo"]);
                    nombreAmort = Convert.ToString(rd["nombreAmort"]);
                }
            }
            prm.Tipo = AmortizacionService.ObtenerTipo(nombreAmort);
            return prm;
        }

        internal struct AplicacionDetalle
        {
            public int IdCuota;
            public decimal Mora;
            public decimal Interes;
            public decimal Seguro;
            public decimal Capital;
            public decimal GastoCierre;

            public AplicacionDetalle(int idCuota, decimal mora, decimal interes, decimal seguro, decimal capital,
                decimal gastoCierre = 0m)
            {
                IdCuota = idCuota;
                Mora = mora;
                Interes = interes;
                Seguro = seguro;
                Capital = capital;
                GastoCierre = gastoCierre;
            }
        }

        public static int CrearRecibo(SqlConnection cn, SqlTransaction tx, int idPrestamo, DateTime fecha,
            string tipoPago, decimal montoRecibido, decimal totalMora, decimal totalInteres,
            decimal totalSeguro, decimal totalCapital, decimal balancePosterior, int idUsuario,
            decimal totalGastoCierre = 0m)
        {
            ValidarOperacion(cn, tx, fecha);
            decimal distribuido = AmortizacionService.Redondear(
                totalMora + totalInteres + totalSeguro + totalCapital + totalGastoCierre);
            if (AmortizacionService.Redondear(montoRecibido) != distribuido)
                throw new InvalidOperationException("El monto del recibo no coincide con el total distribuido.");
            string numeroRecibo = "R-" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + "-" +
                System.Threading.Interlocked.Increment(ref _secuenciaRecibo).ToString("D4");
            using (var cmd = new SqlCommand(@"
INSERT INTO RecibosIngreso
(numeroRecibo, idPrestamo, fecha, tipoPago, montoRecibido, totalMora, totalInteres,
 totalSeguro, totalCapital, totalGastoCierre, balancePosterior, estado, idUsuario, fechaCreacion)
VALUES
(@num, @idp, @fecha, @tipo, @monto, @mora, @interes,
 @seguro, @capital, @gasto, @balance, 'Activo', @usuario, GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
            {
                cmd.Parameters.AddWithValue("@num", numeroRecibo);
                cmd.Parameters.AddWithValue("@idp", idPrestamo);
                cmd.Parameters.AddWithValue("@fecha", fecha);
                cmd.Parameters.AddWithValue("@tipo", tipoPago);
                cmd.Parameters.AddWithValue("@monto", montoRecibido);
                cmd.Parameters.AddWithValue("@mora", totalMora);
                cmd.Parameters.AddWithValue("@interes", totalInteres);
                cmd.Parameters.AddWithValue("@seguro", totalSeguro);
                cmd.Parameters.AddWithValue("@capital", totalCapital);
                cmd.Parameters.AddWithValue("@gasto", totalGastoCierre);
                cmd.Parameters.AddWithValue("@balance", balancePosterior);
                cmd.Parameters.AddWithValue("@usuario", idUsuario > 0 ? (object)idUsuario : DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static void InsertarDetalles(SqlConnection cn, SqlTransaction tx, int idRecibo,
            List<AplicacionDetalle> detalles)
        {
            foreach (var d in detalles)
            {
                if (d.Mora == 0m && d.Interes == 0m && d.Seguro == 0m && d.Capital == 0m && d.GastoCierre == 0m) continue;
                using (var cmd = new SqlCommand(@"
INSERT INTO RecibosIngresoDetalle
(idRecibo, idCuota, moraAplicada, interesAplicado, seguroAplicado, capitalAplicado, gastoCierreAplicado)
VALUES (@idRecibo, @idCuota, @mora, @interes, @seguro, @capital, @gasto)", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@idRecibo", idRecibo);
                    cmd.Parameters.AddWithValue("@idCuota", d.IdCuota);
                    cmd.Parameters.AddWithValue("@mora", d.Mora);
                    cmd.Parameters.AddWithValue("@interes", d.Interes);
                    cmd.Parameters.AddWithValue("@seguro", d.Seguro);
                    cmd.Parameters.AddWithValue("@capital", d.Capital);
                    cmd.Parameters.AddWithValue("@gasto", d.GastoCierre);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
