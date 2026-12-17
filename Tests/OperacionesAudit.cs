using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos.Tests
{
    internal static partial class Program
    {
        private static void EjecutarAuditoriaOperaciones()
        {
            Test20_CalculosPlazosYConceptos();
            Test21_SaldoFijoProgresivo();
            Test22_GastoCierreFinanciadoCobrable();
            Test23_LimiteCreditoEnServidor();
            Test24_RenovacionDesembolsoYCondonacion();
        }

        private static ParametrosAmortizacion ParametrosPrueba(decimal monto, int plazo, decimal tasa,
            int dias, TipoAmortizacion tipo)
        {
            return new ParametrosAmortizacion
            {
                Monto = monto,
                TasaMensual = tasa,
                Plazo = plazo,
                DiasPeriodo = dias,
                Tipo = tipo,
                FechaApertura = new DateTime(2026, 1, 5),
                FechaPrimerPago = AmortizacionService.CalcularFechaPrimerPago(
                    new DateTime(2026, 1, 5), dias, false, false),
                IncluyeSabado = false,
                IncluyeDomingo = false,
                MontoSeguro = 0m,
                SeguroRepartido = false,
                GastoCierre = 0m,
                GastoCierreFinanciado = false
            };
        }

        private static int CrearPrestamoAvanzado(int idCliente, ParametrosAmortizacion p,
            int idTipoPlazo, int idTipoAmortizacion, string tipoMora = null, decimal valorMora = 0m)
        {
            ResultadoAmortizacion resultado = AmortizacionService.Calcular(p);
            var input = new PrestamoInput
            {
                IdCliente = idCliente,
                IdTipoPrestamo = 1,
                IdTipoPlazo = idTipoPlazo,
                IdTipoAmortizacion = idTipoAmortizacion,
                Plazo = p.Plazo,
                DiasPeriodo = p.DiasPeriodo,
                Monto = p.Monto,
                TasaMensual = p.TasaMensual,
                MontoSeguro = p.MontoSeguro,
                GastoCierre = p.GastoCierre,
                ValorMora = valorMora,
                TipoMora = tipoMora,
                TipoSeguro = p.MontoSeguro > 0m ? "Monto fijo" : "Ninguno",
                IncluyeSabado = p.IncluyeSabado,
                IncluyeDomingo = p.IncluyeDomingo,
                GastoCierreFinanciado = p.GastoCierreFinanciado,
                SeguroRepartido = p.SeguroRepartido,
                FechaApertura = p.FechaApertura,
                FechaPrimerPago = p.FechaPrimerPago,
                IdUsuario = _idUsuario,
                NumeroPrestamo = "QA-AUD-" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + "-" +
                                 System.Threading.Interlocked.Increment(ref _secuenciaPrestamo).ToString("D4")
            };
            return EnTx<int>((cn, tx) => PrestamoService.CrearPrestamo(cn, tx, input, resultado));
        }

        private static void Test20_CalculosPlazosYConceptos()
        {
            Linea("");
            Linea("--- 20. Fórmulas, nueve plazos, seguro, gasto y fechas ---");
            try
            {
                int[] dias = { 1, 2, 7, 14, 15, 30, 90, 180, 365 };
                foreach (int d in dias)
                {
                    var p = ParametrosPrueba(1200m, 3, 6m, d, TipoAmortizacion.SaldoAbsoluto);
                    p.MontoSeguro = 100m;
                    p.SeguroRepartido = true;
                    p.GastoCierre = 90m;
                    p.GastoCierreFinanciado = true;
                    var r = AmortizacionService.Calcular(p);
                    decimal interesEsperado = AmortizacionService.Redondear(1200m * (0.06m * d / 30m));
                    Check(r.Cuotas.Count == 3, "Plazo " + d + " días", "tres cuotas de vista previa");
                    CheckIgual(400m, r.Cuotas[0].Capital, "Plazo " + d + " días", "capital absoluto");
                    CheckIgual(interesEsperado, r.Cuotas[0].Interes, "Plazo " + d + " días", "tasa mensual convertida");
                    CheckIgual(100m, r.TotalSeguro, "Plazo " + d + " días", "seguro repartido conserva total");
                    CheckIgual(90m, r.Cuotas[0].GastoCierre + r.Cuotas[1].GastoCierre + r.Cuotas[2].GastoCierre,
                        "Plazo " + d + " días", "gasto financiado conserva total");
                    CheckIgual(0m, r.Cuotas[2].Balance, "Plazo " + d + " días", "balance final cero");
                }

                var noFin = ParametrosPrueba(1200m, 3, 6m, 30, TipoAmortizacion.SaldoAbsoluto);
                noFin.GastoCierre = 100m;
                noFin.GastoCierreFinanciado = false;
                noFin.MontoSeguro = 25m;
                noFin.SeguroRepartido = false;
                var rNoFin = AmortizacionService.Calcular(noFin);
                CheckIgual(1100m, rNoFin.Desembolso, "Gasto no financiado", "desembolso = monto - gasto");
                CheckIgual(0m, rNoFin.Cuotas[0].GastoCierre + rNoFin.Cuotas[1].GastoCierre + rNoFin.Cuotas[2].GastoCierre,
                    "Gasto no financiado", "no se agrega a cuotas");
                CheckIgual(75m, rNoFin.TotalSeguro, "Seguro fijo", "mismo monto en cada cuota");

                var ins = ParametrosPrueba(1200m, 3, 6m, 30, TipoAmortizacion.SaldoInsoluto);
                var rIns = AmortizacionService.Calcular(ins);
                decimal i = 0.06m;
                decimal cuota = AmortizacionService.Redondear(1200m * i / (1m - (decimal)Math.Pow(1.06, -3)));
                CheckIgual(cuota, rIns.Cuotas[0].Capital + rIns.Cuotas[0].Interes,
                    "Saldo insoluto", "cuota financiera de referencia");
                Check(rIns.Cuotas[0].Interes > rIns.Cuotas[1].Interes &&
                      rIns.Cuotas[1].Interes > rIns.Cuotas[2].Interes,
                    "Saldo insoluto", "interés decreciente");
                CheckIgual(0m, rIns.Cuotas[2].Balance, "Saldo insoluto", "última cuota ajusta balance a cero");

                var fijo = ParametrosPrueba(1200m, 3, 6m, 30, TipoAmortizacion.SaldoFijo);
                var rFijo = AmortizacionService.Calcular(fijo);
                CheckIgual(400m, rFijo.Cuotas[0].Capital, "Saldo fijo", "capital M/n");
                Check(rFijo.Cuotas[0].Interes > rFijo.Cuotas[1].Interes &&
                      rFijo.Cuotas[1].Interes > rFijo.Cuotas[2].Interes,
                    "Saldo fijo", "interés sobre capital pendiente");
                CheckIgual(0m, rFijo.Cuotas[2].Balance, "Saldo fijo", "balance final cero en vista previa");

                var diario = ParametrosPrueba(100m, 3, 1m, 1, TipoAmortizacion.SaldoAbsoluto);
                diario.FechaApertura = new DateTime(2026, 1, 2); // viernes
                diario.FechaPrimerPago = new DateTime(2026, 1, 3); // sábado: el usuario pudo editarla
                var rDiario = AmortizacionService.Calcular(diario);
                Check(rDiario.Cuotas[0].FechaPago == new DateTime(2026, 1, 5) &&
                      rDiario.Cuotas[1].FechaPago == new DateTime(2026, 1, 6) &&
                      rDiario.Cuotas[2].FechaPago == new DateTime(2026, 1, 7),
                    "Plazo diario", "excluye sábado y domingo sin perder cuotas");
            }
            catch (Exception ex) { Fallo("Cálculos/plazos: " + ex.ToString()); }
        }

        private static void Test21_SaldoFijoProgresivo()
        {
            Linea("");
            Linea("--- 21. Saldo fijo: persistencia y generación progresiva ---");
            try
            {
                int cli = CrearCliente("QA-FP-" + Guid.NewGuid().ToString("N").Substring(0, 10), "qa-fijo@example.com");
                var p = ParametrosPrueba(900m, 3, 5m, 30, TipoAmortizacion.SaldoFijo);
                p.FechaApertura = DateTime.Today;
                p.FechaPrimerPago = DateTime.Today.AddMonths(1);
                int id = CrearPrestamoAvanzado(cli, p, 6, 3);

                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id",
                    x => x.AddWithValue("@id", id)) == 1,
                    "Saldo fijo progresivo", "apertura guarda solamente la primera cuota");

                decimal bp;
                Pago(id, DateTime.Today, 100m, out bp);
                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id",
                    x => x.AddWithValue("@id", id)) == 1,
                    "Saldo fijo progresivo", "pago parcial no genera la siguiente");

                var c1 = LeerCuota(id, 1);
                Pago(id, DateTime.Today, c1.Balance, out bp);
                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id",
                    x => x.AddWithValue("@id", id)) == 2,
                    "Saldo fijo progresivo", "al saldar cuota 1 se genera solamente cuota 2");
                if (Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id AND numeroCuota=2",
                    x => x.AddWithValue("@id", id)) == 1)
                {
                    var c2 = LeerCuota(id, 2);
                    CheckIgual(300m, c2.Capital, "Saldo fijo progresivo", "capital de cuota 2");
                    CheckIgual(30m, c2.Interes, "Saldo fijo progresivo", "interés sobre 600 pendientes");
                    Pago(id, DateTime.Today, c2.Balance, out bp);
                }

                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id",
                    x => x.AddWithValue("@id", id)) == 3,
                    "Saldo fijo progresivo", "al saldar cuota 2 se genera solamente cuota 3");
                if (Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id AND numeroCuota=3",
                    x => x.AddWithValue("@id", id)) == 1)
                {
                    var c3 = LeerCuota(id, 3);
                    CheckIgual(15m, c3.Interes, "Saldo fijo progresivo", "interés final sobre 300");
                    Pago(id, DateTime.Today, c3.Balance, out bp);
                }
                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id",
                    x => x.AddWithValue("@id", id)) == 3,
                    "Saldo fijo progresivo", "no se genera una cuota después de la última");
                Check(Texto("SELECT estado FROM Prestamo WHERE idPrestamo=@id",
                    x => x.AddWithValue("@id", id)) == "Saldado",
                    "Saldo fijo progresivo", "préstamo saldado al pagar la última");
            }
            catch (Exception ex) { Fallo("Saldo fijo progresivo: " + ex.ToString()); }
        }

        private static void Test22_GastoCierreFinanciadoCobrable()
        {
            Linea("");
            Linea("--- 22. Gasto de cierre financiado en saldo y cobro ---");
            try
            {
                int cli = CrearCliente("QA-GF-" + Guid.NewGuid().ToString("N").Substring(0, 10), "qa-gasto@example.com");
                var p = ParametrosPrueba(900m, 3, 5m, 30, TipoAmortizacion.SaldoAbsoluto);
                p.FechaApertura = DateTime.Today;
                p.FechaPrimerPago = DateTime.Today.AddMonths(1);
                p.GastoCierre = 90m;
                p.GastoCierreFinanciado = true;
                int id = CrearPrestamoAvanzado(cli, p, 6, 1);

                decimal pendiente;
                using (var cn = Abrir()) pendiente = FinanzasService.ObtenerPendienteTotal(cn, null, id);
                CheckIgual(1125m, pendiente, "Gasto financiado", "pendiente = capital + interés + gasto");
                CheckIgual(375m, Dec("SELECT valorCuota FROM PrestamosCuotas WHERE idPrestamo=@id AND numeroCuota=1",
                    x => x.AddWithValue("@id", id)), "Gasto financiado", "cuota incluye 30 de gasto");
                CheckIgual(375m, Dec("SELECT balance FROM PrestamosCuotas WHERE idPrestamo=@id AND numeroCuota=1",
                    x => x.AddWithValue("@id", id)), "Gasto financiado", "balance cobrable incluye 30 de gasto");

                decimal bp;
                int recibo = Pago(id, DateTime.Today, 375m, out bp);
                CheckIgual("Pagada" == LeerCuota(id, 1).Estado ? 1m : 0m, 1m,
                    "Gasto financiado", "pago del valor completo salda la cuota");
                CheckIgual(375m, Dec(@"SELECT ISNULL(SUM(moraAplicada+interesAplicado+seguroAplicado+capitalAplicado+gastoCierreAplicado),0)
FROM RecibosIngresoDetalle WHERE idRecibo=@r", x => x.AddWithValue("@r", recibo)),
                    "Gasto financiado", "detalle distribuye todo el monto recibido");
                CheckIgual(45m, Dec("SELECT totalInteres FROM RecibosIngreso WHERE idRecibo=@r",
                    x => x.AddWithValue("@r", recibo)), "Gasto financiado", "no aplica excedente a interés de otra cuota");
                CheckIgual(300m, Dec("SELECT totalCapital FROM RecibosIngreso WHERE idRecibo=@r",
                    x => x.AddWithValue("@r", recibo)), "Gasto financiado", "capital aplicado solamente a la cuota cobrada");
            }
            catch (Exception ex) { Fallo("Gasto financiado: " + ex.ToString()); }
        }

        private static void Test23_LimiteCreditoEnServidor()
        {
            Linea("");
            Linea("--- 23. Límite de crédito validado en persistencia ---");
            try
            {
                int cli = CrearCliente("QA-LIMITE-" + DateTime.Now.Ticks, "qa-limite@example.com");
                EnTx<int>((cn, tx) =>
                {
                    using (var cmd = new SqlCommand("UPDATE Clientes SET limiteCredito=500 WHERE idCliente=@id", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@id", cli);
                        return cmd.ExecuteNonQuery();
                    }
                });
                var p = ParametrosPrueba(600m, 1, 0m, 30, TipoAmortizacion.SaldoAbsoluto);
                p.FechaApertura = DateTime.Today;
                p.FechaPrimerPago = DateTime.Today.AddMonths(1);
                bool rechazado = false;
                try { CrearPrestamoAvanzado(cli, p, 6, 1); }
                catch (InvalidOperationException) { rechazado = true; }
                Check(rechazado, "Límite de crédito", "el servicio rechaza monto superior al disponible");
                Check(Entero("SELECT COUNT(*) FROM Prestamo WHERE idCliente=@id",
                    x => x.AddWithValue("@id", cli)) == 0,
                    "Límite de crédito", "no queda cabecera ni cronograma incompleto");
            }
            catch (Exception ex) { Fallo("Límite de crédito: " + ex.ToString()); }
        }

        private static void Test24_RenovacionDesembolsoYCondonacion()
        {
            Linea("");
            Linea("--- 24. Renovación: desembolso, base y condonación ---");
            try
            {
                int cli = CrearCliente("QA-REN-FIN-" + DateTime.Now.Ticks, "qa-renfin@example.com");
                var viejo = ParametrosPrueba(500m, 1, 0m, 30, TipoAmortizacion.SaldoAbsoluto);
                viejo.FechaApertura = DateTime.Today;
                viejo.FechaPrimerPago = DateTime.Today.AddMonths(1);
                viejo.GastoCierre = 100m;
                viejo.GastoCierreFinanciado = false;
                int idViejo = CrearPrestamoAvanzado(cli, viejo, 6, 1);
                var r = EnTx<RenovacionResultado>((cn, tx) => RenovacionService.Renovar(
                    cn, tx, cli, new[] { idViejo }, 600m, 0m, "Capital pendiente", DateTime.Today, _idUsuario));
                CheckIgual(0m, r.DesembolsoFinal, "Renovación con gasto", "(600 - 100 no financiado) - 500 = 0");
                CheckIgual(0m, Dec("SELECT desembolso FROM Prestamo WHERE idPrestamo=@id",
                    x => x.AddWithValue("@id", r.IdPrestamoNuevo)), "Renovación con gasto", "desembolso persistido");

                int cli2 = CrearCliente("QA-REN-COND-" + DateTime.Now.Ticks, "qa-cond@example.com");
                var viejo2 = ParametrosPrueba(500m, 2, 5m, 30, TipoAmortizacion.SaldoAbsoluto);
                viejo2.FechaApertura = DateTime.Today;
                viejo2.FechaPrimerPago = DateTime.Today.AddMonths(1);
                int idViejo2 = CrearPrestamoAvanzado(cli2, viejo2, 6, 1);
                var r2 = EnTx<RenovacionResultado>((cn, tx) => RenovacionService.Renovar(
                    cn, tx, cli2, new[] { idViejo2 }, 600m, 0m, "Capital pendiente", DateTime.Today, _idUsuario));
                CheckIgual(50m, Dec("SELECT ISNULL(descuento,0) FROM RenovacionesDetalle WHERE idRenovacion=@id AND idPrestamoAnterior=@p",
                    x => { x.AddWithValue("@id", r2.IdRenovacion); x.AddWithValue("@p", idViejo2); }),
                    "Condonación automática", "interés no incluido por base capital queda documentado");
                CheckIgual(500m, Dec("SELECT montoRecibido FROM RecibosIngreso WHERE idPrestamo=@p AND tipoPago='Renovación'",
                    x => x.AddWithValue("@p", idViejo2)), "Condonación automática", "recibo registra solo dinero/base cancelada");

                int cli3 = CrearCliente("QA-REN-MIN-" + DateTime.Now.Ticks, "qa-renmin@example.com");
                int idViejo3 = CrearPrestamoAvanzado(cli3, viejo2, 6, 1);
                bool rechazado = false;
                try
                {
                    EnTx<int>((cn, tx) =>
                    {
                        RenovacionService.Renovar(cn, tx, cli3, new[] { idViejo3 }, 475m, 25m,
                            "Capital pendiente", DateTime.Today, _idUsuario);
                        return 1;
                    });
                }
                catch (InvalidOperationException) { rechazado = true; }
                Check(rechazado, "Renovación monto mínimo", "el nuevo monto no puede ser menor que el saldo bruto seleccionado");
            }
            catch (Exception ex) { Fallo("Renovación financiera: " + ex.ToString()); }
        }
    }
}
