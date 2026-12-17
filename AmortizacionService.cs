using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    // ===================== MODELOS =====================
    public enum TipoAmortizacion
    {
        SaldoAbsoluto,
        SaldoInsoluto,
        SaldoFijo
    }

    public class PrestamoCuota
    {
        public int NumeroCuota { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal Capital { get; set; }
        public decimal Interes { get; set; }
        public decimal Seguro { get; set; }
        public decimal GastoCierre { get; set; }
        public decimal MoraAcumulada { get; set; }
        public decimal ValorCuota { get; set; }
        public decimal CapitalPagado { get; set; }
        public decimal Balance { get; set; }
        public int CuotasRestantes { get; set; }
        public string Estado { get; set; } = "Pendiente";
    }

    public class ParametrosAmortizacion
    {
        public decimal Monto { get; set; }
        public decimal TasaMensual { get; set; }        // en porcentaje: 5 = 5 % mensual
        public int Plazo { get; set; }                  // cantidad de cuotas
        public int DiasPeriodo { get; set; }            // días del tipo de plazo (1, 7, 15, 30...)
        public TipoAmortizacion Tipo { get; set; }
        public DateTime FechaApertura { get; set; }
        public DateTime FechaPrimerPago { get; set; }
        public bool IncluyeSabado { get; set; }
        public bool IncluyeDomingo { get; set; }
        public decimal MontoSeguro { get; set; }
        public bool SeguroRepartido { get; set; }       // false = el monto se cobra en cada cuota
        public decimal GastoCierre { get; set; }
        public bool GastoCierreFinanciado { get; set; } // true = se reparte en las cuotas; false = se descuenta del desembolso
    }

    public class ResultadoAmortizacion
    {
        public List<PrestamoCuota> Cuotas { get; set; } = new List<PrestamoCuota>();
        public decimal Desembolso { get; set; }
        public decimal TotalIntereses { get; set; }
        public decimal TotalSeguro { get; set; }
        public decimal TotalGastoCierre { get; set; }
        public decimal ValorCuota { get; set; }
        public DateTime FechaPrimerPago { get; set; }
    }

    // ===================== SERVICIO =====================
    public static class AmortizacionService
    {
        public static decimal Redondear(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }

        private sealed class MoraCuota
        {
            public int IdCuota;
            public DateTime FechaPago;
            public int MoraPeriodos;
            public decimal MoraAcumulada;
            public decimal CapitalPend;
            public decimal InteresPend;
            public decimal SeguroPend;
            public decimal GastoCierrePend;
        }

        /// <summary>
        /// Genera la mora que corresponda por los períodos de atraso.
        /// - Empieza desde el día siguiente al vencimiento (fechaPago &lt; hoy).
        /// - Tipo fijo o porcentual sobre el saldo pendiente de la cuota.
        /// - Usa DiasPeriodo del tipo de plazo para el período de acumulación.
        /// - No duplica: PrestamosCuotas.moraPeriodos guarda los períodos ya cobrados.
        /// - No toca cuotas Pagadas / Canceladas.
        /// - Debe invocarse dentro de una transacción de una operación financiera;
        ///   nunca al abrir o consultar una pantalla.
        /// </summary>
        public static void GenerarMoraPendiente(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            GenerarMoraPendiente(cn, tx, idPrestamo, DateTime.Today);
        }

        public static void GenerarMoraPendiente(SqlConnection cn, SqlTransaction tx, int idPrestamo,
            DateTime fechaCalculo)
        {
            if (tx == null) throw new InvalidOperationException("La generación de mora requiere una transacción activa.");
            string tipoMora = null;
            decimal valorMora = 0m;
            int diasPeriodo = 30;

            using (var cmdP = new SqlCommand(@"
SELECT p.tipoMora, ISNULL(p.valorMora,0) AS valorMora, ISNULL(t.dias,30) AS dias
FROM Prestamo p WITH (UPDLOCK, HOLDLOCK)
LEFT JOIN TiposPlazo t ON t.idTipoPLAZO = p.idTipoPlazo
WHERE p.idPrestamo=@id", cn, tx))
            {
                cmdP.Parameters.AddWithValue("@id", idPrestamo);
                using (var rd = cmdP.ExecuteReader())
                {
                    if (!rd.Read()) return;
                    tipoMora = rd["tipoMora"] != DBNull.Value ? rd["tipoMora"].ToString().Trim().ToLowerInvariant() : null;
                    valorMora = Convert.ToDecimal(rd["valorMora"]);
                    diasPeriodo = Convert.ToInt32(rd["dias"]);
                }
            }

            if (string.IsNullOrEmpty(tipoMora) || valorMora <= 0m) return;
            if (diasPeriodo <= 0) diasPeriodo = 30;

            DateTime hoy = fechaCalculo.Date;
            var lista = new List<MoraCuota>();

            using (var cmdSel = new SqlCommand(@"
SELECT idCuota, fechaPago, ISNULL(moraPeriodos,0) AS moraPeriodos,
       ISNULL(moraAcumulada,0) AS moraAcumulada,
       (ISNULL(capital,0) - ISNULL(capitalPagado,0)) AS capPend,
       (ISNULL(interes,0) - ISNULL(interesPagado,0)) AS intPend,
       (ISNULL(seguro,0)  - ISNULL(seguroPagado,0))  AS segPend,
       (ISNULL(gastoCierre,0) - ISNULL(gastoCierrePagado,0)) AS gastoPend
FROM PrestamosCuotas WITH (UPDLOCK, HOLDLOCK)
WHERE idPrestamo=@id
  AND estado NOT IN ('Pagada','Cancelada')
  AND fechaPago < @hoy", cn, tx))
            {
                cmdSel.Parameters.AddWithValue("@id", idPrestamo);
                cmdSel.Parameters.AddWithValue("@hoy", hoy);
                using (var rd = cmdSel.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new MoraCuota
                        {
                            IdCuota = Convert.ToInt32(rd["idCuota"]),
                            FechaPago = Convert.ToDateTime(rd["fechaPago"]),
                            MoraPeriodos = Convert.ToInt32(rd["moraPeriodos"]),
                            MoraAcumulada = Convert.ToDecimal(rd["moraAcumulada"]),
                            CapitalPend = Convert.ToDecimal(rd["capPend"]),
                            InteresPend = Convert.ToDecimal(rd["intPend"]),
                            SeguroPend = Convert.ToDecimal(rd["segPend"]),
                            GastoCierrePend = Convert.ToDecimal(rd["gastoPend"])
                        });
                    }
                }
            }

            foreach (var c in lista)
            {
                int diasAtraso = (hoy - c.FechaPago.Date).Days;
                if (diasAtraso <= 0) continue;

                int periodosDebidos = (int)Math.Ceiling((double)diasAtraso / diasPeriodo);
                if (periodosDebidos < 1) periodosDebidos = 1;

                // Compatibilidad con datos anteriores a la migración: si ya había
                // mora acumulada pero no períodos registrados, se asume 1 período.
                int periodosRegistrados = c.MoraPeriodos;
                if (periodosRegistrados == 0 && c.MoraAcumulada > 0m) periodosRegistrados = 1;

                if (periodosDebidos <= periodosRegistrados) continue;
                int delta = periodosDebidos - periodosRegistrados;

                decimal baseMora;
                if (tipoMora == "porcentaje" || tipoMora == "%")
                {
                    decimal pendiente = c.CapitalPend + c.InteresPend + c.SeguroPend + c.GastoCierrePend;
                    if (pendiente < 0m) pendiente = 0m;
                    baseMora = Redondear(pendiente * (valorMora / 100m));
                }
                else
                {
                    baseMora = Redondear(valorMora);
                }

                decimal moraNueva = Redondear(baseMora * delta);
                if (moraNueva <= 0m) continue;

                using (var cmdUp = new SqlCommand(@"
UPDATE PrestamosCuotas SET
    moraAcumulada = ISNULL(moraAcumulada,0) + @mora,
    moraPeriodos = @periodos
WHERE idCuota=@idc", cn, tx))
                {
                    cmdUp.Parameters.AddWithValue("@mora", moraNueva);
                    cmdUp.Parameters.AddWithValue("@periodos", periodosDebidos);
                    cmdUp.Parameters.AddWithValue("@idc", c.IdCuota);
                    cmdUp.ExecuteNonQuery();
                }

                FinanzasService.RecalcularCuota(cn, tx, c.IdCuota);
            }
        }

        // Interpreta el nombre del catálogo TiposAmortizacion
        public static TipoAmortizacion ObtenerTipo(string nombre)
        {
            string n = (nombre ?? string.Empty).ToLowerInvariant();
            if (n.Contains("insoluto")) return TipoAmortizacion.SaldoInsoluto;
            if (n.Contains("fijo")) return TipoAmortizacion.SaldoFijo;
            return TipoAmortizacion.SaldoAbsoluto;
        }

        // Fecha sugerida para el primer pago (el usuario puede cambiarla)
        public static DateTime CalcularFechaPrimerPago(DateTime apertura, int diasPeriodo, bool incluyeSabado, bool incluyeDomingo)
        {
            DateTime f = apertura.Date;
            if (diasPeriodo <= 1)
                return SiguienteDiaHabil(f.AddDays(1), incluyeSabado, incluyeDomingo);
            if (diasPeriodo == 30)
                return f.AddMonths(1);
            return f.AddDays(diasPeriodo);
        }

        public static ResultadoAmortizacion Calcular(ParametrosAmortizacion p)
        {
            if (p.Monto <= 0) throw new ArgumentException("El monto debe ser mayor que cero.");
            if (p.Plazo <= 0) throw new ArgumentException("El plazo debe ser mayor que cero.");
            if (p.DiasPeriodo <= 0) throw new ArgumentException("El tipo de plazo no tiene días definidos.");
            if (p.TasaMensual < 0) throw new ArgumentException("La tasa no puede ser negativa.");
            if (p.MontoSeguro < 0) throw new ArgumentException("El seguro no puede ser negativo.");
            if (p.GastoCierre < 0) throw new ArgumentException("El gasto de cierre no puede ser negativo.");
            if (!p.GastoCierreFinanciado && p.GastoCierre > p.Monto)
                throw new ArgumentException("El gasto de cierre no financiado no puede superar el monto del préstamo.");
            if (p.FechaPrimerPago.Date < p.FechaApertura.Date)
                throw new ArgumentException("La fecha del primer pago no puede ser anterior a la apertura.");

            int n = p.Plazo;
            decimal monto = Redondear(p.Monto);

            // La tasa es mensual: se convierte al período según los días del plazo
            decimal r = (p.TasaMensual / 100m) * p.DiasPeriodo / 30m;

            List<DateTime> fechas = GenerarFechas(p.FechaPrimerPago, n, p.DiasPeriodo, p.IncluyeSabado, p.IncluyeDomingo);
            decimal[] seguros = p.SeguroRepartido ? Repartir(p.MontoSeguro, n) : Enumerable.Repeat(Redondear(p.MontoSeguro), n).ToArray();
            decimal[] gastos = p.GastoCierreFinanciado ? Repartir(p.GastoCierre, n) : new decimal[n];

            decimal cuotaFija = p.Tipo == TipoAmortizacion.SaldoInsoluto ? CuotaFija(monto, r, n) : 0m;

            var resultado = new ResultadoAmortizacion();
            decimal balance = monto;

            for (int i = 0; i < n; i++)
            {
                bool ultima = i == n - 1;
                decimal interes;
                decimal capital;

                switch (p.Tipo)
                {
                    case TipoAmortizacion.SaldoAbsoluto:
                        // capital e interés iguales en todas las cuotas
                        interes = Redondear(monto * r);
                        capital = ultima ? balance : Math.Min(Redondear(monto / n), balance);
                        break;

                    case TipoAmortizacion.SaldoInsoluto:
                        // interés sobre el capital pendiente, cuota total constante
                        interes = Redondear(balance * r);
                        capital = ultima ? balance : Redondear(Math.Min(Math.Max(cuotaFija - interes, 0m), balance));
                        break;

                    default: // SaldoFijo: capital fijo, interés sobre saldo
                        interes = Redondear(balance * r);
                        capital = ultima ? balance : Math.Min(Redondear(monto / n), balance);
                        break;
                }

                balance -= capital;

                resultado.Cuotas.Add(new PrestamoCuota
                {
                    NumeroCuota = i + 1,
                    FechaPago = fechas[i],
                    Capital = capital,
                    Interes = interes,
                    Seguro = seguros[i],
                    GastoCierre = gastos[i],
                    MoraAcumulada = 0m,
                    ValorCuota = capital + interes + seguros[i] + gastos[i],
                    CapitalPagado = 0m,
                    Balance = balance,
                    CuotasRestantes = n - i - 1,
                    Estado = "Pendiente"
                });
            }

            resultado.Desembolso = p.GastoCierreFinanciado ? monto : monto - Redondear(p.GastoCierre);
            resultado.TotalIntereses = resultado.Cuotas.Sum(c => c.Interes);
            resultado.TotalSeguro = resultado.Cuotas.Sum(c => c.Seguro);
            resultado.TotalGastoCierre = Redondear(p.GastoCierre);
            resultado.ValorCuota = resultado.Cuotas[0].ValorCuota;
            resultado.FechaPrimerPago = resultado.Cuotas[0].FechaPago;

            // El balance final debe ser exactamente cero en todos los tipos
            if (resultado.Cuotas[resultado.Cuotas.Count - 1].Balance != 0m)
                throw new InvalidOperationException("El balance final de la amortización no quedó en cero.");

            return resultado;
        }

        /// <summary>
        /// Recalcula un bloque de cuotas futuras ya existentes (con sus fechas,
        /// seguros y gastos de cierre) para un capital pendiente. Se usa en el
        /// abono a capital, tanto para reducir cuota como para reducir plazo.
        /// No genera ni elimina filas: el llamador actualiza / cancela.
        /// </summary>
        public static List<PrestamoCuota> CalcularCuotasFuturas(decimal capital, decimal tasaMensual,
            int diasPeriodo, TipoAmortizacion tipo, IList<DateTime> fechas,
            IList<decimal> seguros, IList<decimal> gastos)
        {
            if (fechas == null || fechas.Count == 0) throw new ArgumentException("No hay cuotas futuras.");
            if (seguros == null || seguros.Count != fechas.Count) throw new ArgumentException("Seguros incompletos.");
            if (gastos == null || gastos.Count != fechas.Count) throw new ArgumentException("Gastos incompletos.");
            if (capital < 0m) throw new ArgumentException("El capital no puede ser negativo.");

            int n = fechas.Count;
            decimal r = (tasaMensual / 100m) * diasPeriodo / 30m;
            decimal saldo = Redondear(capital);
            decimal interesAbsoluto = Redondear(saldo * r);
            decimal cuotaFija = tipo == TipoAmortizacion.SaldoInsoluto ? CuotaFija(saldo, r, n) : 0m;
            decimal capitalFijo = Redondear(saldo / n);

            var lista = new List<PrestamoCuota>();
            for (int i = 0; i < n; i++)
            {
                bool ultima = i == n - 1;
                decimal interes;
                decimal cap;

                switch (tipo)
                {
                    case TipoAmortizacion.SaldoAbsoluto:
                        interes = interesAbsoluto;
                        cap = ultima ? saldo : Math.Min(capitalFijo, saldo);
                        break;

                    case TipoAmortizacion.SaldoInsoluto:
                        interes = Redondear(saldo * r);
                        cap = ultima ? saldo : Redondear(Math.Min(Math.Max(cuotaFija - interes, 0m), saldo));
                        break;

                    default: // SaldoFijo: capital fijo, interés sobre saldo
                        interes = Redondear(saldo * r);
                        cap = ultima ? saldo : Math.Min(capitalFijo, saldo);
                        break;
                }

                if (cap < 0m) cap = 0m;
                saldo -= cap;
                if (ultima) saldo = 0m;

                lista.Add(new PrestamoCuota
                {
                    NumeroCuota = i + 1,
                    FechaPago = fechas[i].Date,
                    Capital = cap,
                    Interes = interes,
                    Seguro = Redondear(seguros[i]),
                    GastoCierre = Redondear(gastos[i]),
                    MoraAcumulada = 0m,
                    ValorCuota = Redondear(cap + interes + seguros[i] + gastos[i]),
                    CapitalPagado = 0m,
                    Balance = Redondear(cap + interes + seguros[i] + gastos[i]),
                    CuotasRestantes = n - i - 1,
                    Estado = "Pendiente"
                });
            }

            return lista;
        }

        // ---------------- auxiliares ----------------
        private static decimal CuotaFija(decimal monto, decimal r, int n)
        {
            if (r == 0m) return Redondear(monto / n);
            double rd = (double)r;
            double cuota = (double)monto * rd / (1 - Math.Pow(1 + rd, -n));
            return Redondear((decimal)cuota);
        }

        // Reparte un total en n partes de 2 decimales; la última absorbe la diferencia
        public static decimal[] Repartir(decimal total, int n)
        {
            var partes = new decimal[n];
            decimal baseParte = Redondear(total / n);
            decimal acumulado = 0m;
            for (int i = 0; i < n - 1; i++)
            {
                partes[i] = baseParte;
                acumulado += baseParte;
            }
            partes[n - 1] = Redondear(total) - acumulado;
            return partes;
        }

        private static List<DateTime> GenerarFechas(DateTime primerPago, int n, int dias, bool sabado, bool domingo)
        {
            var fechas = new List<DateTime>();
            DateTime actual = primerPago.Date;

            for (int i = 0; i < n; i++)
            {
                if (dias == 1)
                {
                    actual = SiguienteDiaHabil(i == 0 ? actual : actual.AddDays(1), sabado, domingo);
                    fechas.Add(actual);
                }
                else if (dias == 30)
                {
                    fechas.Add(primerPago.Date.AddMonths(i));
                }
                else
                {
                    fechas.Add(primerPago.Date.AddDays(dias * i));
                }
            }
            return fechas;
        }

        public static DateTime CalcularFechaSiguientePago(DateTime fechaAnterior, int diasPeriodo,
            bool incluyeSabado, bool incluyeDomingo)
        {
            if (diasPeriodo <= 1)
                return SiguienteDiaHabil(fechaAnterior.Date.AddDays(1), incluyeSabado, incluyeDomingo);
            if (diasPeriodo == 30)
                return fechaAnterior.Date.AddMonths(1);
            return fechaAnterior.Date.AddDays(diasPeriodo);
        }

        private static DateTime SiguienteDiaHabil(DateTime fecha, bool sabado, bool domingo)
        {
            while ((fecha.DayOfWeek == DayOfWeek.Saturday && !sabado) ||
                   (fecha.DayOfWeek == DayOfWeek.Sunday && !domingo))
                fecha = fecha.AddDays(1);
            return fecha;
        }
    }
}