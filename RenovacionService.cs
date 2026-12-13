using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public class RenovacionResultado
    {
        public int IdRenovacion;
        public int IdPrestamoNuevo;
        public decimal TotalSaldoBruto;
        public decimal Descuento;
        public decimal TotalCancelado;
        public decimal DesembolsoFinal;
    }

    /// <summary>
    /// Renovación de préstamos. Toda la operación se ejecuta en una sola
    /// transacción controlada por el formulario (COMMIT / ROLLBACK).
    /// </summary>
    public static class RenovacionService
    {
        public static RenovacionResultado Renovar(SqlConnection cn, SqlTransaction tx, int idCliente,
            IList<int> idsPrevios, decimal nuevoMonto, decimal descuento, string modalidad,
            DateTime fechaCorte, int idUsuario)
        {
            if (idsPrevios == null || idsPrevios.Count == 0)
                throw new InvalidOperationException("Agregue al menos un préstamo anterior.");
            if (idsPrevios.Count > 3)
                throw new InvalidOperationException("No se pueden renovar más de 3 préstamos a la vez.");
            if (nuevoMonto <= 0m)
                throw new InvalidOperationException("El monto del nuevo préstamo debe ser mayor que cero.");
            if (descuento < 0m)
                throw new InvalidOperationException("El descuento no puede ser negativo.");

            var vistos = new HashSet<int>();
            foreach (int id in idsPrevios)
            {
                if (!vistos.Add(id))
                    throw new InvalidOperationException("Un préstamo está repetido en la renovación.");
            }

            var previos = new List<DatosPrevio>();
            foreach (int id in idsPrevios)
                previos.Add(LeerPrevio(cn, tx, id, idCliente));

            foreach (var p in previos)
                AmortizacionService.GenerarMoraPendiente(cn, tx, p.IdPrestamo);

            string modal = string.IsNullOrWhiteSpace(modalidad) ? "Capital pendiente" : modalidad.Trim();

            decimal bruto = 0m;
            foreach (var p in previos)
            {
                p.Saldo = CalcularSaldo(cn, tx, p.IdPrestamo, modal, fechaCorte);
                if (p.Saldo < 0m) p.Saldo = 0m;
                bruto += p.Saldo;
            }
            bruto = Math.Round(bruto, 2);

            if (descuento > bruto + FinanzasService.Tolerancia)
                throw new InvalidOperationException(
                    "El descuento (" + descuento.ToString("N2") + ") no puede superar el total de saldos (" +
                    bruto.ToString("N2") + ").");

            decimal neto = Math.Round(bruto - descuento, 2);
            if (neto < 0m) neto = 0m;

            if (nuevoMonto < neto - FinanzasService.Tolerancia)
                throw new InvalidOperationException(
                    "El nuevo monto (" + nuevoMonto.ToString("N2") +
                    ") debe ser igual o superior al total de saldos a cancelar (" + neto.ToString("N2") + ").");

            decimal desembolso = Math.Round(nuevoMonto - neto, 2);
            if (desembolso < 0m)
                throw new InvalidOperationException("El desembolso final no puede ser negativo.");

            var baseP = previos[0];
            int diasPeriodo = ObtenerDiasPlazo(cn, tx, baseP.IdTipoPlazo);
            string nombreAmort = ObtenerNombreAmortizacion(cn, tx, baseP.IdTipoAmortizacion);
            var tipoAmort = AmortizacionService.ObtenerTipo(nombreAmort);
            var fechaApertura = DateTime.Today;
            var fechaPrimerPago = AmortizacionService.CalcularFechaPrimerPago(
                fechaApertura, diasPeriodo, baseP.IncluyeSabado, baseP.IncluyeDomingo);

            var input = new PrestamoInput
            {
                IdCliente = idCliente,
                IdTipoPrestamo = baseP.IdTipoPrestamo,
                IdTipoPlazo = baseP.IdTipoPlazo,
                IdTipoAmortizacion = baseP.IdTipoAmortizacion,
                Plazo = baseP.Plazo,
                DiasPeriodo = diasPeriodo,
                Monto = nuevoMonto,
                TasaMensual = baseP.Tasa,
                MontoSeguro = baseP.MontoSeguro,
                GastoCierre = baseP.GastoCierre,
                ValorMora = baseP.ValorMora,
                TipoMora = baseP.TipoMora,
                TipoSeguro = baseP.TipoSeguro,
                IncluyeSabado = baseP.IncluyeSabado,
                IncluyeDomingo = baseP.IncluyeDomingo,
                GastoCierreFinanciado = baseP.GastoCierreFinanciado,
                SeguroRepartido = baseP.SeguroRepartido,
                FechaApertura = fechaApertura,
                FechaPrimerPago = fechaPrimerPago,
                IdUsuario = idUsuario,
                DesembolsoOverride = desembolso
            };

            var parametros = new ParametrosAmortizacion
            {
                Monto = nuevoMonto,
                TasaMensual = baseP.Tasa,
                Plazo = baseP.Plazo,
                DiasPeriodo = diasPeriodo,
                Tipo = tipoAmort,
                FechaApertura = fechaApertura,
                FechaPrimerPago = fechaPrimerPago,
                IncluyeSabado = baseP.IncluyeSabado,
                IncluyeDomingo = baseP.IncluyeDomingo,
                MontoSeguro = baseP.MontoSeguro,
                SeguroRepartido = baseP.SeguroRepartido,
                GastoCierre = baseP.GastoCierre,
                GastoCierreFinanciado = baseP.GastoCierreFinanciado
            };
            var resultado = AmortizacionService.Calcular(parametros);

            int idPrestamoNuevo = PrestamoService.CrearPrestamo(cn, tx, input, resultado);

            int idRenovacion;
            using (var cmd = new SqlCommand(@"
INSERT INTO Renovaciones
(idCliente, idPrestamoNuevo, fecha, totalSaldoCancelado, desembolsoFinal, idUsuario, fechaCreacion)
VALUES (@idCliente, @idNuevo, @fecha, @total, @desembolso, @usuario, GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
            {
                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                cmd.Parameters.AddWithValue("@idNuevo", idPrestamoNuevo);
                cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
                cmd.Parameters.AddWithValue("@total", neto);
                cmd.Parameters.AddWithValue("@desembolso", desembolso);
                cmd.Parameters.AddWithValue("@usuario", idUsuario > 0 ? (object)idUsuario : DBNull.Value);
                idRenovacion = Convert.ToInt32(cmd.ExecuteScalar());
            }

            // Reparto del descuento entre los préstamos, proporcional a su saldo.
            decimal descuentoAsignado = 0m;
            for (int idx = 0; idx < previos.Count; idx++)
            {
                var p = previos[idx];
                decimal descuentoP;
                if (idx == previos.Count - 1)
                    descuentoP = Math.Round(descuento - descuentoAsignado, 2);
                else
                    descuentoP = bruto <= 0m ? 0m : Math.Round(descuento * (p.Saldo / bruto), 2);

                if (descuentoP < 0m) descuentoP = 0m;
                if (descuentoP > p.Saldo) descuentoP = p.Saldo;
                descuentoAsignado += descuentoP;

                ProcesarPrevio(cn, tx, p, modal, fechaCorte, descuentoP, idRenovacion, idUsuario);
            }

            return new RenovacionResultado
            {
                IdRenovacion = idRenovacion,
                IdPrestamoNuevo = idPrestamoNuevo,
                TotalSaldoBruto = bruto,
                Descuento = descuento,
                TotalCancelado = neto,
                DesembolsoFinal = desembolso
            };
        }

        /// <summary>
        /// Calcula (sin escribir nada) el saldo de un préstamo según la
        /// modalidad de renovación. Se usa para la vista previa del formulario.
        /// </summary>
        public static decimal CalcularSaldoPrevio(SqlConnection cn, int idPrestamo, int idCliente,
            string modalidad, DateTime fechaCorte)
        {
            using (var cmd = new SqlCommand("SELECT idCliente FROM Prestamo WHERE idPrestamo=@id", cn))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                object o = cmd.ExecuteScalar();
                if (o == null || o == DBNull.Value)
                    throw new InvalidOperationException("Préstamo " + idPrestamo + " no encontrado.");
                if (Convert.ToInt32(o) != idCliente)
                    throw new InvalidOperationException("El préstamo seleccionado no pertenece al cliente.");
            }

            string modal = string.IsNullOrWhiteSpace(modalidad) ? "Capital pendiente" : modalidad.Trim();
            decimal saldo = CalcularSaldo(cn, null, idPrestamo, modal, fechaCorte);
            return saldo < 0m ? 0m : Math.Round(saldo, 2);
        }

        private sealed class DatosPrevio
        {
            public int IdPrestamo;
            public int IdCliente;
            public string NumeroPrestamo;
            public int IdTipoPrestamo;
            public int IdTipoPlazo;
            public int IdTipoAmortizacion;
            public int Plazo;
            public decimal Tasa;
            public bool IncluyeSabado;
            public bool IncluyeDomingo;
            public decimal MontoSeguro;
            public decimal GastoCierre;
            public bool GastoCierreFinanciado;
            public bool SeguroRepartido;
            public string TipoMora;
            public decimal ValorMora;
            public string TipoSeguro;
            public decimal Saldo;
        }

        private static DatosPrevio LeerPrevio(SqlConnection cn, SqlTransaction tx, int idPrestamo, int idCliente)
        {
            using (var cmd = new SqlCommand(@"
SELECT idPrestamo, idCliente, numeroPrestamo, idTipoPrestamo, idTipoPlazo, idTipoAmortizacion,
       plazo, tasaInteres, incluyeSabado, incluyeDomingo, montoSeguro, gastoCierre,
       gastoCierreFinanciado, seguroRepartido, tipoMora, valorMora, tipoSeguro, estado
FROM Prestamo WHERE idPrestamo=@id", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read())
                        throw new InvalidOperationException("Préstamo " + idPrestamo + " no encontrado.");

                    if (Convert.ToInt32(rd["idCliente"]) != idCliente)
                        throw new InvalidOperationException(
                            "El préstamo " + Convert.ToString(rd["numeroPrestamo"]) +
                            " no pertenece al cliente seleccionado.");

                    string estado = Convert.ToString(rd["estado"]);
                    if (estado == "Renovado" || estado == "Cancelado" || estado == "Saldado")
                        throw new InvalidOperationException(
                            "El préstamo " + Convert.ToString(rd["numeroPrestamo"]) +
                            " ya está cerrado (" + estado + ") y no puede renovarse.");

                    return new DatosPrevio
                    {
                        IdPrestamo = idPrestamo,
                        IdCliente = idCliente,
                        NumeroPrestamo = Convert.ToString(rd["numeroPrestamo"]),
                        IdTipoPrestamo = Convert.ToInt32(rd["idTipoPrestamo"]),
                        IdTipoPlazo = Convert.ToInt32(rd["idTipoPlazo"]),
                        IdTipoAmortizacion = Convert.ToInt32(rd["idTipoAmortizacion"]),
                        Plazo = Convert.ToInt32(rd["plazo"]),
                        Tasa = Convert.ToDecimal(rd["tasaInteres"]),
                        IncluyeSabado = rd["incluyeSabado"] != DBNull.Value && Convert.ToBoolean(rd["incluyeSabado"]),
                        IncluyeDomingo = rd["incluyeDomingo"] != DBNull.Value && Convert.ToBoolean(rd["incluyeDomingo"]),
                        MontoSeguro = rd["montoSeguro"] != DBNull.Value ? Convert.ToDecimal(rd["montoSeguro"]) : 0m,
                        GastoCierre = rd["gastoCierre"] != DBNull.Value ? Convert.ToDecimal(rd["gastoCierre"]) : 0m,
                        GastoCierreFinanciado = rd["gastoCierreFinanciado"] != DBNull.Value && Convert.ToBoolean(rd["gastoCierreFinanciado"]),
                        SeguroRepartido = rd["seguroRepartido"] != DBNull.Value && Convert.ToBoolean(rd["seguroRepartido"]),
                        TipoMora = rd["tipoMora"] != DBNull.Value ? Convert.ToString(rd["tipoMora"]) : null,
                        ValorMora = rd["valorMora"] != DBNull.Value ? Convert.ToDecimal(rd["valorMora"]) : 0m,
                        TipoSeguro = rd["tipoSeguro"] != DBNull.Value ? Convert.ToString(rd["tipoSeguro"]) : null
                    };
                }
            }
        }

        private static int ObtenerDiasPlazo(SqlConnection cn, SqlTransaction tx, int idTipoPlazo)
        {
            using (var cmd = new SqlCommand("SELECT ISNULL(dias,30) FROM TiposPlazo WHERE idTipoPLAZO=@id", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idTipoPlazo);
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? 30 : Convert.ToInt32(o);
            }
        }

        private static string ObtenerNombreAmortizacion(SqlConnection cn, SqlTransaction tx, int idTipoAmort)
        {
            using (var cmd = new SqlCommand("SELECT nombre FROM TiposAmortizacion WHERE idTipoAmortizacion=@id", cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idTipoAmort);
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? "Saldo absoluto" : Convert.ToString(o);
            }
        }

        private static decimal CalcularSaldo(SqlConnection cn, SqlTransaction tx, int idPrestamo,
            string modalidad, DateTime fechaCorte)
        {
            if (modalidad == "Capital pendiente")
            {
                return FinanzasService.ObtenerCapitalPendiente(cn, tx, idPrestamo);
            }

            string filtroFecha = modalidad == "Saldo a una fecha" ? " AND fechaPago <= @corte" : "";
            string sql = @"
SELECT ISNULL(SUM(ROUND(
       (ISNULL(capital,0)      - ISNULL(capitalPagado,0))
     + (ISNULL(interes,0)      - ISNULL(interesPagado,0))
     + (ISNULL(seguro,0)       - ISNULL(seguroPagado,0))
     + (ISNULL(moraAcumulada,0)- ISNULL(moraPagada,0)), 2)), 0)
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado NOT IN ('Pagada','Cancelada')" + filtroFecha;

            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                if (modalidad == "Saldo a una fecha") cmd.Parameters.AddWithValue("@corte", fechaCorte.Date);
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o);
            }
        }

        private sealed class DetRenov
        {
            public int IdCuota;
            public decimal Mora;
            public decimal Interes;
            public decimal Seguro;
            public decimal Capital;
        }

        private static void ProcesarPrevio(SqlConnection cn, SqlTransaction tx, DatosPrevio p,
            string modalidad, DateTime fechaCorte, decimal descuento, int idRenovacion, int idUsuario)
        {
            var detalles = new List<DetRenov>();

            string filtroFecha = modalidad == "Saldo a una fecha" ? " AND fechaPago <= @corte" : "";
            string sql;
            if (modalidad == "Capital pendiente")
            {
                sql = @"
SELECT idCuota, 0 AS mora, 0 AS interes, 0 AS seguro,
       (ISNULL(capital,0)-ISNULL(capitalPagado,0)) AS capital
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado NOT IN ('Pagada','Cancelada')
  AND (ISNULL(capital,0)-ISNULL(capitalPagado,0)) > 0" + filtroFecha + @"
ORDER BY numeroCuota";
            }
            else
            {
                sql = @"
SELECT idCuota,
       (ISNULL(moraAcumulada,0)-ISNULL(moraPagada,0)) AS mora,
       (ISNULL(interes,0)-ISNULL(interesPagado,0)) AS interes,
       (ISNULL(seguro,0)-ISNULL(seguroPagado,0)) AS seguro,
       (ISNULL(capital,0)-ISNULL(capitalPagado,0)) AS capital
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado NOT IN ('Pagada','Cancelada')" + filtroFecha + @"
ORDER BY numeroCuota";
            }

            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", p.IdPrestamo);
                if (modalidad == "Saldo a una fecha") cmd.Parameters.AddWithValue("@corte", fechaCorte.Date);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var d = new DetRenov
                        {
                            IdCuota = Convert.ToInt32(rd["idCuota"]),
                            Mora = Convert.ToDecimal(rd["mora"]),
                            Interes = Convert.ToDecimal(rd["interes"]),
                            Seguro = Convert.ToDecimal(rd["seguro"]),
                            Capital = Convert.ToDecimal(rd["capital"])
                        };
                        if (d.Mora > 0m || d.Interes > 0m || d.Seguro > 0m || d.Capital > 0m)
                            detalles.Add(d);
                    }
                }
            }

            if (descuento > 0m)
                AplicarDescuento(detalles, descuento);

            decimal totalMora = 0m, totalInteres = 0m, totalSeguro = 0m, totalCapital = 0m;
            foreach (var d in detalles)
            {
                totalMora += d.Mora;
                totalInteres += d.Interes;
                totalSeguro += d.Seguro;
                totalCapital += d.Capital;
            }
            decimal neto = Math.Round(totalMora + totalInteres + totalSeguro + totalCapital, 2);

            // Cerrar TODAS las cuotas no pagadas: así no quedan saldos pendientes
            // en un préstamo cerrado. Se conserva la fila (historial), no se borra.
            using (var cmdCancel = new SqlCommand(@"
UPDATE PrestamosCuotas SET estado='Cancelada', balance=0
WHERE idPrestamo=@id AND estado NOT IN ('Pagada','Cancelada')", cn, tx))
            {
                cmdCancel.Parameters.AddWithValue("@id", p.IdPrestamo);
                cmdCancel.ExecuteNonQuery();
            }

            int idRecibo = FinanzasService.CrearRecibo(cn, tx, p.IdPrestamo, DateTime.Now, "Renovación",
                neto, totalMora, totalInteres, totalSeguro, totalCapital, 0m, idUsuario);

            foreach (var d in detalles)
            {
                if (d.Mora == 0m && d.Interes == 0m && d.Seguro == 0m && d.Capital == 0m) continue;
                using (var cmdDet = new SqlCommand(@"
INSERT INTO RecibosIngresoDetalle
(idRecibo, idCuota, moraAplicada, interesAplicado, seguroAplicado, capitalAplicado)
VALUES (@idRecibo, @idCuota, @mora, @interes, @seguro, @capital)", cn, tx))
                {
                    cmdDet.Parameters.AddWithValue("@idRecibo", idRecibo);
                    cmdDet.Parameters.AddWithValue("@idCuota", d.IdCuota);
                    cmdDet.Parameters.AddWithValue("@mora", d.Mora);
                    cmdDet.Parameters.AddWithValue("@interes", d.Interes);
                    cmdDet.Parameters.AddWithValue("@seguro", d.Seguro);
                    cmdDet.Parameters.AddWithValue("@capital", d.Capital);
                    cmdDet.ExecuteNonQuery();
                }
            }

            using (var cmdDet = new SqlCommand(@"
INSERT INTO RenovacionesDetalle
(idRenovacion, idPrestamoAnterior, baseSaldo, montoCancelado, descuento, idRecibo)
VALUES (@idRenovacion, @idPrevio, @base, @monto, @descuento, @idRecibo)", cn, tx))
            {
                cmdDet.Parameters.AddWithValue("@idRenovacion", idRenovacion);
                cmdDet.Parameters.AddWithValue("@idPrevio", p.IdPrestamo);
                cmdDet.Parameters.AddWithValue("@base", modalidad);
                cmdDet.Parameters.AddWithValue("@monto", neto);
                cmdDet.Parameters.AddWithValue("@descuento", descuento);
                cmdDet.Parameters.AddWithValue("@idRecibo", idRecibo);
                cmdDet.ExecuteNonQuery();
            }

            using (var cmdUpd = new SqlCommand(@"
UPDATE Prestamo SET estado='Renovado', capitalPendiente=0,
       fechaModificacion=GETDATE(), idUsuarioModificacion=@usuario
WHERE idPrestamo=@id", cn, tx))
            {
                cmdUpd.Parameters.AddWithValue("@usuario", idUsuario > 0 ? (object)idUsuario : DBNull.Value);
                cmdUpd.Parameters.AddWithValue("@id", p.IdPrestamo);
                cmdUpd.ExecuteNonQuery();
            }
        }

        private static void AplicarDescuento(List<DetRenov> detalles, decimal descuento)
        {
            decimal resto = descuento;
            for (int i = detalles.Count - 1; i >= 0 && resto > 0m; i--)
            {
                var d = detalles[i];

                decimal q = Math.Min(resto, d.Capital); d.Capital -= q; resto -= q;
                if (resto > 0m) { q = Math.Min(resto, d.Interes); d.Interes -= q; resto -= q; }
                if (resto > 0m) { q = Math.Min(resto, d.Seguro); d.Seguro -= q; resto -= q; }
                if (resto > 0m) { q = Math.Min(resto, d.Mora); d.Mora -= q; resto -= q; }

                detalles[i] = d;
            }
            if (resto > FinanzasService.Tolerancia)
                throw new InvalidOperationException("No se pudo aplicar el descuento solicitado.");
        }
    }
}
