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

        /// <summary>
        /// Aplica mora automática (una sola vez por cuota vencida) según Prestamo.tipoMora/valorMora.
        /// No afecta cuotas Pagadas/Canceladas. No duplica si moraAcumulada > 0.
        /// </summary>
        public static void GenerarMoraPendiente(SqlConnection cn, SqlTransaction tx, int idPrestamo)
        {
            string tipoMora = null;
            decimal valorMora = 0m;
            using (var cmdP = new SqlCommand("SELECT tipoMora, ISNULL(valorMora,0) AS valorMora FROM Prestamo WHERE idPrestamo=@id", cn, tx))
            {
                cmdP.Parameters.AddWithValue("@id", idPrestamo);
                using (var rd = cmdP.ExecuteReader())
                {
                    if (!rd.Read()) return;
                    tipoMora = rd["tipoMora"] != DBNull.Value ? rd["tipoMora"].ToString().Trim().ToLowerInvariant() : null;
                    valorMora = Convert.ToDecimal(rd["valorMora"]);
                    rd.Close();
                }
            }
            if (string.IsNullOrEmpty(tipoMora) || valorMora <= 0) return;

            using (var cmdSel = new SqlCommand(@"
SELECT idCuota,
       (ISNULL(capital,0)-ISNULL(capitalPagado,0) + ISNULL(interes,0)-ISNULL(interesPagado,0) + ISNULL(seguro,0)-ISNULL(seguroPagado,0)) AS pendiente
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado <> 'Pagada' AND estado <> 'Cancelada' AND fechaPago < CAST(GETDATE() AS DATE) AND ISNULL(moraAcumulada,0) = 0", cn, tx))
            {
                cmdSel.Parameters.AddWithValue("@id", idPrestamo);
                using (var rd = cmdSel.ExecuteReader())
                {
                    var lista = new System.Collections.Generic.List<(int idCuota, decimal pendiente)>();
                    while (rd.Read())
                    {
                        decimal pendiente = rd["pendiente"] != DBNull.Value ? Convert.ToDecimal(rd["pendiente"]) : 0m;
                        if (pendiente < 0) pendiente = 0m;
                        lista.Add((Convert.ToInt32(rd["idCuota"]), pendiente));
                    }
                    rd.Close();
                    foreach (var it in lista)
                    {
                        decimal moraCalc = 0m;
                        if (tipoMora == "porcentaje" || tipoMora == "%")
                            moraCalc = Redondear(it.pendiente * (valorMora / 100m));
                        else
                            moraCalc = Redondear(valorMora);
                        if (moraCalc <= 0) continue;
                        using (var cmdUp = new SqlCommand("UPDATE PrestamosCuotas SET moraAcumulada = @mora, balance = balance + @mora WHERE idCuota=@idc", cn, tx))
                        {
                            cmdUp.Parameters.AddWithValue("@mora", moraCalc);
                            cmdUp.Parameters.AddWithValue("@idc", it.idCuota);
                            cmdUp.ExecuteNonQuery();
                        }
                    }
                }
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

            int n = p.Plazo;
            decimal monto = Redondear(p.Monto);

            // La tasa es mensual: se convierte al período según los días del plazo
            decimal r = (p.TasaMensual / 100m) * p.DiasPeriodo / 30m;

            List<DateTime> fechas = GenerarFechas(p.FechaPrimerPago, n, p.DiasPeriodo, p.IncluyeSabado, p.IncluyeDomingo);
            decimal[] seguros = p.SeguroRepartido ? Repartir(p.MontoSeguro, n) : Enumerable.Repeat(Redondear(p.MontoSeguro), n).ToArray();
            decimal[] gastos = p.GastoCierreFinanciado ? Repartir(p.GastoCierre, n) : new decimal[n];

            decimal cuotaFija = p.Tipo == TipoAmortizacion.SaldoInsoluto ? CuotaFija(monto, r, n) : 0m;

            // Saldo fijo: al abrir solo se genera la primera cuota
            int cantidad = p.Tipo == TipoAmortizacion.SaldoFijo ? 1 : n;

            var resultado = new ResultadoAmortizacion();
            decimal balance = monto;

            for (int i = 0; i < cantidad; i++)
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
                        capital = ultima ? balance : Math.Min(Math.Max(cuotaFija - interes, 0m), balance);
                        break;

                    default: // SaldoFijo
                        interes = Redondear(balance * r);
                        capital = Math.Min(Redondear(monto / n), balance);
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
                    Estado = "Pendiente"
                });
            }

            resultado.Desembolso = p.GastoCierreFinanciado ? monto : monto - Redondear(p.GastoCierre);
            resultado.TotalIntereses = resultado.Cuotas.Sum(c => c.Interes);
            resultado.TotalSeguro = resultado.Cuotas.Sum(c => c.Seguro);
            resultado.TotalGastoCierre = Redondear(p.GastoCierre);
            resultado.ValorCuota = resultado.Cuotas[0].ValorCuota;
            resultado.FechaPrimerPago = resultado.Cuotas[0].FechaPago;

            // Con saldo absoluto e insoluto el balance final debe ser exactamente cero
            if (p.Tipo != TipoAmortizacion.SaldoFijo && resultado.Cuotas[resultado.Cuotas.Count - 1].Balance != 0m)
                throw new InvalidOperationException("El balance final de la amortización no quedó en cero.");

            return resultado;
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
        private static decimal[] Repartir(decimal total, int n)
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

        private static DateTime SiguienteDiaHabil(DateTime fecha, bool sabado, bool domingo)
        {
            while ((fecha.DayOfWeek == DayOfWeek.Saturday && !sabado) ||
                   (fecha.DayOfWeek == DayOfWeek.Sunday && !domingo))
                fecha = fecha.AddDays(1);
            return fecha;
        }
    }
}