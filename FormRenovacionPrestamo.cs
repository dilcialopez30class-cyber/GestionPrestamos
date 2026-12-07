using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormRenovacionPrestamo : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        private int _idCliente = 0;
        private DataTable _dtPrevios;

        public FormRenovacionPrestamo()
        {
            InitializeComponent();
            _dtPrevios = new DataTable();
            _dtPrevios.Columns.Add("idPrestamo", typeof(int));
            _dtPrevios.Columns.Add("numeroPrestamo", typeof(string));
            _dtPrevios.Columns.Add("saldoSeleccionado", typeof(decimal));
            dgvPrevios.DataSource = _dtPrevios;

            this.Load += (s, e) => { cboModalidad.SelectedIndex = 0; dtpFechaCorte.Value = DateTime.Today; };
            btnBuscarCliente.Click += BtnBuscarCliente_Click;
            btnAgregarPrestamo.Click += BtnAgregarPrestamo_Click;
            btnCalcular.Click += BtnCalcular_Click;
            btnGuardarRenovacion.Click += BtnGuardarRenovacion_Click;
        }

        private void BtnBuscarCliente_Click(object sender, EventArgs e)
        {
            using (var f = new FrmBuscarCliente())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    _idCliente = f.IdCliente;
                    txtCliente.Text = $"{f.Documento} - {f.NombreCompleto}";
                    _dtPrevios.Clear();
                }
            }
        }

        private void BtnAgregarPrestamo_Click(object sender, EventArgs e)
        {
            if (_idCliente <= 0) { MessageBox.Show("Seleccione un cliente primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (_dtPrevios.Rows.Count >= 3) { MessageBox.Show("Máximo 3 préstamos anteriores.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            using (var f = new FormBuscarPrestamoSimple())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    foreach (DataRow r in _dtPrevios.Rows)
                    {
                        if (Convert.ToInt32(r["idPrestamo"]) == f.IdPrestamo) { MessageBox.Show("Ese préstamo ya fue agregado.", "Aviso"); return; }
                    }
                    // validar mismo cliente (simple: confiamos en búsqueda; en producción validar contra BD)
                    _dtPrevios.Rows.Add(f.IdPrestamo, f.NumeroPrestamo, 0m);
                }
            }
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            if (_dtPrevios.Rows.Count == 0) { MessageBox.Show("Agregue al menos un préstamo anterior.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtNuevoMonto.Text.Trim(), out decimal nuevoMonto) || nuevoMonto <= 0) { MessageBox.Show("Monto nuevo inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string modalidad = cboModalidad.SelectedItem?.ToString() ?? "Capital pendiente";
            DateTime fechaCorte = dtpFechaCorte.Value.Date;
            decimal totalSaldos = 0m;
            try
            {
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    foreach (DataRow r in _dtPrevios.Rows)
                    {
                        int idp = Convert.ToInt32(r["idPrestamo"]);
                        decimal saldo = 0m;
                        if (modalidad == "Capital pendiente")
                        {
                            using (var cmd = new SqlCommand("SELECT ISNULL(capitalPendiente,0) FROM Prestamo WHERE idPrestamo=@id", cn))
                            {
                                cmd.Parameters.AddWithValue("@id", idp);
                                saldo = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                        }
                        else if (modalidad == "Saldo a una fecha")
                        {
                            using (var cmd = new SqlCommand(@"
SELECT ISNULL(SUM((ISNULL(capital,0)-ISNULL(capitalPagado,0)) + (ISNULL(interes,0)-ISNULL(interesPagado,0)) + (ISNULL(seguro,0)-ISNULL(seguroPagado,0)) + (ISNULL(moraAcumulada,0)-ISNULL(moraPagada,0))),0)
FROM PrestamosCuotas WHERE idPrestamo=@id AND fechaPago <= @fc AND estado <> 'Pagada'", cn))
                            {
                                cmd.Parameters.AddWithValue("@id", idp);
                                cmd.Parameters.AddWithValue("@fc", fechaCorte);
                                saldo = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                        }
                        else // Saldo general
                        {
                            using (var cmd = new SqlCommand(@"
SELECT ISNULL(SUM((ISNULL(capital,0)-ISNULL(capitalPagado,0)) + (ISNULL(interes,0)-ISNULL(interesPagado,0)) + (ISNULL(seguro,0)-ISNULL(seguroPagado,0)) + (ISNULL(moraAcumulada,0)-ISNULL(moraPagada,0))),0)
FROM PrestamosCuotas WHERE idPrestamo=@id AND estado <> 'Pagada'", cn))
                            {
                                cmd.Parameters.AddWithValue("@id", idp);
                                saldo = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                        }
                        r["saldoSeleccionado"] = saldo;
                        totalSaldos += saldo;
                    }
                }
                txtTotalSaldos.Text = totalSaldos.ToString("N2");
                decimal desembolso = nuevoMonto - totalSaldos;
                txtDesembolsoFinal.Text = desembolso.ToString("N2");
                MessageBox.Show("Saldos calculados.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculando saldos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardarRenovacion_Click(object sender, EventArgs e)
        {
            if (_idCliente <= 0 || _dtPrevios.Rows.Count == 0) { MessageBox.Show("Complete cliente y préstamos anteriores.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtNuevoMonto.Text.Trim(), out decimal nuevoMonto) || nuevoMonto <= 0) { MessageBox.Show("Monto nuevo inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtTotalSaldos.Text.Replace(",", ""), out decimal totalSaldos)) { MessageBox.Show("Calcule los saldos primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            int primerId = Convert.ToInt32(_dtPrevios.Rows[0]["idPrestamo"]);
                            int idTipoPrestamo, idTipoPlazo, idTipoAmort, plazo;
                            decimal tasa, seguro, gastoCierre;
                            bool incluyeSabado, incluyeDomingo, gastoFinanciado;
                            DateTime fechaApertura = DateTime.Today;
                            using (var cmd = new SqlCommand(@"SELECT idTipoPrestamo, idTipoPlazo, idTipoAmortizacion, plazo, tasaInteres, incluyeSabado, incluyeDomingo, montoSeguro, gastoCierre, gastoCierreFinanciado
FROM Prestamo WHERE idPrestamo=@id", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", primerId);
                                using (var rd = cmd.ExecuteReader())
                                {
                                    if (!rd.Read()) throw new Exception("No se pudo leer préstamo base.");
                                    idTipoPrestamo = Convert.ToInt32(rd["idTipoPrestamo"]);
                                    idTipoPlazo = Convert.ToInt32(rd["idTipoPlazo"]);
                                    idTipoAmort = Convert.ToInt32(rd["idTipoAmortizacion"]);
                                    plazo = Convert.ToInt32(rd["plazo"]);
                                    tasa = Convert.ToDecimal(rd["tasaInteres"]);
                                    incluyeSabado = rd["incluyeSabado"] != DBNull.Value && Convert.ToBoolean(rd["incluyeSabado"]);
                                    incluyeDomingo = rd["incluyeDomingo"] != DBNull.Value && Convert.ToBoolean(rd["incluyeDomingo"]);
                                    seguro = rd["montoSeguro"] != DBNull.Value ? Convert.ToDecimal(rd["montoSeguro"]) : 0m;
                                    gastoCierre = rd["gastoCierre"] != DBNull.Value ? Convert.ToDecimal(rd["gastoCierre"]) : 0m;
                                    gastoFinanciado = rd["gastoCierreFinanciado"] != DBNull.Value && Convert.ToBoolean(rd["gastoCierreFinanciado"]);
                                    rd.Close();
                                }
                            }
                            int diasPeriodo = 30;
                            using (var cmdTp = new SqlCommand("SELECT dias FROM TiposPlazo WHERE idTipoPLAZO=@id", cn, tx))
                            {
                                cmdTp.Parameters.AddWithValue("@id", idTipoPlazo);
                                var o = cmdTp.ExecuteScalar();
                                if (o != null && o != DBNull.Value) diasPeriodo = Convert.ToInt32(o);
                            }
                            string nombreAmort = "Saldo Absoluto";
                            using (var cmdTa = new SqlCommand("SELECT nombre FROM TiposAmortizacion WHERE idTipoAmortizacion=@id", cn, tx))
                            {
                                cmdTa.Parameters.AddWithValue("@id", idTipoAmort);
                                var o = cmdTa.ExecuteScalar();
                                if (o != null && o != DBNull.Value) nombreAmort = o.ToString();
                            }
                            var tipoAmort = AmortizacionService.ObtenerTipo(nombreAmort);
                            var fechaPrimerPago = AmortizacionService.CalcularFechaPrimerPago(fechaApertura, diasPeriodo, incluyeSabado, incluyeDomingo);

                            string numeroPrestamo = "P-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                            decimal desembolsoFinal = nuevoMonto - totalSaldos;
                            int idPrestamoNuevo;
                            using (var cmdIns = new SqlCommand(@"
INSERT INTO Prestamo (numeroPrestamo, idCliente, idTipoPrestamo, monto, plazo, tasaInteres, idTipoPlazo, idTipoAmortizacion,
 incluyeSabado, incluyeDomingo, tipoMora, valorMora, tipoSeguro, montoSeguro, gastoCierre, gastoCierreFinanciado,
 desembolso, fechaApertura, fechaPrimerPago, capitalPendiente, estado, fechaCreacion)
VALUES (@numeroPrestamo, @idCliente, @idTipoPrestamo, @monto, @plazo, @tasa, @idTipoPlazo, @idTipoAmort,
 @incluyeSabado, @incluyeDomingo, NULL, NULL, NULL, @montoSeguro, @gastoCierre, @gastoFinanciado,
 @desembolso, @fechaApertura, @fechaPrimerPago, @capitalPendiente, 'Activo', GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
                            {
                                cmdIns.Parameters.AddWithValue("@numeroPrestamo", numeroPrestamo);
                                cmdIns.Parameters.AddWithValue("@idCliente", _idCliente);
                                cmdIns.Parameters.AddWithValue("@idTipoPrestamo", idTipoPrestamo);
                                cmdIns.Parameters.AddWithValue("@monto", nuevoMonto);
                                cmdIns.Parameters.AddWithValue("@plazo", plazo);
                                cmdIns.Parameters.AddWithValue("@tasa", tasa);
                                cmdIns.Parameters.AddWithValue("@idTipoPlazo", idTipoPlazo);
                                cmdIns.Parameters.AddWithValue("@idTipoAmort", idTipoAmort);
                                cmdIns.Parameters.AddWithValue("@incluyeSabado", incluyeSabado);
                                cmdIns.Parameters.AddWithValue("@incluyeDomingo", incluyeDomingo);
                                cmdIns.Parameters.AddWithValue("@montoSeguro", seguro);
                                cmdIns.Parameters.AddWithValue("@gastoCierre", gastoCierre);
                                cmdIns.Parameters.AddWithValue("@gastoFinanciado", gastoFinanciado);
                                cmdIns.Parameters.AddWithValue("@desembolso", desembolsoFinal);
                                cmdIns.Parameters.AddWithValue("@fechaApertura", fechaApertura);
                                cmdIns.Parameters.AddWithValue("@fechaPrimerPago", fechaPrimerPago);
                                cmdIns.Parameters.AddWithValue("@capitalPendiente", nuevoMonto);
                                idPrestamoNuevo = Convert.ToInt32(cmdIns.ExecuteScalar());
                            }
                            var param = new ParametrosAmortizacion
                            {
                                Monto = nuevoMonto,
                                TasaMensual = tasa,
                                Plazo = plazo,
                                DiasPeriodo = diasPeriodo,
                                Tipo = tipoAmort,
                                FechaApertura = fechaApertura,
                                FechaPrimerPago = fechaPrimerPago,
                                IncluyeSabado = incluyeSabado,
                                IncluyeDomingo = incluyeDomingo,
                                MontoSeguro = seguro,
                                SeguroRepartido = false,
                                GastoCierre = gastoCierre,
                                GastoCierreFinanciado = gastoFinanciado
                            };
                            var res = AmortizacionService.Calcular(param);
                            foreach (var c in res.Cuotas)
                            {
                                using (var cmdC = new SqlCommand(@"INSERT INTO PrestamosCuotas (idPrestamo, numeroCuota, fechaPago, capital, interes, seguro, gastoCierre, moraAcumulada, valorCuota, capitalPagado, interesPagado, seguroPagado, moraPagada, balance, estado)
VALUES (@idPrestamo, @numeroCuota, @fechaPago, @capital, @interes, @seguro, @gastoCierre, 0, @valorCuota, 0, 0, 0, 0, @balance, 'Pendiente')", cn, tx))
                                {
                                    cmdC.Parameters.AddWithValue("@idPrestamo", idPrestamoNuevo);
                                    cmdC.Parameters.AddWithValue("@numeroCuota", c.NumeroCuota);
                                    cmdC.Parameters.AddWithValue("@fechaPago", c.FechaPago.Date);
                                    cmdC.Parameters.AddWithValue("@capital", c.Capital);
                                    cmdC.Parameters.AddWithValue("@interes", c.Interes);
                                    cmdC.Parameters.AddWithValue("@seguro", c.Seguro);
                                    cmdC.Parameters.AddWithValue("@gastoCierre", c.GastoCierre);
                                    cmdC.Parameters.AddWithValue("@valorCuota", c.ValorCuota);
                                    cmdC.Parameters.AddWithValue("@balance", c.Balance);
                                    cmdC.ExecuteNonQuery();
                                }
                            }

                            int idRenovacion;
                            using (var cmdR = new SqlCommand(@"INSERT INTO Renovaciones (idCliente, idPrestamoNuevo, fecha, totalSaldoCancelado, desembolsoFinal, fechaCreacion)
VALUES (@idCliente, @idPrestamoNuevo, @fecha, @totalSaldo, @desembolso, GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
                            {
                                cmdR.Parameters.AddWithValue("@idCliente", _idCliente);
                                cmdR.Parameters.AddWithValue("@idPrestamoNuevo", idPrestamoNuevo);
                                cmdR.Parameters.AddWithValue("@fecha", DateTime.Now);
                                cmdR.Parameters.AddWithValue("@totalSaldo", totalSaldos);
                                cmdR.Parameters.AddWithValue("@desembolso", desembolsoFinal);
                                idRenovacion = Convert.ToInt32(cmdR.ExecuteScalar());
                            }

                            string modalidad = cboModalidad.SelectedItem?.ToString() ?? "Capital pendiente";
                            DateTime fechaCorte = dtpFechaCorte.Value.Date;
                            foreach (DataRow r in _dtPrevios.Rows)
                            {
                                int idpAnt = Convert.ToInt32(r["idPrestamo"]);
                                decimal saldoSel = Convert.ToDecimal(r["saldoSeleccionado"]);
                                AmortizacionService.GenerarMoraPendiente(cn, tx, idpAnt);

                                var detalles = new System.Collections.Generic.List<(int idCuota, decimal mora, decimal interes, decimal seguro, decimal capital)>();
                                decimal totalMora = 0, totalInteres = 0, totalSeguro = 0, totalCapital = 0;

                                if (modalidad == "Capital pendiente")
                                {
                                    using (var cmdSel = new SqlCommand(@"
SELECT idCuota,
       (ISNULL(capital,0) - ISNULL(capitalPagado,0)) AS capPend
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado <> 'Pagada' AND estado <> 'Cancelada'
ORDER BY numeroCuota", cn, tx))
                                    {
                                        cmdSel.Parameters.AddWithValue("@id", idpAnt);
                                        using (var rd = cmdSel.ExecuteReader())
                                        {
                                            while (rd.Read())
                                            {
                                                decimal capPend = Convert.ToDecimal(rd["capPend"]);
                                                if (capPend <= 0) continue;
                                                detalles.Add((Convert.ToInt32(rd["idCuota"]), 0m, 0m, 0m, capPend));
                                                totalCapital += capPend;
                                            }
                                            rd.Close();
                                        }
                                    }
                                    using (var cmdCancel = new SqlCommand(@"
UPDATE PrestamosCuotas SET estado='Cancelada', balance=0
WHERE idPrestamo=@id AND estado <> 'Pagada' AND estado <> 'Cancelada'", cn, tx))
                                    {
                                        cmdCancel.Parameters.AddWithValue("@id", idpAnt);
                                        cmdCancel.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    string whereFecha = modalidad == "Saldo a una fecha" ? " AND fechaPago <= @fc" : "";
                                    using (var cmdSel = new SqlCommand($@"
SELECT idCuota,
       (ISNULL(moraAcumulada,0) - ISNULL(moraPagada,0)) AS moraPend,
       (ISNULL(interes,0) - ISNULL(interesPagado,0)) AS intPend,
       (ISNULL(seguro,0) - ISNULL(seguroPagado,0)) AS segPend,
       (ISNULL(capital,0) - ISNULL(capitalPagado,0)) AS capPend
FROM PrestamosCuotas
WHERE idPrestamo=@id AND estado <> 'Pagada' AND estado <> 'Cancelada'{whereFecha}
ORDER BY numeroCuota", cn, tx))
                                    {
                                        cmdSel.Parameters.AddWithValue("@id", idpAnt);
                                        if (modalidad == "Saldo a una fecha") cmdSel.Parameters.AddWithValue("@fc", fechaCorte);
                                        using (var rd = cmdSel.ExecuteReader())
                                        {
                                            var lista = new System.Collections.Generic.List<(int idCuota, decimal mora, decimal interes, decimal seguro, decimal capital)>();
                                            while (rd.Read())
                                            {
                                                lista.Add((
                                                    Convert.ToInt32(rd["idCuota"]),
                                                    Convert.ToDecimal(rd["moraPend"]),
                                                    Convert.ToDecimal(rd["intPend"]),
                                                    Convert.ToDecimal(rd["segPend"]),
                                                    Convert.ToDecimal(rd["capPend"])
                                                ));
                                            }
                                            rd.Close();
                                            foreach (var it in lista)
                                            {
                                                if (it.mora <= 0 && it.interes <= 0 && it.seguro <= 0 && it.capital <= 0) continue;
                                                detalles.Add(it);
                                                totalMora += it.mora; totalInteres += it.interes; totalSeguro += it.seguro; totalCapital += it.capital;
                                            }
                                        }
                                    }
                                    // Marcar cuotas pendientes como canceladas (liquidación por renovación)
                                    using (var cmdCancel = new SqlCommand($@"
UPDATE PrestamosCuotas SET estado='Cancelada', balance=0
WHERE idPrestamo=@id AND estado <> 'Pagada' AND estado <> 'Cancelada'{whereFecha}", cn, tx))
                                    {
                                        cmdCancel.Parameters.AddWithValue("@id", idpAnt);
                                        if (modalidad == "Saldo a una fecha") cmdCancel.Parameters.AddWithValue("@fc", fechaCorte);
                                        cmdCancel.ExecuteNonQuery();
                                    }
                                }

                                string numRecibo = "RC-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                int idRecibo;
                                using (var cmdRec = new SqlCommand(@"INSERT INTO RecibosIngreso (numeroRecibo, idPrestamo, fecha, tipoPago, montoRecibido, totalMora, totalInteres, totalSeguro, totalCapital, balancePosterior, estado, fechaCreacion)
VALUES (@num, @idp, @fecha, 'Renovación', @monto, @mora, @interes, @seguro, @capital, NULL, 'Activo', GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
                                {
                                    cmdRec.Parameters.AddWithValue("@num", numRecibo);
                                    cmdRec.Parameters.AddWithValue("@idp", idpAnt);
                                    cmdRec.Parameters.AddWithValue("@fecha", DateTime.Now);
                                    cmdRec.Parameters.AddWithValue("@monto", saldoSel);
                                    cmdRec.Parameters.AddWithValue("@mora", totalMora);
                                    cmdRec.Parameters.AddWithValue("@interes", totalInteres);
                                    cmdRec.Parameters.AddWithValue("@seguro", totalSeguro);
                                    cmdRec.Parameters.AddWithValue("@capital", totalCapital);
                                    idRecibo = Convert.ToInt32(cmdRec.ExecuteScalar());
                                }

                                foreach (var d in detalles)
                                {
                                    using (var cmdDetR = new SqlCommand(@"INSERT INTO RecibosIngresoDetalle (idRecibo, idCuota, moraAplicada, interesAplicado, seguroAplicado, capitalAplicado)
VALUES (@idRecibo, @idCuota, @mora, @interes, @seguro, @capital)", cn, tx))
                                    {
                                        cmdDetR.Parameters.AddWithValue("@idRecibo", idRecibo);
                                        cmdDetR.Parameters.AddWithValue("@idCuota", d.idCuota);
                                        cmdDetR.Parameters.AddWithValue("@mora", d.mora);
                                        cmdDetR.Parameters.AddWithValue("@interes", d.interes);
                                        cmdDetR.Parameters.AddWithValue("@seguro", d.seguro);
                                        cmdDetR.Parameters.AddWithValue("@capital", d.capital);
                                        cmdDetR.ExecuteNonQuery();
                                    }
                                }

                                using (var cmdDet = new SqlCommand(@"INSERT INTO RenovacionesDetalle (idRenovacion, idPrestamoAnterior, baseSaldo, montoCancelado, descuento, idRecibo)
VALUES (@idRenovacion, @idPrestamoAnterior, @baseSaldo, @montoCancelado, 0, @idRecibo)", cn, tx))
                                {
                                    cmdDet.Parameters.AddWithValue("@idRenovacion", idRenovacion);
                                    cmdDet.Parameters.AddWithValue("@idPrestamoAnterior", idpAnt);
                                    cmdDet.Parameters.AddWithValue("@baseSaldo", modalidad);
                                    cmdDet.Parameters.AddWithValue("@montoCancelado", saldoSel);
                                    cmdDet.Parameters.AddWithValue("@idRecibo", idRecibo);
                                    cmdDet.ExecuteNonQuery();
                                }

                                using (var cmdUpd = new SqlCommand("UPDATE Prestamo SET estado='Renovado', capitalPendiente=0, fechaModificacion=GETDATE() WHERE idPrestamo=@id", cn, tx))
                                {
                                    cmdUpd.Parameters.AddWithValue("@id", idpAnt);
                                    cmdUpd.ExecuteNonQuery();
                                }
                            }

                            tx.Commit();
                            MessageBox.Show("Renovación guardada correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            _dtPrevios.Clear();
                            txtCliente.Text = "";
                            txtNuevoMonto.Text = "";
                            txtTotalSaldos.Text = "";
                            txtDesembolsoFinal.Text = "";
                            _idCliente = 0;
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
                MessageBox.Show("Error guardando renovación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
