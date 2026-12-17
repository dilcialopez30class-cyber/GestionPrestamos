using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Threading;

namespace GestionPrestamos
{
    public class PrestamoInput
    {
        public int IdCliente;
        public int IdTipoPrestamo;
        public int IdTipoPlazo;
        public int IdTipoAmortizacion;
        public int Plazo;
        public int DiasPeriodo;
        public decimal Monto;
        public decimal TasaMensual;
        public decimal MontoSeguro;
        public decimal GastoCierre;
        public decimal ValorMora;
        public string TipoMora;
        public string TipoSeguro;
        public bool IncluyeSabado;
        public bool IncluyeDomingo;
        public bool GastoCierreFinanciado;
        public bool SeguroRepartido;
        public DateTime FechaApertura;
        public DateTime FechaPrimerPago;
        public int IdUsuario;
        public string NumeroPrestamo;
        // Cuando se renueva, el desembolso real es (nuevo monto - saldos cancelados),
        // no (monto - gasto de cierre). Si tiene valor, se usa este.
        public decimal? DesembolsoOverride;
        // En renovación, los préstamos que se cancelan dejan de consumir el
        // límite del cliente dentro de la misma transacción.
        public IList<int> PrestamosQueSeCancelan;
    }

    /// <summary>
    /// Alta de préstamos. Centraliza la persistencia del préstamo y su
    /// cronograma para que la apertura y las pruebas usen exactamente la
    /// misma lógica. El balance inicial de cada cuota se guarda como el
    /// pendiente real (capital + interés + seguro + mora).
    /// </summary>
    public static class PrestamoService
    {
        private static int _secuencia;

