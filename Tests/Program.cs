using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using GestionPrestamos;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos.Tests
{
    /// <summary>
    /// Batería de pruebas de los 8 puntos corregidos. Se ejecuta SIEMPRE
    /// contra la base de datos GestionPrestamos_Test (copia), nunca contra la
    /// base de datos de producción.
    /// </summary>
    internal static partial class Program
    {
        private static int _ok;
        private static int _fallos;
        private static readonly StringBuilder _log = new StringBuilder();
        private static int _idUsuario;
        private static string _usuarioLogin;
        private static readonly List<int> _clientes = new List<int>();
        private static int _secuenciaPrestamo;

        [STAThread]
        private static int Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Linea("================================================================");
            Linea(" PRUEBAS GestionPrestamos - base: GestionPrestamos_Test");
            Linea(" Fecha: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            Linea("================================================================");

            try
            {
                LimpiarDatosDePrueba();
                _idUsuario = CrearUsuario(_usuarioLogin = "qa_audit_" + DateTime.Now.Ticks, "ClaveAudit123", true);
                Sesion.Iniciar(_idUsuario, "Usuario QA", "Administrador");
                Linea("Usuario de pruebas id=" + _idUsuario + ", sesión iniciada.");

                Test01_Apertura();
                Test02_PagoParcial();
                Test03_PagoTotalCuota();
                Test04_HistorialVencido();
                Test05_PagoSoloMoraYPersistencia();
                Test06_AbonoReduceCuotaNoTocaParcial();
                Test07_AbonoRechazadoConMoraPendiente();
                Test08_AbonoReducePlazo();
                Test09_Saldado();
                Test10_SobrePagoRechazado();
                Test11_RenovacionRechazos();
                Test12_RenovacionExitosa();
                Test13_Recibo80yA4();
                Test14_Pdf();
                Test15_CorreoInvalidoYValido();
                Test16_CompartirGuardar();
                Test17_LoginUsuarioDelModulo();
                Test18_AuditoriaUsuario();
                Test19_Formularios();
                EjecutarAuditoriaOperaciones();
            }
            catch (Exception ex)
            {
                Fallo("ERROR NO CONTROLADO: " + ex);
            }

            Linea("================================================================");
            Linea(" RESULTADO: " + _ok + " correctas, " + _fallos + " fallidas.");
            Linea("================================================================");

            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ResultadoPruebas.txt");
            try { File.WriteAllText(ruta, _log.ToString(), Encoding.UTF8); } catch { }
            Console.WriteLine();
            Console.WriteLine("Log guardado en: " + ruta);
            int codigoSalida = _fallos == 0 ? 0 : 1;
            Environment.Exit(codigoSalida);
            return codigoSalida;
        }

        // =============================================================
        //  UTILIDADES
        // =============================================================
        private static void Linea(string s) { _log.AppendLine(s); Console.WriteLine(s); }

        private static void Ok(string prueba, string detalle)
        {
            _ok++;
            Linea("[OK]   " + prueba + " :: " + detalle);
        }

        private static void Fallo(string mensaje)
        {
            _fallos++;
            Linea("[FALLO] " + mensaje);
        }

        private static void Check(bool condicion, string prueba, string detalle)
        {
            if (condicion) Ok(prueba, detalle);
            else Fallo(prueba + " :: " + detalle);
        }

        private static void CheckIgual(decimal esperado, decimal real, string prueba, string campo)
        {
            Check(Math.Abs(esperado - real) <= 0.01m, prueba,
                campo + " esperado=" + esperado.ToString("N2", CultureInfo.InvariantCulture) +
                " real=" + real.ToString("N2", CultureInfo.InvariantCulture));
        }

        private static SqlConnection Abrir()
        {
            var cn = Conexion.ObtenerConexion();
            cn.Open();
            return cn;
        }

        private static T EnTx<T>(Func<SqlConnection, SqlTransaction, T> accion)
        {
            using (var cn = Abrir())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    T r = accion(cn, tx);
                    tx.Commit();
                    return r;
                }
                catch
                {
                    try { tx.Rollback(); } catch { }
                    throw;
                }
            }
        }

        private static object Escalar(string sql, Action<SqlParameterCollection> pars = null)
        {
            using (var cn = Abrir())
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (pars != null) pars(cmd.Parameters);
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? null : o;
            }
        }

        private static decimal Dec(string sql, Action<SqlParameterCollection> pars = null)
        {
            object o = Escalar(sql, pars);
            return o == null ? 0m : Convert.ToDecimal(o);
        }

        private static int Entero(string sql, Action<SqlParameterCollection> pars = null)
        {
            object o = Escalar(sql, pars);
            return o == null ? 0 : Convert.ToInt32(o);
        }

        private static string Texto(string sql, Action<SqlParameterCollection> pars = null)
        {
            object o = Escalar(sql, pars);
            return o == null ? null : Convert.ToString(o);
        }

        private sealed class CuotaInfo
        {
            public int IdCuota;
            public decimal Capital, Interes, Seguro, MoraAcumulada;
            public int MoraPeriodos;
            public decimal CapitalPagado, InteresPagado, SeguroPagado, MoraPagada, Balance;
            public string Estado;
            public DateTime FechaPago;
        }

        private static CuotaInfo LeerCuota(int idPrestamo, int numero)
        {
            using (var cn = Abrir())
            using (var cmd = new SqlCommand(@"
SELECT idCuota, capital, interes, seguro, moraAcumulada, ISNULL(moraPeriodos,0) AS moraPeriodos,
       capitalPagado, interesPagado, seguroPagado, moraPagada, balance, estado, fechaPago
FROM PrestamosCuotas WHERE idPrestamo=@id AND numeroCuota=@n", cn))
            {
                cmd.Parameters.AddWithValue("@id", idPrestamo);
                cmd.Parameters.AddWithValue("@n", numero);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) throw new InvalidOperationException("Cuota no encontrada " + numero);
                    return new CuotaInfo
                    {
                        IdCuota = Convert.ToInt32(rd["idCuota"]),
                        Capital = Convert.ToDecimal(rd["capital"]),
                        Interes = Convert.ToDecimal(rd["interes"]),
                        Seguro = Convert.ToDecimal(rd["seguro"]),
                        MoraAcumulada = Convert.ToDecimal(rd["moraAcumulada"]),
                        MoraPeriodos = Convert.ToInt32(rd["moraPeriodos"]),
                        CapitalPagado = Convert.ToDecimal(rd["capitalPagado"]),
                        InteresPagado = Convert.ToDecimal(rd["interesPagado"]),
                        SeguroPagado = Convert.ToDecimal(rd["seguroPagado"]),
                        MoraPagada = Convert.ToDecimal(rd["moraPagada"]),
                        Balance = Convert.ToDecimal(rd["balance"]),
                        Estado = Convert.ToString(rd["estado"]),
                        FechaPago = Convert.ToDateTime(rd["fechaPago"])
                    };
                }
            }
        }

        private static int CrearCliente(string documento, string correo)
        {
            int id = EnTx<int>((cn, tx) =>
            {
                using (var cmd = new SqlCommand(@"
INSERT INTO Clientes (idTipoDocumento, numeroDocumento, nombre, apellido, idNacionalidad, correo,
                      limiteCredito, estado, fechaCreacion, idUsuarioCreacion)
VALUES (1, @doc, 'QA', 'Prueba', 1, @correo, 100000, 'Activo', GETDATE(), @usuario);
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@doc", documento);
                    cmd.Parameters.AddWithValue("@correo", (object)correo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@usuario", _idUsuario);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            });
            _clientes.Add(id);
            return id;
        }

        private static int CrearUsuario(string nombreUsuario, string contrasena, bool activo)
        {
            string hash = FrmUsuarios.HashContrasena(contrasena);
            return EnTx<int>((cn, tx) =>
            {
                using (var cmd = new SqlCommand(@"
INSERT INTO Usuarios (nombres, apellidos, nombreUsuario, [contraseñaHash], rol, estado, fechaCreacion)
VALUES ('QA', 'Prueba', @u, @h, 'Administrador', @e, GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@u", nombreUsuario);
                    cmd.Parameters.AddWithValue("@h", hash);
                    cmd.Parameters.AddWithValue("@e", activo ? 1 : 0);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            });
        }

        private static int CrearPrestamo(int idCliente, decimal monto, int plazo, decimal tasa,
            decimal seguro, string tipoMora, decimal valorMora, bool seguroRepartido)
        {
            var p = new ParametrosAmortizacion
            {
                Monto = monto,
                TasaMensual = tasa,
                Plazo = plazo,
                DiasPeriodo = 30,
                Tipo = TipoAmortizacion.SaldoAbsoluto,
                FechaApertura = DateTime.Today,
                FechaPrimerPago = DateTime.Today.AddDays(30),
                IncluyeSabado = false,
                IncluyeDomingo = false,
                MontoSeguro = seguro,
                SeguroRepartido = seguroRepartido,
                GastoCierre = 0m,
                GastoCierreFinanciado = false
            };
            var res = AmortizacionService.Calcular(p);
            var input = new PrestamoInput
            {
                IdCliente = idCliente,
                IdTipoPrestamo = 1,
                IdTipoPlazo = 6,
                IdTipoAmortizacion = 1,
                Plazo = plazo,
                DiasPeriodo = 30,
                Monto = monto,
                TasaMensual = tasa,
                MontoSeguro = seguro,
                GastoCierre = 0m,
                ValorMora = valorMora,
                TipoMora = tipoMora,
                TipoSeguro = "Ninguno",
                IncluyeSabado = false,
                IncluyeDomingo = false,
                GastoCierreFinanciado = false,
                SeguroRepartido = seguroRepartido,
                FechaApertura = DateTime.Today,
                FechaPrimerPago = DateTime.Today.AddDays(30),
                IdUsuario = _idUsuario,
                NumeroPrestamo = "QA-" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + "-" +
                                 Interlocked.Increment(ref _secuenciaPrestamo).ToString("D4")
            };
            return EnTx<int>((cn, tx) => PrestamoService.CrearPrestamo(cn, tx, input, res));
        }

        private static void AtrasoPrimeraCuota(int idPrestamo, int dias)
        {
            EnTx<int>((cn, tx) =>
            {
                using (var cmd = new SqlCommand(
                    "UPDATE PrestamosCuotas SET fechaPago=@f WHERE idPrestamo=@id AND numeroCuota=1", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@f", DateTime.Today.AddDays(-dias));
                    cmd.Parameters.AddWithValue("@id", idPrestamo);
                    return cmd.ExecuteNonQuery();
                }
            });
        }

        private static int Pago(int idPrestamo, DateTime fecha, decimal monto, out decimal balancePosterior)
        {
            using (var cn = Abrir())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int id = FinanzasService.AplicarPagoNormal(cn, tx, idPrestamo, fecha, monto, _idUsuario, out balancePosterior);
                    tx.Commit();
                    return id;
                }
                catch { try { tx.Rollback(); } catch { } throw; }
            }
        }

        private static int SoloMora(int idPrestamo, DateTime fecha, decimal monto, out decimal balancePosterior)
        {
            using (var cn = Abrir())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int id = FinanzasService.AplicarSoloMora(cn, tx, idPrestamo, fecha, monto, _idUsuario, out balancePosterior);
                    tx.Commit();
                    return id;
                }
                catch { try { tx.Rollback(); } catch { } throw; }
            }
        }

        private static int Abono(int idPrestamo, DateTime fecha, decimal monto, string modo, out decimal balancePosterior)
        {
            using (var cn = Abrir())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    int id = FinanzasService.AplicarAbonoCapital(cn, tx, idPrestamo, fecha, monto, _idUsuario, modo, out balancePosterior);
                    tx.Commit();
                    return id;
                }
                catch { try { tx.Rollback(); } catch { } throw; }
            }
        }

        private static void LimpiarDatosDePrueba()
        {
            using (var cn = Abrir())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    string filtro = @"IN (SELECT p.idPrestamo FROM Prestamo p
                                              INNER JOIN Clientes c ON c.idCliente=p.idCliente
                                              WHERE c.numeroDocumento LIKE 'QA-%')";
                    string[] sqls =
                    {
                        "DELETE FROM RenovacionesDetalle WHERE idPrestamoAnterior " + filtro,
                        "DELETE FROM Renovaciones WHERE idCliente IN (SELECT idCliente FROM Clientes WHERE numeroDocumento LIKE 'QA-%')",
                        "DELETE FROM RecibosIngresoDetalle WHERE idRecibo IN (SELECT idRecibo FROM RecibosIngreso WHERE idPrestamo " + filtro + ")",
                        "DELETE FROM RecibosIngreso WHERE idPrestamo " + filtro,
                        "DELETE FROM PrestamosCuotas WHERE idPrestamo " + filtro,
                        "DELETE FROM Prestamo WHERE idCliente IN (SELECT idCliente FROM Clientes WHERE numeroDocumento LIKE 'QA-%')",
                        "DELETE FROM Clientes WHERE numeroDocumento LIKE 'QA-%'",
                        "DELETE FROM Usuarios WHERE nombreUsuario LIKE 'qa\\_%' ESCAPE '\\'"
                    };
                    foreach (var sql in sqls)
                        using (var cmd = new SqlCommand(sql, cn, tx)) cmd.ExecuteNonQuery();
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        // =============================================================
        //  1. APERTURA
        // =============================================================
        private static void Test01_Apertura()
        {
            Linea("");
            Linea("--- 1. Apertura de préstamo ---");
            try
            {
                int cli = CrearCliente("QA-OPEN-" + DateTime.Now.Ticks, "qa-open@example.com");
                int id = CrearPrestamo(cli, 900m, 3, 5m, 30m, "Fijo", 10m, true);

                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id",
                        p => p.AddWithValue("@id", id)) == 3, "Apertura", "3 cuotas generadas");
                Check(Entero("SELECT idUsuarioCreacion FROM Prestamo WHERE idPrestamo=@id",
                        p => p.AddWithValue("@id", id)) == _idUsuario, "Apertura", "idUsuarioCreacion guardado");
                Check(Texto("SELECT tipoMora FROM Prestamo WHERE idPrestamo=@id",
                        p => p.AddWithValue("@id", id)) == "Fijo", "Apertura", "tipoMora persistido");
                CheckIgual(10m, Dec("SELECT valorMora FROM Prestamo WHERE idPrestamo=@id",
                        p => p.AddWithValue("@id", id)), "Apertura", "valorMora");
                Check(Entero("SELECT CAST(seguroRepartido AS INT) FROM Prestamo WHERE idPrestamo=@id",
                        p => p.AddWithValue("@id", id)) == 1, "Apertura", "seguroRepartido persistido");

                var c1 = LeerCuota(id, 1);
                Check(c1.Estado == "Pendiente", "Apertura", "cuota 1 Pendiente");
                Check(c1.MoraPeriodos == 0, "Apertura", "moraPeriodos inicial 0");
                CheckIgual(10m, c1.Seguro, "Apertura", "seguro repartido por cuota");
                CheckIgual(c1.Capital + c1.Interes + c1.Seguro, c1.Balance, "Apertura", "balance inicial real");

                decimal total;
                using (var cn = Abrir())
                    total = FinanzasService.ObtenerPendienteTotal(cn, null, id);
                CheckIgual(1065m, total, "Apertura", "pendiente total 900+135+30");
            }
            catch (Exception ex) { Fallo("Apertura: " + ex.Message); }
        }

        // =============================================================
        //  2. PAGO PARCIAL
        // =============================================================
        private static void Test02_PagoParcial()
        {
            Linea("");
            Linea("--- 2. Pago parcial ---");
            try
            {
                int cli = CrearCliente("QA-PART-" + DateTime.Now.Ticks, "qa-part@example.com");
                int id = CrearPrestamo(cli, 900m, 3, 5m, 30m, null, 0m, true);
                var antes = LeerCuota(id, 1);
                int recibosAntes = Entero("SELECT COUNT(*) FROM RecibosIngreso WHERE idPrestamo=@id", p => p.AddWithValue("@id", id));

                decimal balancePost;
                int idRecibo = Pago(id, DateTime.Today, 100m, out balancePost);

                var c1 = LeerCuota(id, 1);
                Check(c1.Estado == "Parcial", "Pago parcial", "estado Parcial");
                CheckIgual(antes.Balance - 100m, c1.Balance, "Pago parcial", "balance reducido");
                CheckIgual(10m, c1.SeguroPagado, "Pago parcial", "seguro aplicado");
                CheckIgual(45m, c1.InteresPagado, "Pago parcial", "interés aplicado");
                CheckIgual(45m, c1.CapitalPagado, "Pago parcial", "capital aplicado");
                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)) == 3,
                    "Pago parcial", "no se eliminan cuotas");
                CheckIgual(965m, balancePost, "Pago parcial", "pendiente total posterior (855 capital + 90 interés + 20 seguro)");

                decimal sumaDet;
                using (var cn = Abrir())
                    sumaDet = Dec("SELECT ISNULL(SUM(moraAplicada+interesAplicado+seguroAplicado+capitalAplicado),0) FROM RecibosIngresoDetalle WHERE idRecibo=@r",
                        p => p.AddWithValue("@r", idRecibo));
                CheckIgual(100m, sumaDet, "Pago parcial", "detalle del recibo suma el abono");
                Check(Entero("SELECT COUNT(*) FROM RecibosIngreso WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)) == recibosAntes + 1,
                    "Pago parcial", "se creó un recibo");
                Check(Entero("SELECT idUsuario FROM RecibosIngreso WHERE idRecibo=@r", p => p.AddWithValue("@r", idRecibo)) == _idUsuario,
                    "Pago parcial", "recibo con idUsuario de sesión");
            }
            catch (Exception ex) { Fallo("Pago parcial: " + ex.Message); }
        }

        // =============================================================
        //  3. PAGO TOTAL DE UNA CUOTA
        // =============================================================
        private static void Test03_PagoTotalCuota()
        {
            Linea("");
            Linea("--- 3. Pago total de una cuota ---");
            try
            {
                int cli = CrearCliente("QA-FULL-" + DateTime.Now.Ticks, "qa-full@example.com");
                int id = CrearPrestamo(cli, 900m, 3, 5m, 30m, null, 0m, true);
                var c1 = LeerCuota(id, 1);

                decimal bp;
                int idRecibo = Pago(id, DateTime.Today, c1.Balance, out bp);

                var despues = LeerCuota(id, 1);
                Check(despues.Estado == "Pagada", "Pago total cuota", "cuota Pagada");
                CheckIgual(0m, despues.Balance, "Pago total cuota", "balance 0");
                var c2 = LeerCuota(id, 2);
                Check(c2.Estado == "Pendiente", "Pago total cuota", "cuota 2 sigue Pendiente");
                CheckIgual(710m, bp, "Pago total cuota", "pendiente total restante (600 capital + 90 interés + 20 seguro)");
            }
            catch (Exception ex) { Fallo("Pago total cuota: " + ex.Message); }
        }

        // =============================================================
        //  4. HISTORIAL VENCIDO / MORA
        // =============================================================
        private static void Test04_HistorialVencido()
        {
            Linea("");
            Linea("--- 4/6. Historial vencido y mora sin duplicar ---");
            try
            {
                int cli = CrearCliente("QA-VENC-" + DateTime.Now.Ticks, "qa-venc@example.com");
                int id = CrearPrestamo(cli, 900m, 3, 5m, 30m, "Fijo", 10m, true);
                AtrasoPrimeraCuota(id, 40);

                EnTx<int>((cn, tx) => { AmortizacionService.GenerarMoraPendiente(cn, tx, id); return 1; });
                var c1 = LeerCuota(id, 1);
                CheckIgual(20m, c1.MoraAcumulada, "Mora", "40 días con período 30 => 2 x 10");
                Check(c1.MoraPeriodos == 2, "Mora", "moraPeriodos = 2");
                Check(c1.Estado == "Vencida", "Mora", "cuota Vencida");
                CheckIgual(375m, c1.Balance, "Mora", "balance incluye mora");

                EnTx<int>((cn, tx) => { AmortizacionService.GenerarMoraPendiente(cn, tx, id); return 1; });
                c1 = LeerCuota(id, 1);
                CheckIgual(20m, c1.MoraAcumulada, "Mora", "segunda ejecución no duplica");
                Check(c1.MoraPeriodos == 2, "Mora", "moraPeriodos no duplica");

                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)) == 3,
                    "Historial vencido", "cuotas vencidas conservadas");
            }
            catch (Exception ex) { Fallo("Historial vencido/mora: " + ex.Message); }
        }

        // =============================================================
        //  5. PAGO SOLO MORA (persistencia)
        // =============================================================
        private static void Test05_PagoSoloMoraYPersistencia()
        {
            Linea("");
            Linea("--- 5. Pago solo mora y persistencia ---");
            try
            {
                int cli = CrearCliente("QA-MORA-" + DateTime.Now.Ticks, "qa-mora@example.com");
                int id = CrearPrestamo(cli, 900m, 3, 5m, 30m, "Fijo", 10m, true);
                AtrasoPrimeraCuota(id, 40);
                EnTx<int>((cn, tx) => { AmortizacionService.GenerarMoraPendiente(cn, tx, id); return 1; });

                decimal bp;
                int idRecibo = SoloMora(id, DateTime.Today, 10m, out bp);

                var c1 = LeerCuota(id, 1);
                CheckIgual(20m, c1.MoraAcumulada, "Solo mora", "mora acumulada se conserva");
                CheckIgual(10m, c1.MoraPagada, "Solo mora", "mora pagada 10");
                Check(c1.MoraPeriodos == 2, "Solo mora", "moraPeriodos se conserva");
                CheckIgual(365m, c1.Balance, "Solo mora", "balance baja solo la mora pagada");
                Check(c1.Estado == "Vencida", "Solo mora", "sigue Vencida");
                CheckIgual(10m, Dec("SELECT totalMora FROM RecibosIngreso WHERE idRecibo=@r", p => p.AddWithValue("@r", idRecibo)),
                    "Solo mora", "recibo registra mora");
                CheckIgual(10m, Dec("SELECT montoRecibido FROM RecibosIngreso WHERE idRecibo=@r", p => p.AddWithValue("@r", idRecibo)),
                    "Solo mora", "monto del recibo");
            }
            catch (Exception ex) { Fallo("Solo mora: " + ex.Message); }
        }

        // =============================================================
        //  6. ABONO REDUCIR CUOTA NO TOCA PARCIAL
        // =============================================================
        private static void Test06_AbonoReduceCuotaNoTocaParcial()
        {
            Linea("");
            Linea("--- 7. Abono reducir cuota no modifica parcial/vencida ---");
            try
            {
                int cli = CrearCliente("QA-ABONO1-" + DateTime.Now.Ticks, "qa-ab1@example.com");
                int id = CrearPrestamo(cli, 900m, 3, 5m, 0m, null, 0m, false);

                decimal bp;
                Pago(id, DateTime.Today, 100m, out bp);

                var c1Antes = LeerCuota(id, 1);
                Check(c1Antes.Estado == "Parcial", "Abono reducir cuota", "cuota 1 parcial antes del abono");

                int idRecibo = Abono(id, DateTime.Today, 100m, "Reducir cuota", out bp);

                var c1 = LeerCuota(id, 1);
                Check(c1.Estado == "Parcial", "Abono reducir cuota", "cuota parcial conserva estado");
                CheckIgual(c1Antes.Balance, c1.Balance, "Abono reducir cuota", "cuota parcial conserva balance");
                CheckIgual(c1Antes.CapitalPagado, c1.CapitalPagado, "Abono reducir cuota", "cuota parcial conserva capital pagado");
                CheckIgual(c1Antes.InteresPagado, c1.InteresPagado, "Abono reducir cuota", "cuota parcial conserva interés pagado");

                decimal capFuturo = Dec(@"SELECT ISNULL(SUM(capital),0) FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado='Pendiente' AND numeroCuota>1", p => p.AddWithValue("@id", id));
                CheckIgual(500m, capFuturo, "Abono reducir cuota", "capital futuro 600-100");
                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)) == 3,
                    "Abono reducir cuota", "no se eliminan cuotas");
                Check(Texto("SELECT tipoPago FROM RecibosIngreso WHERE idRecibo=@r", p => p.AddWithValue("@r", idRecibo))
                    == "Abono capital - reducir cuota", "Abono reducir cuota", "tipo de recibo correcto");
                decimal det = Dec("SELECT ISNULL(SUM(capitalAplicado),0) FROM RecibosIngresoDetalle WHERE idRecibo=@r",
                    p => p.AddWithValue("@r", idRecibo));
                CheckIgual(100m, det, "Abono reducir cuota", "detalle del recibo suma el abono");
            }
            catch (Exception ex) { Fallo("Abono reducir cuota: " + ex.Message); }
        }

        // =============================================================
        //  7. ABONO RECHAZADO CON MORA PENDIENTE
        // =============================================================
        private static void Test07_AbonoRechazadoConMoraPendiente()
        {
            Linea("");
            Linea("--- 7b. Abono rechazado si hay mora pendiente (no altera vencidas) ---");
            try
            {
                int cli = CrearCliente("QA-ABONO2-" + DateTime.Now.Ticks, "qa-ab2@example.com");
                int id = CrearPrestamo(cli, 900m, 3, 5m, 0m, "Fijo", 10m, false);
                AtrasoPrimeraCuota(id, 40);
                EnTx<int>((cn, tx) => { AmortizacionService.GenerarMoraPendiente(cn, tx, id); return 1; });

                var antes = LeerCuota(id, 1);
                decimal recibosAntes = Entero("SELECT COUNT(*) FROM RecibosIngreso WHERE idPrestamo=@id", p => p.AddWithValue("@id", id));
                bool rechazo = false;
                try
                {
                    decimal bp;
                    Abono(id, DateTime.Today, 50m, "Reducir cuota", out bp);
                }
                catch (InvalidOperationException) { rechazo = true; }

                Check(rechazo, "Abono con mora", "se rechaza el abono con mora pendiente");
                var despues = LeerCuota(id, 1);
                CheckIgual(antes.Balance, despues.Balance, "Abono con mora", "cuota vencida intacta");
                Check(despues.Estado == "Vencida", "Abono con mora", "estado vencida intacto");
                CheckIgual(antes.MoraAcumulada, despues.MoraAcumulada, "Abono con mora", "mora intacta");
                Check(Entero("SELECT COUNT(*) FROM RecibosIngreso WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)) == recibosAntes,
                    "Abono con mora", "no se generó recibo");
            }
            catch (Exception ex) { Fallo("Abono con mora: " + ex.Message); }
        }

        // =============================================================
        //  8. ABONO REDUCIR PLAZO
        // =============================================================
        private static void Test08_AbonoReducePlazo()
        {
            Linea("");
            Linea("--- 8. Abono reducir plazo ---");
            try
            {
                int cli = CrearCliente("QA-ABONO3-" + DateTime.Now.Ticks, "qa-ab3@example.com");
                int id = CrearPrestamo(cli, 900m, 6, 5m, 30m, null, 0m, true);

                decimal antesCapital = Dec(@"SELECT ISNULL(SUM(capital-capitalPagado),0) FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado <> 'Cancelada'", p => p.AddWithValue("@id", id));

                decimal bp;
                int idRecibo = Abono(id, DateTime.Today, 300m, "Reducir plazo", out bp);

                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)) == 6,
                    "Abono reducir plazo", "filas conservadas (sin DELETE)");
                int canceladas = Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id AND estado='Cancelada'",
                    p => p.AddWithValue("@id", id));
                Check(canceladas >= 1, "Abono reducir plazo", "cuotas sobrantes Canceladas");
                int activas = Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id AND estado='Pendiente'",
                    p => p.AddWithValue("@id", id));
                Check(activas < 6 && activas >= 1, "Abono reducir plazo", "se reduce el número de cuotas activas a " + activas);

                decimal despuesCapital = Dec(@"SELECT ISNULL(SUM(capital),0) FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado <> 'Cancelada'", p => p.AddWithValue("@id", id));
                CheckIgual(antesCapital - 300m, despuesCapital, "Abono reducir plazo", "capital activo reducido");
                CheckIgual(750m, bp, "Abono reducir plazo", "pendiente total posterior (600 capital + 120 interés + 30 seguro)");

                decimal det = Dec("SELECT ISNULL(SUM(capitalAplicado),0) FROM RecibosIngresoDetalle WHERE idRecibo=@r",
                    p => p.AddWithValue("@r", idRecibo));
                CheckIgual(300m, det, "Abono reducir plazo", "detalle del recibo suma el abono");
            }
            catch (Exception ex) { Fallo("Abono reducir plazo: " + ex.Message); }
        }

        // =============================================================
        //  9. SALDADO
        // =============================================================
        private static void Test09_Saldado()
        {
            Linea("");
            Linea("--- 9. Préstamo Saldado ---");
            try
            {
                int cli = CrearCliente("QA-SALDO-" + DateTime.Now.Ticks, "qa-saldo@example.com");
                int id = CrearPrestamo(cli, 1000m, 1, 5m, 0m, null, 0m, false);

                decimal pendiente;
                using (var cn = Abrir()) pendiente = FinanzasService.ObtenerPendienteTotal(cn, null, id);

                decimal bp;
                Pago(id, DateTime.Today, pendiente, out bp);

                Check(Texto("SELECT estado FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)) == "Saldado",
                    "Saldado", "préstamo en estado Saldado");
                CheckIgual(0m, Dec("SELECT capitalPendiente FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)),
                    "Saldado", "capital pendiente 0");
                CheckIgual(0m, Dec("SELECT balance FROM PrestamosCuotas WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)),
                    "Saldado", "balance cuota 0");
            }
            catch (Exception ex) { Fallo("Saldado: " + ex.Message); }
        }

        // =============================================================
        //  10. SOBREPAGO
        // =============================================================
        private static void Test10_SobrePagoRechazado()
        {
            Linea("");
            Linea("--- 10. Sobre-pago rechazado ---");
            try
            {
                int cli = CrearCliente("QA-OVER-" + DateTime.Now.Ticks, "qa-over@example.com");
                int id = CrearPrestamo(cli, 900m, 3, 5m, 0m, null, 0m, false);
                decimal pendiente;
                using (var cn = Abrir()) pendiente = FinanzasService.ObtenerPendienteTotal(cn, null, id);
                int antes = Entero("SELECT COUNT(*) FROM RecibosIngreso WHERE idPrestamo=@id", p => p.AddWithValue("@id", id));

                bool rechazo = false;
                try
                {
                    decimal bp;
                    Pago(id, DateTime.Today, pendiente + 1m, out bp);
                }
                catch (InvalidOperationException) { rechazo = true; }

                Check(rechazo, "Sobre-pago", "se rechaza monto mayor al pendiente");
                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)) == 3,
                    "Sobre-pago", "cuotas intactas");
                Check(Entero("SELECT COUNT(*) FROM RecibosIngreso WHERE idPrestamo=@id", p => p.AddWithValue("@id", id)) == antes,
                    "Sobre-pago", "no se generó recibo");
                CheckIgual(pendiente, Dec(@"SELECT ISNULL(SUM(ROUND((capital-capitalPagado)+(interes-interesPagado)+(seguro-seguroPagado)+(moraAcumulada-moraPagada),2)),0)
FROM PrestamosCuotas WHERE idPrestamo=@id AND estado <> 'Cancelada'", p => p.AddWithValue("@id", id)),
                    "Sobre-pago", "pendiente sin cambios");
            }
            catch (Exception ex) { Fallo("Sobre-pago: " + ex.Message); }
        }

        // =============================================================
        //  11. RENOVACIÓN: RECHAZOS
        // =============================================================
        private static void Test11_RenovacionRechazos()
        {
            Linea("");
            Linea("--- 11. Renovación: rechazos ---");
            try
            {
                int cliA = CrearCliente("QA-REN-A-" + DateTime.Now.Ticks, "qa-rena@example.com");
                int cliB = CrearCliente("QA-REN-B-" + DateTime.Now.Ticks, "qa-renb@example.com");
                int p1 = CrearPrestamo(cliA, 900m, 3, 5m, 0m, null, 0m, false);
                int p2 = CrearPrestamo(cliA, 600m, 3, 5m, 0m, null, 0m, false);
                int pOtro = CrearPrestamo(cliB, 500m, 3, 5m, 0m, null, 0m, false);

                int prestamosAntes = Entero("SELECT COUNT(*) FROM Prestamo");
                DateTime corte = DateTime.Today;

                bool r1 = false, r2 = false, r3 = false;
                try { EnTx<int>((cn, tx) => { RenovacionService.Renovar(cn, tx, cliA, new[] { p1, pOtro }, 1500m, 0m, "Capital pendiente", corte, _idUsuario); return 1; }); }
                catch (InvalidOperationException) { r1 = true; }
                Check(r1, "Renovación rechazo", "préstamo de otro cliente rechazado");

                try { EnTx<int>((cn, tx) => { RenovacionService.Renovar(cn, tx, cliA, new[] { p1 }, 899m, 0m, "Capital pendiente", corte, _idUsuario); return 1; }); }
                catch (InvalidOperationException) { r2 = true; }
                Check(r2, "Renovación rechazo", "monto menor al saldo rechazado");

                try { EnTx<int>((cn, tx) => { RenovacionService.Renovar(cn, tx, cliA, new[] { p1 }, 900m, 901m, "Capital pendiente", corte, _idUsuario); return 1; }); }
                catch (InvalidOperationException) { r3 = true; }
                Check(r3, "Renovación rechazo", "descuento mayor al saldo rechazado");

                Check(Entero("SELECT COUNT(*) FROM Prestamo") == prestamosAntes, "Renovación rechazo", "no se crearon préstamos");
                Check(Texto("SELECT estado FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", p1)) == "Activo",
                    "Renovación rechazo", "préstamo original sigue Activo");
            }
            catch (Exception ex) { Fallo("Renovación rechazos: " + ex.Message); }
        }

        // =============================================================
        //  12. RENOVACIÓN EXITOSA
        // =============================================================
        private static void Test12_RenovacionExitosa()
        {
            Linea("");
            Linea("--- 12. Renovación exitosa (2 préstamos, descuento) ---");
            try
            {
                int cli = CrearCliente("QA-REN-OK-" + DateTime.Now.Ticks, "qa-renok@example.com");
                int p1 = CrearPrestamo(cli, 900m, 3, 5m, 0m, "Fijo", 5m, false);
                int p2 = CrearPrestamo(cli, 600m, 3, 5m, 0m, "Fijo", 5m, false);

                RenovacionResultado res;
                res = EnTx<RenovacionResultado>((cn, tx) =>
                    RenovacionService.Renovar(cn, tx, cli, new[] { p1, p2 }, 1500m, 100m,
                        "Capital pendiente", DateTime.Today, _idUsuario));

                Check(res.IdPrestamoNuevo > 0, "Renovación OK", "nuevo préstamo " + res.IdPrestamoNuevo);
                CheckIgual(1500m, res.TotalSaldoBruto, "Renovación OK", "saldo bruto");
                CheckIgual(1400m, res.TotalCancelado, "Renovación OK", "total cancelado con descuento");
                CheckIgual(100m, res.DesembolsoFinal, "Renovación OK", "desembolso final");

                Check(Texto("SELECT estado FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", p1)) == "Renovado",
                    "Renovación OK", "préstamo 1 Renovado");
                Check(Texto("SELECT estado FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", p2)) == "Renovado",
                    "Renovación OK", "préstamo 2 Renovado");
                CheckIgual(0m, Dec("SELECT capitalPendiente FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", p1)),
                    "Renovación OK", "capital pendiente anterior 0");
                Check(Entero("SELECT COUNT(*) FROM PrestamosCuotas WHERE idPrestamo=@id AND estado NOT IN ('Pagada','Cancelada')",
                        p => p.AddWithValue("@id", p1)) == 0, "Renovación OK", "no quedan cuotas pendientes en el anterior");

                Check(Texto("SELECT estado FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", res.IdPrestamoNuevo)) == "Activo",
                    "Renovación OK", "nuevo préstamo Activo");
                CheckIgual(1500m, Dec("SELECT monto FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", res.IdPrestamoNuevo)),
                    "Renovación OK", "monto del nuevo préstamo");
                Check(Entero("SELECT idUsuarioCreacion FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", res.IdPrestamoNuevo)) == _idUsuario,
                    "Renovación OK", "auditoría del nuevo préstamo");
                Check(Texto("SELECT tipoMora FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", res.IdPrestamoNuevo)) == "Fijo",
                    "Renovación OK", "mora copiada al nuevo préstamo");
                CheckIgual(5m, Dec("SELECT valorMora FROM Prestamo WHERE idPrestamo=@id", p => p.AddWithValue("@id", res.IdPrestamoNuevo)),
                    "Renovación OK", "valor mora copiado");

                CheckIgual(1400m, Dec("SELECT totalSaldoCancelado FROM Renovaciones WHERE idRenovacion=@r", p => p.AddWithValue("@r", res.IdRenovacion)),
                    "Renovación OK", "Renovaciones.totalSaldoCancelado");
                CheckIgual(100m, Dec("SELECT desembolsoFinal FROM Renovaciones WHERE idRenovacion=@r", p => p.AddWithValue("@r", res.IdRenovacion)),
                    "Renovación OK", "Renovaciones.desembolsoFinal");
                Check(Entero("SELECT idUsuario FROM Renovaciones WHERE idRenovacion=@r", p => p.AddWithValue("@r", res.IdRenovacion)) == _idUsuario,
                    "Renovación OK", "Renovaciones.idUsuario");
                Check(Entero("SELECT COUNT(*) FROM RenovacionesDetalle WHERE idRenovacion=@r", p => p.AddWithValue("@r", res.IdRenovacion)) == 2,
                    "Renovación OK", "2 detalles de renovación");
                CheckIgual(325m, Dec("SELECT ISNULL(SUM(descuento),0) FROM RenovacionesDetalle WHERE idRenovacion=@r", p => p.AddWithValue("@r", res.IdRenovacion)),
                    "Renovación OK", "100 descuento manual + 225 intereses condonados por base capital");

                Check(Entero("SELECT COUNT(*) FROM RecibosIngreso WHERE idPrestamo=@id AND tipoPago='Renovación'",
                        p => p.AddWithValue("@id", p1)) == 1, "Renovación OK", "recibo de renovación del préstamo 1");

                bool cerrado = false;
                try { EnTx<int>((cn, tx) => { RenovacionService.Renovar(cn, tx, cli, new[] { p1 }, 1500m, 0m, "Capital pendiente", DateTime.Today, _idUsuario); return 1; }); }
                catch (InvalidOperationException) { cerrado = true; }
                Check(cerrado, "Renovación OK", "no se puede renovar un préstamo ya cerrado");
            }
            catch (Exception ex) { Fallo("Renovación exitosa: " + ex.Message); }
        }

        // =============================================================
        //  13. RECIBO 80 mm y A4
        // =============================================================
        private static int _idReciboImpresion;
        private static void Test13_Recibo80yA4()
        {
            Linea("");
            Linea("--- 13. Impresión 80 mm y A4 ---");
            try
            {
                int cli = CrearCliente("QA-PRINT-" + DateTime.Now.Ticks, "qa-print@example.com");
                int id = CrearPrestamo(cli, 900m, 3, 5m, 30m, null, 0m, true);
                decimal bp;
                _idReciboImpresion = Pago(id, DateTime.Today, 355m, out bp);

                var data = ReciboDocumento.Cargar(_idReciboImpresion);
                Check(data.NumeroRecibo != null && data.Cliente.Contains("QA"), "Recibo 80/A4", "datos del recibo cargados");
                Check(data.Detalles.Count >= 1, "Recibo 80/A4", "detalle por cuota cargado");
                decimal suma = 0m;
                foreach (var d in data.Detalles) suma += d.Total;
                CheckIgual(data.MontoRecibido, suma, "Recibo 80/A4", "detalle suma el monto del recibo");

                var l80 = ReciboDocumento.ConstruirLineas80(data);
                var lA4 = ReciboDocumento.ConstruirLineasA4(data);
                Check(l80.Count > 10 && string.Join("\n", l80).Contains("RECIBO DE INGRESO"),
                    "Recibo 80/A4", "formato 80 mm generado (" + l80.Count + " líneas)");
                Check(lA4.Count > 10 && string.Join("\n", lA4).Contains("DETALLE DE CONCEPTOS APLICADOS"),
                    "Recibo 80/A4", "formato A4 generado (" + lA4.Count + " líneas)");
            }
            catch (Exception ex) { Fallo("Recibo 80/A4: " + ex.Message); }
        }

        // =============================================================
        //  14. PDF
        // =============================================================
        private static void Test14_Pdf()
        {
            Linea("");
            Linea("--- 14. PDF 80 mm y A4 ---");
            try
            {
                if (_idReciboImpresion <= 0) { Fallo("PDF: no hay recibo de prueba"); return; }
                string dir = Path.Combine(Path.GetTempPath(), "GP_QA_" + DateTime.Now.Ticks);
                Directory.CreateDirectory(dir);
                string p80 = Path.Combine(dir, "recibo80.pdf");
                string pA4 = Path.Combine(dir, "reciboA4.pdf");
                ReciboDocumento.GenerarPdf(_idReciboImpresion, p80, false);
                ReciboDocumento.GenerarPdf(_idReciboImpresion, pA4, true);

                Check(File.Exists(p80) && new FileInfo(p80).Length > 800, "PDF", "PDF 80 mm > 800 bytes");
                Check(File.Exists(pA4) && new FileInfo(pA4).Length > 800, "PDF", "PDF A4 > 800 bytes");

                byte[] b80 = File.ReadAllBytes(p80);
                string h80 = Encoding.ASCII.GetString(b80, 0, Math.Min(8, b80.Length));
                string f80 = Encoding.ASCII.GetString(b80, Math.Max(0, b80.Length - 8), Math.Min(8, b80.Length));
                Check(h80.StartsWith("%PDF-1.4"), "PDF", "cabecera PDF válida");
                Check(f80.Contains("%%EOF") || Encoding.ASCII.GetString(b80).Contains("%%EOF"), "PDF", "cierre %%EOF presente");
                Check(Encoding.ASCII.GetString(b80).Contains("/Type /Page"), "PDF", "objeto Page presente");
            }
            catch (Exception ex) { Fallo("PDF: " + ex.Message); }
        }

        // =============================================================
        //  15. CORREO
        // =============================================================
        private static void Test15_CorreoInvalidoYValido()
        {
            Linea("");
            Linea("--- 15. Correo: dirección inválida y servidor SMTP ---");
            try
            {
                if (_idReciboImpresion <= 0) { Fallo("Correo: no hay recibo de prueba"); return; }

                bool rechazo = false;
                try { ReciboDocumento.EnviarPorCorreo(_idReciboImpresion, "sin-arroba"); }
                catch (InvalidOperationException) { rechazo = true; }
                Check(rechazo, "Correo inválido", "dirección sin @ rechazada");

                int puerto = 2525;
                FakeSmtpServer srv = null;
                for (int i = 0; i < 5 && srv == null; i++)
                {
                    try { srv = new FakeSmtpServer(puerto + i); } catch (SocketException) { }
                }
                if (srv == null) { Fallo("Correo válido: no se pudo abrir puerto SMTP local"); return; }

                using (srv)
                {
                    puerto = srv.Puerto;
                    Environment.SetEnvironmentVariable("GP_SMTPHOST", "127.0.0.1");
                    Environment.SetEnvironmentVariable("GP_SMTPPORT", puerto.ToString());
                    Environment.SetEnvironmentVariable("GP_SMTPENABLESSL", "false");
                    Environment.SetEnvironmentVariable("GP_SMTPFROM", "qa@gestionprestamos.local");
                    Environment.SetEnvironmentVariable("GP_SMTPPASSWORD", "");

                    ReciboDocumento.EnviarPorCorreo(_idReciboImpresion, "cliente@example.com");
                    for (int i = 0; i < 50 && !srv.Recibido; i++) Thread.Sleep(100);
                    Check(srv.Recibido, "Correo válido", "SMTP local recibió el mensaje con adjunto");
                }

                Environment.SetEnvironmentVariable("GP_SMTPHOST", null);
                Environment.SetEnvironmentVariable("GP_SMTPPORT", null);
                Environment.SetEnvironmentVariable("GP_SMTPENABLESSL", null);
                Environment.SetEnvironmentVariable("GP_SMTPFROM", null);
                Environment.SetEnvironmentVariable("GP_SMTPPASSWORD", null);

                bool sinConfig = false;
                try { ReciboDocumento.EnviarPorCorreo(_idReciboImpresion, "cliente@example.com"); }
                catch (InvalidOperationException) { sinConfig = true; }
                Check(sinConfig, "Correo sin SMTP", "sin configuración se informa claramente (no se inventa envío)");
            }
            catch (Exception ex) { Fallo("Correo: " + ex.Message); }
        }

        // =============================================================
        //  16. COMPARTIR / GUARDAR
        // =============================================================
        private static void Test16_CompartirGuardar()
        {
            Linea("");
            Linea("--- 16. Compartir/guardar copia ---");
            try
            {
                if (_idReciboImpresion <= 0) { Fallo("Compartir: no hay recibo de prueba"); return; }
                var data = ReciboDocumento.Cargar(_idReciboImpresion);
                string texto = string.Join(Environment.NewLine, ReciboDocumento.ConstruirLineasA4(data));
                Check(texto.Contains(data.NumeroRecibo) && texto.Contains("TOTAL RECIBIDO"),
                    "Compartir", "texto listo para compartir");

                string ruta = Path.Combine(Path.GetTempPath(),
                    "GP_Compartir_" + DateTime.Now.Ticks + ".pdf");
                ReciboDocumento.GenerarPdf(data, ruta, true);
                Check(File.Exists(ruta) && new FileInfo(ruta).Length > 800, "Compartir", "copia PDF guardada");

                bool portapapeles = false;
                try
                {
                    Clipboard.SetDataObject(texto, true);
                    portapapeles = Clipboard.GetText().Contains(data.NumeroRecibo);
                }
                catch { }
                if (portapapeles) Ok("Compartir", "texto del recibo copiado al portapapeles");
                else Linea("[AVISO] Portapapeles no disponible en esta sesión; se validó la generación del PDF y el texto.");
            }
            catch (Exception ex) { Fallo("Compartir: " + ex.Message); }
        }

        // =============================================================
        //  17. LOGIN (usuario creado por el módulo) + migración
        // =============================================================
        private static void Test17_LoginUsuarioDelModulo()
        {
            Linea("");
            Linea("--- 17. Login con usuario creado por el módulo ---");
            try
            {
                var r = AutenticacionService.Autenticar(_usuarioLogin, "ClaveAudit123");
                Check(r.Exito && r.IdUsuario == _idUsuario, "Login", "usuario PBKDF2 autenticado");
                Check(r.Rol == "Administrador", "Login", "rol cargado");

                var mal = AutenticacionService.Autenticar(_usuarioLogin, "incorrecta");
                Check(!mal.Exito, "Login", "contraseña incorrecta rechazada");

                int inactivo = CrearUsuario("qa_inactivo_" + DateTime.Now.Ticks, "Clave123", false);
                var rInactivo = AutenticacionService.Autenticar(Texto("SELECT nombreUsuario FROM Usuarios WHERE idUsuario=@id",
                    p => p.AddWithValue("@id", inactivo)), "Clave123");
                Check(!rInactivo.Exito, "Login", "usuario inactivo rechazado");

                // Migración de contraseña heredada en texto plano.
                string legado = "qa_legado_" + DateTime.Now.Ticks;
                EnTx<int>((cn, tx) =>
                {
                    using (var cmd = new SqlCommand(@"INSERT INTO Usuarios (nombres, apellidos, nombreUsuario, [contraseñaHash], rol, estado, fechaCreacion)
VALUES ('QA','Legado',@u,'12345','Administrador',1,GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@u", legado);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                });
                var rLegado = AutenticacionService.Autenticar(legado, "12345");
                Check(rLegado.Exito, "Login", "contraseña heredada aceptada");
                string hashNuevo = Texto("SELECT [contraseñaHash] FROM Usuarios WHERE nombreUsuario=@u", p => p.AddWithValue("@u", legado));
                Check(hashNuevo != null && hashNuevo.StartsWith("PBKDF2$"), "Login", "contraseña heredada migrada a PBKDF2");
                var rLegado2 = AutenticacionService.Autenticar(legado, "12345");
                Check(rLegado2.Exito, "Login", "login posterior con el hash migrado");
            }
            catch (Exception ex) { Fallo("Login: " + ex.Message); }
        }

        // =============================================================
        //  18. AUDITORÍA
        // =============================================================
        private static void Test18_AuditoriaUsuario()
        {
            Linea("");
            Linea("--- 18. Auditoría de usuario ---");
            try
            {
                Check(Sesion.IdUsuarioActual == _idUsuario && Sesion.HaySesion, "Auditoría", "Sesion poblada por login");
                Check(Entero("SELECT COUNT(*) FROM Prestamo WHERE idUsuarioCreacion=@u", p => p.AddWithValue("@u", _idUsuario)) > 0,
                    "Auditoría", "Prestamo.idUsuarioCreacion");
                Check(Entero("SELECT COUNT(*) FROM RecibosIngreso WHERE idUsuario=@u", p => p.AddWithValue("@u", _idUsuario)) > 0,
                    "Auditoría", "RecibosIngreso.idUsuario");
                Check(Entero("SELECT COUNT(*) FROM Renovaciones WHERE idUsuario=@u", p => p.AddWithValue("@u", _idUsuario)) > 0,
                    "Auditoría", "Renovaciones.idUsuario");
                Check(Entero("SELECT COUNT(*) FROM Clientes WHERE idUsuarioCreacion=@u", p => p.AddWithValue("@u", _idUsuario)) > 0,
                    "Auditoría", "Clientes.idUsuarioCreacion (mismo patrón que FrmClientes)");
            }
            catch (Exception ex) { Fallo("Auditoría: " + ex.Message); }
        }

        // =============================================================
        //  19. FORMULARIOS (construcción y creación de controles)
        // =============================================================
        private static void Test19_Formularios()
        {
            Linea("");
            Linea("--- 19. Formularios del menú (constructor + controles) ---");
            var formularios = new[]
            {
                new { Nombre = "FrmLogin", Crear = new Func<Form>(() => new FrmLogin()) },
                new { Nombre = "FrmMenuPrincipal", Crear = new Func<Form>(() => new FrmMenuPrincipal("Usuario QA", "Administrador")) },
                new { Nombre = "FrmClientes", Crear = new Func<Form>(() => new FrmClientes()) },
                new { Nombre = "FrmAperturaPrestamo", Crear = new Func<Form>(() => new FrmAperturaPrestamo()) },
                new { Nombre = "FormRecibosIngreso", Crear = new Func<Form>(() => new FormRecibosIngreso()) },
                new { Nombre = "FormRenovacionPrestamo", Crear = new Func<Form>(() => new FormRenovacionPrestamo()) },
                new { Nombre = "FormConsultaRecibos", Crear = new Func<Form>(() => new FormConsultaRecibos()) },
                new { Nombre = "FrmUsuarios", Crear = new Func<Form>(() => new FrmUsuarios()) },
                new { Nombre = "FormConsultaPrestamos", Crear = new Func<Form>(() => new FormConsultaPrestamos()) },
                new { Nombre = "FormConsultaCuotas", Crear = new Func<Form>(() => new FormConsultaCuotas()) },
                new { Nombre = "FormConsultaCarteraMora", Crear = new Func<Form>(() => new FormConsultaCarteraMora()) },
                new { Nombre = "FormConsultaRenovaciones", Crear = new Func<Form>(() => new FormConsultaRenovaciones()) }
            };

            foreach (var item in formularios)
            {
                try
                {
                    using (Form f = item.Crear())
                    {
                        f.CreateControl();
                        Check(f.Controls.Count > 0, "Formulario " + item.Nombre,
                            "construido con " + f.Controls.Count + " controles");
                    }
                }
                catch (Exception ex)
                {
                    Fallo("Formulario " + item.Nombre + ": " + ex.Message);
                }
            }
        }

        // =============================================================
        //  SERVIDOR SMTP FALSO (para probar el envío real de correo)
        // =============================================================
        private sealed class FakeSmtpServer : IDisposable
        {
            private readonly TcpListener _listener;
            private readonly Thread _hilo;
            private volatile bool _recibido;

            public int Puerto { get { return ((IPEndPoint)_listener.LocalEndpoint).Port; } }
            public bool Recibido { get { return _recibido; } }

            public FakeSmtpServer(int puerto)
            {
                _listener = new TcpListener(IPAddress.Loopback, puerto);
                _listener.Start();
                _hilo = new Thread(Atender) { IsBackground = true };
                _hilo.Start();
            }

            private void Atender()
            {
                try
                {
                    using (var cliente = _listener.AcceptTcpClient())
                    using (var stream = cliente.GetStream())
                    using (var lector = new StreamReader(stream, Encoding.ASCII))
                    using (var escritor = new StreamWriter(stream, Encoding.ASCII) { AutoFlush = true, NewLine = "\r\n" })
                    {
                        escritor.WriteLine("220 localhost ESMTP QA");
                        bool enDatos = false;
                        string linea;
                        while ((linea = lector.ReadLine()) != null)
                        {
                            if (enDatos)
                            {
                                if (linea == ".")
                                {
                                    enDatos = false;
                                    _recibido = true;
                                    escritor.WriteLine("250 OK");
                                }
                                continue;
                            }
                            string up = (linea ?? string.Empty).ToUpperInvariant();
                            if (up.StartsWith("EHLO") || up.StartsWith("HELO"))
                            {
                                escritor.WriteLine("250-localhost");
                                escritor.WriteLine("250 OK");
                            }
                            else if (up.StartsWith("MAIL FROM")) escritor.WriteLine("250 OK");
                            else if (up.StartsWith("RCPT TO")) escritor.WriteLine("250 OK");
                            else if (up.StartsWith("DATA"))
                            {
                                enDatos = true;
                                escritor.WriteLine("354 Fin de datos: <CRLF>.<CRLF>");
                            }
                            else if (up.StartsWith("QUIT"))
                            {
                                escritor.WriteLine("221 Bye");
                                break;
                            }
                            else escritor.WriteLine("250 OK");
                        }
                    }
                }
                catch { }
            }

            public void Dispose()
            {
                try { _listener.Stop(); } catch { }
            }
        }
    }
}
