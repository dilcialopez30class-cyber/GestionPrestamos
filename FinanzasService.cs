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
    ///                   + (moraAcumulada - moraPagada)
    /// El campo PrestamosCuotas.balance guarda exactamente ese pendiente.
    /// Prestamo.capitalPendiente guarda SOLO capital pendiente.
    /// </summary>
    public static class FinanzasService
    {
        public const decimal Tolerancia = 0.005m;

        // =================================================================
        //  CONSULTAS DE SALDO
        // =================================================================
        public static decimal ObtenerPendienteTotal(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            const string sql = @"
SELECT ISNULL(SUM(ROUND(
       (ISNULL(capital,0)      - ISNULL(capitalPagado,0))
     + (ISNULL(interes,0)      - ISNULL(interesPagado,0))
     + (ISNULL(seguro,0)       - ISNULL(seguroPagado,0))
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

        public static decimal ObtenerCapitalPendiente(SqlConnection cn, SqlTransaction tx, int idPrestamo)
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
      + (ISNULL(moraAcumulada,0)- ISNULL(moraPagada,0)), 2),
    estado = CASE
        WHEN (ISNULL(capital,0)      - ISNULL(capitalPagado,0))
           + (ISNULL(interes,0)      - ISNULL(interesPagado,0))
           + (ISNULL(seguro,0)       - ISNULL(seguroPagado,0))
           + (ISNULL(moraAcumulada,0)- ISNULL(moraPagada,0)) <= 0.005 THEN 'Pagada'
        WHEN fechaPago < CAST(GETDATE() AS DATE) THEN 'Vencida'
        WHEN (ISNULL(capitalPagado,0) + ISNULL(interesPagado,0)
            + ISNULL(seguroPagado,0)  + ISNULL(moraPagada,0)) > 0 THEN 'Parcial'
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
        public static decimal ActualizarEstadoPrestamo(SqlConnection cn, SqlTransaction tx, int idPrestamo, int idUsuario)
        {
            decimal capital = ObtenerCapitalPendiente(cn, tx, idPrestamo);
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
            if (monto <= 0) throw new InvalidOperationException("El monto debe ser mayor que cero.");

            // La mora se genera únicamente dentro de la operación financiera.
            AmortizacionService.GenerarMoraPendiente(cn, tx, idPrestamo);

            decimal pendienteTotal = ObtenerPendienteTotal(cn, tx, idPrestamo);
            if (monto > pendienteTotal + Tolerancia)
            {
                throw new InvalidOperationException(
                    "El monto recibido (" + monto.ToString("N2") + ") supera el total adeudado (" +
                    pendienteTotal.ToString("N2") + "). No se permite un sobrepago; ajuste el monto.");
            }

            var cuotas = CargarCuotasConPendiente(cn, tx, idPrestamo);
            decimal restante = monto;
            decimal totalSeguro = 0m, totalMora = 0m, totalInteres = 0m, totalCapital = 0m;
            var detalles = new List<AplicacionDetalle>();

            foreach (var c in cuotas)
            {
                if (restante <= Tolerancia) break;

                decimal aplicarSeg = 0m, aplicarMora = 0m, aplicarInt = 0m, aplicarCap = 0m;
                if (restante > 0 && c.SeguroPend > 0) { aplicarSeg = Math.Min(restante, c.SeguroPend); restante -= aplicarSeg; }
                if (restante > 0 && c.MoraPend > 0) { aplicarMora = Math.Min(restante, c.MoraPend); restante -= aplicarMora; }
                if (restante > 0 && c.InteresPend > 0) { aplicarInt = Math.Min(restante, c.InteresPend); restante -= aplicarInt; }
                if (restante > 0 && c.CapitalPend > 0) { aplicarCap = Math.Min(restante, c.CapitalPend); restante -= aplicarCap; }

                decimal aplicadoCuota = aplicarSeg + aplicarMora + aplicarInt + aplicarCap;
                if (aplicadoCuota <= 0) continue;

                using (var cmd = new SqlCommand(@"
UPDATE PrestamosCuotas SET
    seguroPagado  = ISNULL(seguroPagado,0)  + @seg,
    moraPagada    = ISNULL(moraPagada,0)    + @mora,
    interesPagado = ISNULL(interesPagado,0) + @int,
    capitalPagado = ISNULL(capitalPagado,0) + @cap
WHERE idCuota = @id", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@seg", aplicarSeg);
                    cmd.Parameters.AddWithValue("@mora", aplicarMora);
                    cmd.Parameters.AddWithValue("@int", aplicarInt);
                    cmd.Parameters.AddWithValue("@cap", aplicarCap);
                    cmd.Parameters.AddWithValue("@id", c.IdCuota);
                    cmd.ExecuteNonQuery();
                }
                RecalcularCuota(cn, tx, c.IdCuota);

                detalles.Add(new AplicacionDetalle(c.IdCuota, aplicarMora, aplicarInt, aplicarSeg, aplicarCap));
                totalSeguro += aplicarSeg;
                totalMora += aplicarMora;
                totalInteres += aplicarInt;
                totalCapital += aplicarCap;
            }

            if (restante > Tolerancia)
                throw new InvalidOperationException("No se pudo aplicar todo el monto; intente nuevamente.");

            balancePosterior = ActualizarEstadoPrestamo(cn, tx, idPrestamo, idUsuario);

            decimal totalAplicado = totalSeguro + totalMora + totalInteres + totalCapital;
            int idRecibo = CrearRecibo(cn, tx, idPrestamo, fechaPago, "Pago normal",
                totalAplicado, totalMora, totalInteres, totalSeguro, totalCapital, balancePosterior, idUsuario);
            InsertarDetalles(cn, tx, idRecibo, detalles);
            return idRecibo;
        }

        // =================================================================
        //  SOLO MORA
        // =================================================================
        public static int AplicarSoloMora(SqlConnection cn, SqlTransaction tx, int idPrestamo,
            DateTime fechaPago, decimal monto, int idUsuario, out decimal balancePosterior)
        {
            if (monto <= 0) throw new InvalidOperationException("El monto debe ser mayor que cero.");

            AmortizacionService.GenerarMoraPendiente(cn, tx, idPrestamo);

            decimal moraTotal = ObtenerMoraPendiente(cn, tx, idPrestamo);
            if (monto > moraTotal + Tolerancia)
            {
                throw new InvalidOperationException(
                    "El monto supera la mora pendiente total (" + moraTotal.ToString("N2") + ").");
            }

            var detalles = new List<AplicacionDetalle>();
            decimal restante = monto;
            decimal totalMora = 0m;

            using (var cmdSel = new SqlCommand(@"
SELECT idCuota, (ISNULL(moraAcumulada,0) - ISNULL(moraPagada,0)) AS moraPend
FROM PrestamosCuotas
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
                    detalles.Add(new AplicacionDetalle(it.Item1, aplicar, 0m, 0m, 0m));
                    totalMora += aplicar;
                    restante -= aplicar;
                }
            }

            if (restante > Tolerancia)
                throw new InvalidOperationException("No se pudo aplicar toda la mora; intente nuevamente.");

            balancePosterior = ActualizarEstadoPrestamo(cn, tx, idPrestamo, idUsuario);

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
            if (monto <= 0) throw new InvalidOperationException("El abono debe ser mayor que cero.");

            AmortizacionService.GenerarMoraPendiente(cn, tx, idPrestamo);
            decimal moraPendiente = ObtenerMoraPendiente(cn, tx, idPrestamo);
            if (moraPendiente > Tolerancia)
            {
                throw new InvalidOperationException(
                    "No se permite abono a capital mientras existan moras pendientes (" +
                    moraPendiente.ToString("N2") + "). Regularice la mora primero.");
            }

            var prm = LeerParametrosPrestamo(cn, tx, idPrestamo);
            if (monto > prm.CapitalPendiente + Tolerancia)
                throw new InvalidOperationException(
                    "El abono no puede ser mayor al capital pendiente (" + prm.CapitalPendiente.ToString("N2") + ").");

            var futuras = CargarCuotasFuturasElegibles(cn, tx, idPrestamo, fechaPago);
            if (futuras.Count == 0)
                throw new InvalidOperationException("No hay cuotas futuras pendientes para recalcular.");

            decimal futuroCapital = 0m;
            foreach (var f in futuras) futuroCapital += f.Capital;
            futuroCapital = Math.Round(futuroCapital, 2);

            if (monto > futuroCapital + Tolerancia)
                throw new InvalidOperationException(
                    "El abono excede el capital de las cuotas futuras pendientes (" +
                    futuroCapital.ToString("N2") + "). No se modifican cuotas vencidas, parciales, pagadas o canceladas.");

            decimal nuevoCapital = Math.Round(futuroCapital - monto, 2);
            if (nuevoCapital < 0m) nuevoCapital = 0m;

            bool reducirPlazo = string.Equals(modo, "Reducir plazo", StringComparison.OrdinalIgnoreCase);
            int cantidadNueva;

            if (nuevoCapital <= Tolerancia)
            {
                cantidadNueva = 0;
            }
            else if (reducirPlazo)
            {
                decimal pagoReferencia = futuras[0].ValorCuota;
                cantidadNueva = CalcularNumeroCuotas(nuevoCapital, prm.TasaMensual, prm.DiasPeriodo, pagoReferencia);
                if (cantidadNueva < 1) cantidadNueva = 1;
                if (cantidadNueva > futuras.Count) cantidadNueva = futuras.Count;
            }
            else
            {
                cantidadNueva = futuras.Count;
            }

            var fechas = new List<DateTime>();
            var seguros = new List<decimal>();
            var gastos = new List<decimal>();
            for (int i = 0; i < cantidadNueva; i++)
            {
                fechas.Add(futuras[i].FechaPago);
                seguros.Add(futuras[i].Seguro);
                gastos.Add(futuras[i].GastoCierre);
            }

            var nuevas = cantidadNueva > 0
                ? AmortizacionService.CalcularCuotasFuturas(nuevoCapital, prm.TasaMensual, prm.DiasPeriodo,
                    prm.Tipo, fechas, seguros, gastos)
                : new List<PrestamoCuota>();

            for (int i = 0; i < cantidadNueva; i++)
            {
                var nc = nuevas[i];
                using (var cmd = new SqlCommand(@"
UPDATE PrestamosCuotas SET
    capital = @capital,
    interes = @interes,
    valorCuota = @valor,
    balance = @balance,
    estado = 'Pendiente'
WHERE idCuota = @id AND estado = 'Pendiente'", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@capital", nc.Capital);
                    cmd.Parameters.AddWithValue("@interes", nc.Interes);
                    cmd.Parameters.AddWithValue("@valor", nc.ValorCuota);
                    cmd.Parameters.AddWithValue("@balance", nc.Balance);
                    cmd.Parameters.AddWithValue("@id", futuras[i].IdCuota);
                    cmd.ExecuteNonQuery();
                }
            }

            // Las cuotas futuras que ya no se necesitan se conservan como historial,
            // pero se marcan Canceladas: nunca se usa DELETE.
            for (int i = cantidadNueva; i < futuras.Count; i++)
            {
                using (var cmd = new SqlCommand(@"
UPDATE PrestamosCuotas SET estado = 'Cancelada', balance = 0
WHERE idCuota = @id AND estado = 'Pendiente'", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", futuras[i].IdCuota);
                    cmd.ExecuteNonQuery();
                }
            }

            balancePosterior = ActualizarEstadoPrestamo(cn, tx, idPrestamo, idUsuario);
            int idRecibo = CrearRecibo(cn, tx, idPrestamo, fechaPago,
                reducirPlazo ? "Abono capital - reducir plazo" : "Abono capital - reducir cuota",
                monto, 0m, 0m, 0m, monto, balancePosterior, idUsuario);

            var detalle = new List<AplicacionDetalle>
            {
                new AplicacionDetalle(futuras[0].IdCuota, 0m, 0m, 0m, monto)
            };
            InsertarDetalles(cn, tx, idRecibo, detalle);
            return idRecibo;
        }

        private static int CalcularNumeroCuotas(decimal capital, decimal tasaMensual, int diasPeriodo, decimal pago)
        {
            if (pago <= 0) return 1;
            decimal r = (tasaMensual / 100m) * diasPeriodo / 30m;
            if (r <= 0m)
                return (int)Math.Ceiling((double)(capital / pago));

            double interes = (double)(capital * r);
            double pagoD = (double)pago;
            if (pagoD <= interes)
                return (int)Math.Ceiling((double)(capital / pago)) + 1;

            double n = -Math.Log(1.0 - interes / pagoD) / Math.Log(1.0 + (double)r);
            return (int)Math.Ceiling(n);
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
        }

        private static List<CuotaPendiente> CargarCuotasConPendiente(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            var lista = new List<CuotaPendiente>();
            using (var cmd = new SqlCommand(@"
SELECT idCuota,
       (ISNULL(seguro,0)       - ISNULL(seguroPagado,0))  AS segPend,
       (ISNULL(moraAcumulada,0)- ISNULL(moraPagada,0))    AS moraPend,
       (ISNULL(interes,0)      - ISNULL(interesPagado,0)) AS intPend,
       (ISNULL(capital,0)      - ISNULL(capitalPagado,0)) AS capPend
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado NOT IN ('Pagada','Cancelada')
  AND (ISNULL(capital,0)-ISNULL(capitalPagado,0))
    + (ISNULL(interes,0)-ISNULL(interesPagado,0))
    + (ISNULL(seguro,0)-ISNULL(seguroPagado,0))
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
                            CapitalPend = Convert.ToDecimal(rd["capPend"])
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
FROM PrestamosCuotas
WHERE idPrestamo=@id
  AND estado = 'Pendiente'
  AND fechaPago >= @fecha
  AND ISNULL(capitalPagado,0)=0
  AND ISNULL(interesPagado,0)=0
  AND ISNULL(seguroPagado,0)=0
  AND ISNULL(moraPagada,0)=0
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
            public TipoAmortizacion Tipo;
        }

        private static ParametrosPrestamo LeerParametrosPrestamo(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            var prm = new ParametrosPrestamo();
            string nombreAmort = "Saldo absoluto";
            using (var cmd = new SqlCommand(@"
SELECT ISNULL(p.capitalPendiente,0) AS capitalPendiente,
       p.tasaInteres,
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

            public AplicacionDetalle(int idCuota, decimal mora, decimal interes, decimal seguro, decimal capital)
            {
                IdCuota = idCuota;
                Mora = mora;
                Interes = interes;
                Seguro = seguro;
                Capital = capital;
            }
        }

        public static int CrearRecibo(SqlConnection cn, SqlTransaction tx, int idPrestamo, DateTime fecha,
            string tipoPago, decimal montoRecibido, decimal totalMora, decimal totalInteres,
            decimal totalSeguro, decimal totalCapital, decimal balancePosterior, int idUsuario)
        {
            string numeroRecibo = "R-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            using (var cmd = new SqlCommand(@"
INSERT INTO RecibosIngreso
(numeroRecibo, idPrestamo, fecha, tipoPago, montoRecibido, totalMora, totalInteres,
 totalSeguro, totalCapital, balancePosterior, estado, idUsuario, fechaCreacion)
VALUES
(@num, @idp, @fecha, @tipo, @monto, @mora, @interes,
 @seguro, @capital, @balance, 'Activo', @usuario, GETDATE());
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
                if (d.Mora == 0m && d.Interes == 0m && d.Seguro == 0m && d.Capital == 0m) continue;
                using (var cmd = new SqlCommand(@"
INSERT INTO RecibosIngresoDetalle
(idRecibo, idCuota, moraAplicada, interesAplicado, seguroAplicado, capitalAplicado)
VALUES (@idRecibo, @idCuota, @mora, @interes, @seguro, @capital)", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@idRecibo", idRecibo);
                    cmd.Parameters.AddWithValue("@idCuota", d.IdCuota);
                    cmd.Parameters.AddWithValue("@mora", d.Mora);
                    cmd.Parameters.AddWithValue("@interes", d.Interes);
                    cmd.Parameters.AddWithValue("@seguro", d.Seguro);
                    cmd.Parameters.AddWithValue("@capital", d.Capital);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
