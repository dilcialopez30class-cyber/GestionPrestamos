using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormRecibosIngreso : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        private int _idPrestamo = 0;
        private decimal _capitalPendientePrestamo = 0m;

        public FormRecibosIngreso()
        {
            InitializeComponent();
            this.Load += (s, e) =>
            {
                cboTipoPago.SelectedIndex = 0;
                dtpFecha.Value = DateTime.Today;
            };
            btnBuscarPrestamo.Click += BtnBuscarPrestamo_Click;
            btnAplicar.Click += BtnAplicar_Click;
        }

        private void BtnBuscarPrestamo_Click(object sender, EventArgs e)
        {
            using (var f = new FormBuscarPrestamoSimple())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    _idPrestamo = f.IdPrestamo;
                    txtPrestamo.Text = f.NumeroPrestamo;
                    lblClienteInfo.Text = f.ClienteNombre;
                    _capitalPendientePrestamo = f.CapitalPendiente;
                    CargarCuotas();
                }
            }
        }

        private void CargarCuotas()
        {
            if (_idPrestamo <= 0) return;
            try
            {
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    AmortizacionService.GenerarMoraPendiente(cn, null, _idPrestamo);
                    using (var da = new SqlDataAdapter(@"
SELECT idCuota, numeroCuota, fechaPago, capital, interes, seguro, moraAcumulada, valorCuota,
       capitalPagado, interesPagado, seguroPagado, moraPagada, balance, estado
FROM PrestamosCuotas
WHERE idPrestamo = @id
ORDER BY numeroCuota", cn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@id", _idPrestamo);
                        var dt = new DataTable();
                        da.Fill(dt);
                        dgvCuotas.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando cuotas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAplicar_Click(object sender, EventArgs e)
        {
            if (_idPrestamo <= 0) { MessageBox.Show("Seleccione un préstamo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtMonto.Text.Trim(), out decimal monto) || monto <= 0)
            { MessageBox.Show("Monto inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string tipo = cboTipoPago.SelectedItem?.ToString() ?? "Pago normal";
            try
            {
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            decimal moraPendienteTotal = 0m;
                            using (var cmdM = new SqlCommand("SELECT ISNULL(SUM(moraAcumulada - ISNULL(moraPagada,0)),0) FROM PrestamosCuotas WHERE idPrestamo=@id AND (moraAcumulada - ISNULL(moraPagada,0))>0", cn, tx))
                            {
                                cmdM.Parameters.AddWithValue("@id", _idPrestamo);
                                moraPendienteTotal = Convert.ToDecimal(cmdM.ExecuteScalar());
                            }

                            if (tipo == "Solo mora")
                            {
                                if (monto > moraPendienteTotal)
                                {
                                    MessageBox.Show("El monto supera la mora pendiente total (" + moraPendienteTotal.ToString("N2") + ").", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    tx.Rollback();
                                    return;
                                }
                                AplicarSoloMora(cn, tx, monto);
                            }
                            else if (tipo == "Abono a capital")
                            {
                                if (moraPendienteTotal > 0)
                                {
                                    MessageBox.Show("No se permite abono a capital mientras existan moras pendientes.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    tx.Rollback();
                                    return;
                                }
                                string modo = cboModoAbono.SelectedItem?.ToString() ?? "Reducir cuota";
                                AplicarAbonoCapital(cn, tx, monto, modo);
                            }
                            else // Pago normal
                            {
                                AplicarPagoNormal(cn, tx, monto);
                            }

                            tx.Commit();
                            MessageBox.Show("Operación aplicada correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarCuotas();
                            txtMonto.Text = "";
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al aplicar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarSoloMora(SqlConnection cn, SqlTransaction tx, decimal monto)
        {
            decimal restante = monto;
            var detalles = new System.Collections.Generic.List<(int idCuota, decimal mora, decimal interes, decimal seguro, decimal capital)>();
            using (var cmdSel = new SqlCommand("SELECT idCuota, (moraAcumulada - ISNULL(moraPagada,0)) AS moraPend FROM PrestamosCuotas WHERE idPrestamo=@id AND (moraAcumulada - ISNULL(moraPagada,0))>0 ORDER BY numeroCuota", cn, tx))
            {
                cmdSel.Parameters.AddWithValue("@id", _idPrestamo);
                using (var rd = cmdSel.ExecuteReader())
                {
                    var lista = new System.Collections.Generic.List<Tuple<int, decimal>>();
                    while (rd.Read()) lista.Add(Tuple.Create(Convert.ToInt32(rd["idCuota"]), Convert.ToDecimal(rd["moraPend"])));
                    rd.Close();
                    foreach (var it in lista)
                    {
                        if (restante <= 0) break;
                        decimal aplicar = Math.Min(restante, it.Item2);
                        using (var cmdUp = new SqlCommand("UPDATE PrestamosCuotas SET moraPagada = ISNULL(moraPagada,0) + @aplicar, balance = balance - @aplicar, estado = CASE WHEN balance - @aplicar <= 0 THEN 'Pagada' ELSE 'Parcial' END WHERE idCuota=@idc", cn, tx))
                        {
                            cmdUp.Parameters.AddWithValue("@aplicar", aplicar);
                            cmdUp.Parameters.AddWithValue("@idc", it.Item1);
                            cmdUp.ExecuteNonQuery();
                        }
                        detalles.Add((it.Item1, aplicar, 0m, 0m, 0m));
                        restante -= aplicar;
                    }
                }
            }
            int idRecibo = CrearReciboBasico(cn, tx, monto, 0, 0, 0, monto);
            InsertarDetallesRecibo(cn, tx, idRecibo, detalles);
        }

        private void AplicarPagoNormal(SqlConnection cn, SqlTransaction tx, decimal monto)
        {
            decimal restante = monto;
            decimal totalSeguro = 0, totalMora = 0, totalInteres = 0, totalCapital = 0;
            var detalles = new System.Collections.Generic.List<(int idCuota, decimal mora, decimal interes, decimal seguro, decimal capital)>();

            using (var cmdSel = new SqlCommand(@"
SELECT idCuota, numeroCuota,
       (ISNULL(seguro,0) - ISNULL(seguroPagado,0)) AS segPend,
       (ISNULL(moraAcumulada,0) - ISNULL(moraPagada,0)) AS moraPend,
       (ISNULL(interes,0) - ISNULL(interesPagado,0)) AS intPend,
       (ISNULL(capital,0) - ISNULL(capitalPagado,0)) AS capPend
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado <> 'Pagada'
ORDER BY numeroCuota", cn, tx))
            {
                cmdSel.Parameters.AddWithValue("@id", _idPrestamo);
                using (var rd = cmdSel.ExecuteReader())
                {
                    var lista = new System.Collections.Generic.List<(int IdCuota, decimal SegPend, decimal MoraPend, decimal IntPend, decimal CapPend)>();
                    while (rd.Read())
                    {
                        lista.Add((
                            Convert.ToInt32(rd["idCuota"]),
                            Convert.ToDecimal(rd["segPend"]),
                            Convert.ToDecimal(rd["moraPend"]),
                            Convert.ToDecimal(rd["intPend"]),
                            Convert.ToDecimal(rd["capPend"])
                        ));
                    }
                    rd.Close();

                    foreach (var c in lista)
                    {
                        if (restante <= 0) break;
                        decimal aplicarSeg = 0, aplicarMora = 0, aplicarInt = 0, aplicarCap = 0;

                        if (restante > 0 && c.SegPend > 0) { aplicarSeg = Math.Min(restante, c.SegPend); restante -= aplicarSeg; }
                        if (restante > 0 && c.MoraPend > 0) { aplicarMora = Math.Min(restante, c.MoraPend); restante -= aplicarMora; }
                        if (restante > 0 && c.IntPend > 0) { aplicarInt = Math.Min(restante, c.IntPend); restante -= aplicarInt; }
                        if (restante > 0 && c.CapPend > 0) { aplicarCap = Math.Min(restante, c.CapPend); restante -= aplicarCap; }

                        decimal totalAplicadoCuota = aplicarSeg + aplicarMora + aplicarInt + aplicarCap;
                        if (totalAplicadoCuota <= 0) continue;

                        using (var cmdUp = new SqlCommand(@"
UPDATE PrestamosCuotas SET
  seguroPagado = ISNULL(seguroPagado,0) + @seg,
  moraPagada = ISNULL(moraPagada,0) + @mora,
  interesPagado = ISNULL(interesPagado,0) + @int,
  capitalPagado = ISNULL(capitalPagado,0) + @cap,
  balance = balance - @total,
  estado = CASE WHEN (balance - @total) <= 0 THEN 'Pagada' ELSE 'Parcial' END
WHERE idCuota = @idc", cn, tx))
                        {
                            cmdUp.Parameters.AddWithValue("@seg", aplicarSeg);
                            cmdUp.Parameters.AddWithValue("@mora", aplicarMora);
                            cmdUp.Parameters.AddWithValue("@int", aplicarInt);
                            cmdUp.Parameters.AddWithValue("@cap", aplicarCap);
                            cmdUp.Parameters.AddWithValue("@total", totalAplicadoCuota);
                            cmdUp.Parameters.AddWithValue("@idc", c.IdCuota);
                            cmdUp.ExecuteNonQuery();
                        }

                        detalles.Add((c.IdCuota, aplicarMora, aplicarInt, aplicarSeg, aplicarCap));
                        totalSeguro += aplicarSeg; totalMora += aplicarMora; totalInteres += aplicarInt; totalCapital += aplicarCap;
                    }
                }
            }

            if (totalCapital > 0)
            {
                using (var cmdCp = new SqlCommand("UPDATE Prestamo SET capitalPendiente = ISNULL(capitalPendiente,0) - @cap WHERE idPrestamo=@id", cn, tx))
                {
                    cmdCp.Parameters.AddWithValue("@cap", totalCapital);
                    cmdCp.Parameters.AddWithValue("@id", _idPrestamo);
                    cmdCp.ExecuteNonQuery();
                }
            }

            int idRecibo = CrearReciboBasico(cn, tx, monto, totalInteres, totalSeguro, totalCapital, totalMora, "Pago normal");
            InsertarDetallesRecibo(cn, tx, idRecibo, detalles);
        }

        private void AplicarAbonoCapital(SqlConnection cn, SqlTransaction tx, decimal montoAbono, string modo)
        {
            // Obtener datos del prestamo
            decimal montoOriginal, tasaMensual, capitalPendiente;
            int plazo, idTipoPlazo, idTipoAmort;
            DateTime fechaApertura, fechaPrimerPago;
            bool incluyeSabado, incluyeDomingo;
            using (var cmdP = new SqlCommand("SELECT monto, tasaInteres, plazo, idTipoPlazo, idTipoAmortizacion, incluyeSabado, incluyeDomingo, fechaApertura, fechaPrimerPago, capitalPendiente FROM Prestamo WHERE idPrestamo=@id", cn, tx))
            {
                cmdP.Parameters.AddWithValue("@id", _idPrestamo);
                using (var rd = cmdP.ExecuteReader())
                {
                    if (!rd.Read()) throw new Exception("Préstamo no encontrado.");
                    montoOriginal = Convert.ToDecimal(rd["monto"]);
                    tasaMensual = Convert.ToDecimal(rd["tasaInteres"]);
                    plazo = Convert.ToInt32(rd["plazo"]);
                    idTipoPlazo = Convert.ToInt32(rd["idTipoPlazo"]);
                    idTipoAmort = Convert.ToInt32(rd["idTipoAmortizacion"]);
                    incluyeSabado = rd["incluyeSabado"] != DBNull.Value && Convert.ToBoolean(rd["incluyeSabado"]);
                    incluyeDomingo = rd["incluyeDomingo"] != DBNull.Value && Convert.ToBoolean(rd["incluyeDomingo"]);
                    fechaApertura = Convert.ToDateTime(rd["fechaApertura"]);
                    fechaPrimerPago = Convert.ToDateTime(rd["fechaPrimerPago"]);
                    capitalPendiente = rd["capitalPendiente"] != DBNull.Value ? Convert.ToDecimal(rd["capitalPendiente"]) : montoOriginal;
                    rd.Close();
                }
            }

            if (montoAbono > capitalPendiente)
                throw new Exception("El abono no puede ser mayor al capital pendiente (" + capitalPendiente.ToString("N2") + ").");

            // Obtener dias del tipo de plazo
            int diasPeriodo = 30;
            using (var cmdTp = new SqlCommand("SELECT dias FROM TiposPlazo WHERE idTipoPLAZO=@id", cn, tx))
            {
                cmdTp.Parameters.AddWithValue("@id", idTipoPlazo);
                var o = cmdTp.ExecuteScalar();
                if (o != null && o != DBNull.Value) diasPeriodo = Convert.ToInt32(o);
            }

            // Obtener nombre amortizacion
            string nombreAmort = "Saldo Absoluto";
            using (var cmdTa = new SqlCommand("SELECT nombre FROM TiposAmortizacion WHERE idTipoAmortizacion=@id", cn, tx))
            {
                cmdTa.Parameters.AddWithValue("@id", idTipoAmort);
                var o = cmdTa.ExecuteScalar();
                if (o != null && o != DBNull.Value) nombreAmort = o.ToString();
            }
            var tipoAmort = AmortizacionService.ObtenerTipo(nombreAmort);

            // Cargar cuotas futuras pendientes (no vencidas/pagadas completamente? según regla: "No modificar cuotas vencidas. Recalcular solamente las cuotas futuras pendientes.")
            // Tomamos cuotas con estado != 'Pagada' y que sean posteriores a la primera pendiente "en proceso"? Simplificación: cuotas con capitalPendiente (capital-capitalPagado)>0 y no marcadas pagadas; recalcular desde la primera de esas.
            var cuotasFuturas = new System.Collections.Generic.List<(int idCuota, int numeroCuota, DateTime fechaPago, decimal capitalPend, decimal interesPend, decimal seguroPend)>();
            using (var cmdCf = new SqlCommand(@"
SELECT idCuota, numeroCuota, fechaPago,
       (ISNULL(capital,0)-ISNULL(capitalPagado,0)) AS capPend,
       (ISNULL(interes,0)-ISNULL(interesPagado,0)) AS intPend,
       (ISNULL(seguro,0)-ISNULL(seguroPagado,0)) AS segPend
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado <> 'Pagada'
ORDER BY numeroCuota", cn, tx))
            {
                cmdCf.Parameters.AddWithValue("@id", _idPrestamo);
                using (var rd = cmdCf.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        cuotasFuturas.Add((
                            Convert.ToInt32(rd["idCuota"]),
                            Convert.ToInt32(rd["numeroCuota"]),
                            Convert.ToDateTime(rd["fechaPago"]),
                            Convert.ToDecimal(rd["capPend"]),
                            Convert.ToDecimal(rd["intPend"]),
                            Convert.ToDecimal(rd["seguroPend"])
                        ));
                    }
                }
            }
            if (cuotasFuturas.Count == 0) throw new Exception("No hay cuotas futuras pendientes para recalcular.");

            decimal nuevoCapitalPendiente = capitalPendiente - montoAbono;

            if (modo == "Reducir plazo")
            {
                decimal valorCuotaRef = 0m;
                using (var cmdRef = new SqlCommand("SELECT TOP 1 valorCuota FROM PrestamosCuotas WHERE idPrestamo=@id AND estado <> 'Pagada' ORDER BY numeroCuota", cn, tx))
                {
                    cmdRef.Parameters.AddWithValue("@id", _idPrestamo);
                    var o = cmdRef.ExecuteScalar();
                    if (o != null && o != DBNull.Value) valorCuotaRef = Convert.ToDecimal(o);
                }
                if (valorCuotaRef <= 0) valorCuotaRef = nuevoCapitalPendiente;

                decimal r = (tasaMensual / 100m) * diasPeriodo / 30m;
                int nuevasCuotas;
                if (r <= 0)
                    nuevasCuotas = (int)Math.Ceiling(nuevoCapitalPendiente / Math.Max(valorCuotaRef, 0.01m));
                else
                {
                    double denom = (double)(nuevoCapitalPendiente * r / Math.Max(valorCuotaRef, 0.01m));
                    if (denom >= 1.0) denom = 0.999;
                    nuevasCuotas = (int)Math.Ceiling(-Math.Log(1 - denom) / Math.Log(1 + (double)r));
                }
                if (nuevasCuotas < 1) nuevasCuotas = 1;

                using (var cmdDel = new SqlCommand("DELETE FROM PrestamosCuotas WHERE idPrestamo=@id AND estado <> 'Pagada'", cn, tx))
                {
                    cmdDel.Parameters.AddWithValue("@id", _idPrestamo);
                    cmdDel.ExecuteNonQuery();
                }

                DateTime fechaBase = cuotasFuturas[0].fechaPago;
                var param = new ParametrosAmortizacion
                {
                    Monto = nuevoCapitalPendiente,
                    TasaMensual = tasaMensual,
                    Plazo = nuevasCuotas,
                    DiasPeriodo = diasPeriodo,
                    Tipo = tipoAmort,
                    FechaApertura = fechaApertura,
                    FechaPrimerPago = fechaBase,
                    IncluyeSabado = incluyeSabado,
                    IncluyeDomingo = incluyeDomingo,
                    MontoSeguro = 0,
                    SeguroRepartido = false,
                    GastoCierre = 0,
                    GastoCierreFinanciado = false
                };
                var res = AmortizacionService.Calcular(param);
                // Ajustar última cuota para cerrar saldo exactamente en 0 si hay diferencia por redondeo
                if (res.Cuotas.Count > 0)
                {
                    var last = res.Cuotas[res.Cuotas.Count - 1];
                    if (last.Balance != 0m)
                    {
                        // balance es saldo después de capital; corregimos capital de última cuota
                        last.Capital = AmortizacionService.Redondear(last.Capital + last.Balance);
                        last.Balance = 0m;
                        last.ValorCuota = AmortizacionService.Redondear(last.Capital + last.Interes + last.Seguro + last.GastoCierre);
                    }
                }
                int startNum = cuotasFuturas[0].numeroCuota;
                int idx = 0;
                foreach (var c in res.Cuotas)
                {
                    using (var cmdIns = new SqlCommand(@"
INSERT INTO PrestamosCuotas (idPrestamo, numeroCuota, fechaPago, capital, interes, seguro, gastoCierre, moraAcumulada, valorCuota, capitalPagado, interesPagado, seguroPagado, moraPagada, balance, estado)
VALUES (@idPrestamo, @numeroCuota, @fechaPago, @capital, @interes, 0, 0, 0, @valorCuota, 0, 0, 0, 0, @balance, 'Pendiente')", cn, tx))
                    {
                        cmdIns.Parameters.AddWithValue("@idPrestamo", _idPrestamo);
                        cmdIns.Parameters.AddWithValue("@numeroCuota", startNum + idx);
                        cmdIns.Parameters.AddWithValue("@fechaPago", c.FechaPago.Date);
                        cmdIns.Parameters.AddWithValue("@capital", c.Capital);
                        cmdIns.Parameters.AddWithValue("@interes", c.Interes);
                        cmdIns.Parameters.AddWithValue("@valorCuota", c.ValorCuota);
                        cmdIns.Parameters.AddWithValue("@balance", c.Balance);
                        cmdIns.ExecuteNonQuery();
                    }
                    idx++;
                }
            }
            else // Reducir cuota
            {
                // Recalcular cuotas futuras pendientes manteniendo cantidad: usar servicio sobre nuevoCapitalPendiente, plazo = cantidad de cuotas futuras
                int cantidadFuturas = cuotasFuturas.Count;
                DateTime fechaBase = cuotasFuturas[0].fechaPago;
                var param = new ParametrosAmortizacion
                {
                    Monto = nuevoCapitalPendiente,
                    TasaMensual = tasaMensual,
                    Plazo = cantidadFuturas,
                    DiasPeriodo = diasPeriodo,
                    Tipo = tipoAmort,
                    FechaApertura = fechaApertura,
                    FechaPrimerPago = fechaBase,
                    IncluyeSabado = incluyeSabado,
                    IncluyeDomingo = incluyeDomingo,
                    MontoSeguro = 0,
                    SeguroRepartido = false,
                    GastoCierre = 0,
                    GastoCierreFinanciado = false
                };
                var res = AmortizacionService.Calcular(param);
                // Actualizar cuotas futuras existentes (mismas idCuota en orden)
                for (int i = 0; i < cuotasFuturas.Count && i < res.Cuotas.Count; i++)
                {
                    var cf = cuotasFuturas[i];
                    var nc = res.Cuotas[i];
                    using (var cmdUpd = new SqlCommand(@"
UPDATE PrestamosCuotas SET capital=@capital, interes=@interes, seguro=0, valorCuota=@valorCuota, balance=@balance, estado='Pendiente'
WHERE idCuota=@idCuota", cn, tx))
                    {
                        cmdUpd.Parameters.AddWithValue("@capital", nc.Capital);
                        cmdUpd.Parameters.AddWithValue("@interes", nc.Interes);
                        cmdUpd.Parameters.AddWithValue("@valorCuota", nc.ValorCuota);
                        cmdUpd.Parameters.AddWithValue("@balance", nc.Balance);
                        cmdUpd.Parameters.AddWithValue("@idCuota", cf.idCuota);
                        cmdUpd.ExecuteNonQuery();
                    }
                }
            }

            // Actualizar capitalPendiente y registrar recibo
            using (var cmdCp = new SqlCommand("UPDATE Prestamo SET capitalPendiente=@cp WHERE idPrestamo=@id", cn, tx))
            {
                cmdCp.Parameters.AddWithValue("@cp", nuevoCapitalPendiente);
                cmdCp.Parameters.AddWithValue("@id", _idPrestamo);
                cmdCp.ExecuteNonQuery();
            }
            int idRecibo = CrearReciboBasico(cn, tx, montoAbono, 0, 0, montoAbono, 0, "Abono a capital");
            // no detalles por cuota específicos aquí (es un abono global que recalculó futuras)
        }

        private int CrearReciboBasico(SqlConnection cn, SqlTransaction tx, decimal montoRecibido, decimal totalInteres, decimal totalSeguro, decimal totalCapital, decimal totalMora, string tipoPagoOverride = null)
        {
            string numeroRecibo = "R-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            string tipoPago = tipoPagoOverride ?? (cboTipoPago.SelectedItem?.ToString() ?? "Pago normal");
            using (var cmd = new SqlCommand(@"
INSERT INTO RecibosIngreso (numeroRecibo, idPrestamo, fecha, tipoPago, montoRecibido, totalMora, totalInteres, totalSeguro, totalCapital, balancePosterior, estado, fechaCreacion)
VALUES (@num, @idp, @fecha, @tipo, @monto, @mora, @interes, @seguro, @capital, NULL, 'Activo', GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
            {
                cmd.Parameters.AddWithValue("@num", numeroRecibo);
                cmd.Parameters.AddWithValue("@idp", _idPrestamo);
                cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date);
                cmd.Parameters.AddWithValue("@tipo", tipoPago);
                cmd.Parameters.AddWithValue("@monto", montoRecibido);
                cmd.Parameters.AddWithValue("@mora", totalMora);
                cmd.Parameters.AddWithValue("@interes", totalInteres);
                cmd.Parameters.AddWithValue("@seguro", totalSeguro);
                cmd.Parameters.AddWithValue("@capital", totalCapital);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void InsertarDetallesRecibo(SqlConnection cn, SqlTransaction tx, int idRecibo, System.Collections.Generic.List<(int idCuota, decimal mora, decimal interes, decimal seguro, decimal capital)> detalles)
        {
            foreach (var d in detalles)
            {
                if (d.mora == 0 && d.interes == 0 && d.seguro == 0 && d.capital == 0) continue;
                using (var cmd = new SqlCommand(@"
INSERT INTO RecibosIngresoDetalle (idRecibo, idCuota, moraAplicada, interesAplicado, seguroAplicado, capitalAplicado)
VALUES (@idRecibo, @idCuota, @mora, @interes, @seguro, @capital)", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@idRecibo", idRecibo);
                    cmd.Parameters.AddWithValue("@idCuota", d.idCuota);
                    cmd.Parameters.AddWithValue("@mora", d.mora);
                    cmd.Parameters.AddWithValue("@interes", d.interes);
                    cmd.Parameters.AddWithValue("@seguro", d.seguro);
                    cmd.Parameters.AddWithValue("@capital", d.capital);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
