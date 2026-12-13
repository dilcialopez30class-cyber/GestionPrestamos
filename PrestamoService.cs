using System;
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

        public static int CrearPrestamo(SqlConnection cn, SqlTransaction tx, PrestamoInput input,
            ResultadoAmortizacion resultado)
        {
            if (input == null) throw new ArgumentNullException("input");
            if (resultado == null || resultado.Cuotas == null || resultado.Cuotas.Count == 0)
                throw new InvalidOperationException("No hay cronograma calculado.");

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
                cmd.Parameters.AddWithValue("@desembolso",
                    input.DesembolsoOverride.HasValue ? input.DesembolsoOverride.Value : resultado.Desembolso);
                cmd.Parameters.AddWithValue("@fechaApertura", input.FechaApertura.Date);
                cmd.Parameters.AddWithValue("@fechaPrimerPago", input.FechaPrimerPago.Date);
                cmd.Parameters.AddWithValue("@capitalPendiente", input.Monto);
                cmd.Parameters.AddWithValue("@idUsuario", input.IdUsuario > 0 ? (object)input.IdUsuario : DBNull.Value);
                idPrestamo = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var c in resultado.Cuotas)
            {
                // balance inicial = pendiente real de la cuota (sin gasto de cierre,
                // que no es un concepto que se pague por separado en el recibo).
                decimal balance = Math.Round(c.Capital + c.Interes + c.Seguro + c.MoraAcumulada, 2);
                using (var cmd2 = new SqlCommand(@"
INSERT INTO PrestamosCuotas
(idPrestamo, numeroCuota, fechaPago, capital, interes, seguro, gastoCierre, moraAcumulada,
 moraPeriodos, valorCuota, capitalPagado, interesPagado, seguroPagado, moraPagada, balance, estado)
VALUES
(@idPrestamo, @numeroCuota, @fechaPago, @capital, @interes, @seguro, @gastoCierre, @mora,
 0, @valorCuota, 0, 0, 0, 0, @balance, 'Pendiente');", cn, tx))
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
            }

            return idPrestamo;
        }
    }
}