        public static decimal ObtenerCreditoDisponible(SqlConnection cn, SqlTransaction tx, int idCliente,
            IList<int> idsExcluidos = null)
        {
            string bloqueo = tx == null ? string.Empty : " WITH (UPDLOCK, HOLDLOCK)";
            string sql = @"
SELECT TOP 1 ISNULL(c.limiteCredito,0),
       ISNULL((SELECT SUM(ISNULL(p.capitalPendiente,0)) FROM Prestamo p
               WHERE p.idCliente=c.idCliente AND p.estado='Activo'" +
               (idsExcluidos != null && idsExcluidos.Count > 0
                   ? " AND p.idPrestamo NOT IN (" + string.Join(",", new List<int>(idsExcluidos).ConvertAll(x => x.ToString()).ToArray()) + ")"
                   : string.Empty) + @"),0) AS capitalEnUso
FROM Clientes c" + bloqueo + @" WHERE c.idCliente=@id
   AND UPPER(LTRIM(RTRIM(CONVERT(nvarchar(30),c.estado)))) IN ('1','ACTIVO','ACTIVE');";
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idCliente);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read())
                        throw new InvalidOperationException("El cliente no existe o está inactivo.");
                    decimal limite = Convert.ToDecimal(rd[0]);
                    decimal enUso = Convert.ToDecimal(rd[1]);
                    decimal disponible = AmortizacionService.Redondear(limite - enUso);
                    return disponible > 0m ? disponible : 0m;
                }
            }
        }

        public static int CrearPrestamo(SqlConnection cn, SqlTransaction tx, PrestamoInput input,
            ResultadoAmortizacion resultado)
        {
            if (input == null) throw new ArgumentNullException("input");
            if (cn == null) throw new ArgumentNullException("cn");
            if (tx == null) throw new InvalidOperationException("La apertura del préstamo requiere una transacción activa.");
            if (resultado == null || resultado.Cuotas == null || resultado.Cuotas.Count == 0)
                throw new InvalidOperationException("No hay cronograma calculado.");
            if (input.Monto <= 0m || input.Plazo <= 0 || input.DiasPeriodo <= 0 || input.TasaMensual < 0m)
                throw new InvalidOperationException("Los parámetros financieros del préstamo no son válidos.");
            if (input.MontoSeguro < 0m || input.GastoCierre < 0m)
                throw new InvalidOperationException("El seguro y el gasto de cierre no pueden ser negativos.");
            decimal desembolso = input.DesembolsoOverride.HasValue
                ? input.DesembolsoOverride.Value : resultado.Desembolso;
            if (desembolso < 0m)
                throw new InvalidOperationException("El desembolso no puede ser negativo.");

            bool saldoFijo;
            using (var cmdTipo = new SqlCommand(
                "SELECT ISNULL(nombre,'') FROM TiposAmortizacion WHERE idTipoAmortizacion=@id", cn, tx))
            {
                cmdTipo.Parameters.AddWithValue("@id", input.IdTipoAmortizacion);
                object valor = cmdTipo.ExecuteScalar();
                if (valor == null) throw new InvalidOperationException("El tipo de amortización no existe.");
                saldoFijo = AmortizacionService.ObtenerTipo(Convert.ToString(valor)) == TipoAmortizacion.SaldoFijo;
            }

            decimal creditoDisponible = ObtenerCreditoDisponible(cn, tx, input.IdCliente, input.PrestamosQueSeCancelan);
            if (input.Monto > creditoDisponible)
                throw new InvalidOperationException("El monto (" + input.Monto.ToString("N2") +
                    ") supera el crédito disponible del cliente (" + creditoDisponible.ToString("N2") + ").");

            string numero = string.IsNullOrWhiteSpace(input.NumeroPrestamo)
                ? "P-" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + "-" + Interlocked.Increment(ref _secuencia).ToString("D3")
                : input.NumeroPrestamo.Trim();

            int idPrestamo;
            using (var cmd = new SqlCommand(@"
INSERT INTO Prestamo
(numeroPrestamo, idCliente, idTipoPrestamo, monto, plazo, tasaInteres, idTipoPlazo, idTipoAmortizacion,
 incluyeSabado, incluyeDomingo, tipoMora, valorMora, tipoSeguro, seguroRepartido, montoSeguro,
 gastoCierre, gastoCierreFinanciado, desembolso, fechaApertura, fechaPrimerPago, capitalPendiente,
 estado, fechaCreacion, idUsuarioCreacion)
VALUES
(@numeroPrestamo, @idCliente, @idTipoPrestamo, @monto, @plazo, @tasa, @idTipoPlazo, @idTipoAmort,
 @incluyeSabado, @incluyeDomingo, @tipoMora, @valorMora, @tipoSeguro, @seguroRepartido, @montoSeguro,
 @gastoCierre, @gastoFinanciado, @desembolso, @fechaApertura, @fechaPrimerPago, @capitalPendiente,
 'Activo', GETDATE(), @idUsuario);
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
            {
                cmd.Parameters.AddWithValue("@numeroPrestamo", numero);
                cmd.Parameters.AddWithValue("@idCliente", input.IdCliente);
                cmd.Parameters.AddWithValue("@idTipoPrestamo", input.IdTipoPrestamo);
                cmd.Parameters.AddWithValue("@monto", input.Monto);
                cmd.Parameters.AddWithValue("@plazo", input.Plazo);
                cmd.Parameters.AddWithValue("@tasa", input.TasaMensual);
                cmd.Parameters.AddWithValue("@idTipoPlazo", input.IdTipoPlazo);
                cmd.Parameters.AddWithValue("@idTipoAmort", input.IdTipoAmortizacion);
                cmd.Parameters.AddWithValue("@incluyeSabado", input.IncluyeSabado);
                cmd.Parameters.AddWithValue("@incluyeDomingo", input.IncluyeDomingo);
                cmd.Parameters.AddWithValue("@tipoMora", string.IsNullOrWhiteSpace(input.TipoMora) ? (object)DBNull.Value : input.TipoMora.Trim());
                cmd.Parameters.AddWithValue("@valorMora", input.ValorMora > 0m ? (object)input.ValorMora : DBNull.Value);
                cmd.Parameters.AddWithValue("@tipoSeguro", string.IsNullOrWhiteSpace(input.TipoSeguro) ? (object)DBNull.Value : input.TipoSeguro.Trim());
                cmd.Parameters.AddWithValue("@seguroRepartido", input.SeguroRepartido);
                cmd.Parameters.AddWithValue("@montoSeguro", input.MontoSeguro);
                cmd.Parameters.AddWithValue("@gastoCierre", input.GastoCierre);
                cmd.Parameters.AddWithValue("@gastoFinanciado", input.GastoCierreFinanciado);
                cmd.Parameters.AddWithValue("@desembolso", desembolso);
                cmd.Parameters.AddWithValue("@fechaApertura", input.FechaApertura.Date);
                cmd.Parameters.AddWithValue("@fechaPrimerPago", input.FechaPrimerPago.Date);
                cmd.Parameters.AddWithValue("@capitalPendiente", input.Monto);
                cmd.Parameters.AddWithValue("@idUsuario", input.IdUsuario > 0 ? (object)input.IdUsuario : DBNull.Value);
                idPrestamo = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var c in resultado.Cuotas)
            {
                // Balance cobrable de la cuota, incluido el gasto financiado.
                decimal balance = AmortizacionService.Redondear(
                    c.Capital + c.Interes + c.Seguro + c.GastoCierre + c.MoraAcumulada);
                using (var cmd2 = new SqlCommand(@"
INSERT INTO PrestamosCuotas
(idPrestamo, numeroCuota, fechaPago, capital, interes, seguro, gastoCierre, moraAcumulada,
 moraPeriodos, valorCuota, capitalPagado, interesPagado, seguroPagado, moraPagada, gastoCierrePagado, balance, estado)
VALUES
(@idPrestamo, @numeroCuota, @fechaPago, @capital, @interes, @seguro, @gastoCierre, @mora,
 0, @valorCuota, 0, 0, 0, 0, 0, @balance, 'Pendiente');", cn, tx))
                {
                    cmd2.Parameters.AddWithValue("@idPrestamo", idPrestamo);
                    cmd2.Parameters.AddWithValue("@numeroCuota", c.NumeroCuota);
                    cmd2.Parameters.AddWithValue("@fechaPago", c.FechaPago.Date);
                    cmd2.Parameters.AddWithValue("@capital", c.Capital);
                    cmd2.Parameters.AddWithValue("@interes", c.Interes);
                    cmd2.Parameters.AddWithValue("@seguro", c.Seguro);
                    cmd2.Parameters.AddWithValue("@gastoCierre", c.GastoCierre);
                    cmd2.Parameters.AddWithValue("@mora", c.MoraAcumulada);
                    cmd2.Parameters.AddWithValue("@valorCuota", c.ValorCuota);
                    cmd2.Parameters.AddWithValue("@balance", balance);
                    cmd2.ExecuteNonQuery();
                }

                // Saldo fijo conserva la vista previa completa, pero sólo la
                // primera cuota se materializa al aperturar el préstamo.
                if (saldoFijo) break;
            }

            return idPrestamo;
        }
    }
}
