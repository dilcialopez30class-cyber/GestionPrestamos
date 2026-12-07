using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FrmAperturaPrestamo : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        private int _idCliente = 0;
        private ResultadoAmortizacion _resultado = null;

        public FrmAperturaPrestamo()
        {
            InitializeComponent();
            this.Load += FrmAperturaPrestamo_Load;
            btnBuscarCliente.Click += BtnBuscarCliente_Click;
            btnCalcular.Click += BtnCalcular_Click;
            btnGuardar.Click += BtnGuardar_Click;
            dtpFechaApertura.ValueChanged += (s, e) => ActualizarFechaPrimerPago();
        }

        private void FrmAperturaPrestamo_Load(object sender, EventArgs e)
        {
            CargarCombos();
            dtpFechaApertura.Value = DateTime.Today;
            ActualizarFechaPrimerPago();
        }

        private void CargarCombos()
        {
            try
            {
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    // TiposPrestamo
                    using (var da = new SqlDataAdapter("SELECT idTipoPrestamo, nombre FROM TiposPrestamo WHERE ISNULL(estado,1)=1 ORDER BY nombre", cn))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        cboTipoPrestamo.DisplayMember = "nombre";
                        cboTipoPrestamo.ValueMember = "idTipoPrestamo";
                        cboTipoPrestamo.DataSource = dt;
                    }
                    // TiposPlazo (columna idTipoPLAZO)
                    using (var da = new SqlDataAdapter("SELECT idTipoPLAZO, nombre, dias FROM TiposPlazo WHERE ISNULL(estado,1)=1 ORDER BY nombre", cn))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        cboTipoPlazo.DisplayMember = "nombre";
                        cboTipoPlazo.ValueMember = "idTipoPLAZO";
                        cboTipoPlazo.DataSource = dt;
                        cboTipoPlazo.Tag = dt; // guardamos para leer dias
                    }
                    // TiposAmortizacion
                    using (var da = new SqlDataAdapter("SELECT idTipoAmortizacion, nombre FROM TiposAmortizacion WHERE ISNULL(estado,1)=1 ORDER BY nombre", cn))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        cboTipoAmort.DisplayMember = "nombre";
                        cboTipoAmort.ValueMember = "idTipoAmortizacion";
                        cboTipoAmort.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando catálogos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarFechaPrimerPago()
        {
            try
            {
                if (cboTipoPlazo.SelectedItem == null) return;
                var drv = (cboTipoPlazo.SelectedItem as DataRowView);
                int dias = drv != null && drv.Row.Table.Columns.Contains("dias") && drv["dias"] != DBNull.Value ? Convert.ToInt32(drv["dias"]) : 30;
                var f = AmortizacionService.CalcularFechaPrimerPago(dtpFechaApertura.Value.Date, dias, chkSabado.Checked, chkDomingo.Checked);
                dtpFechaPrimerPago.Value = f;
            }
            catch { /* ignore */ }
        }

        private void BtnBuscarCliente_Click(object sender, EventArgs e)
        {
            using (var f = new FrmBuscarCliente())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    _idCliente = f.IdCliente;
                    txtCliente.Text = $"{f.Documento} - {f.NombreCompleto}";
                }
            }
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idCliente <= 0) { MessageBox.Show("Seleccione un cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (cboTipoPrestamo.SelectedValue == null || cboTipoPlazo.SelectedValue == null || cboTipoAmort.SelectedValue == null)
                { MessageBox.Show("Complete los catálogos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                if (!decimal.TryParse(txtMonto.Text.Trim(), out decimal monto) || monto <= 0)
                { MessageBox.Show("Monto inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!int.TryParse(txtPlazo.Text.Trim(), out int plazo) || plazo <= 0)
                { MessageBox.Show("Plazo inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!decimal.TryParse(txtTasa.Text.Trim(), out decimal tasa))
                { MessageBox.Show("Tasa inválida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                decimal.TryParse(txtSeguro.Text.Trim(), out decimal seguro);
                decimal.TryParse(txtGastoCierre.Text.Trim(), out decimal gastoCierre);

                var drvPlazo = cboTipoPlazo.SelectedItem as DataRowView;
                int diasPeriodo = drvPlazo != null && drvPlazo.Row.Table.Columns.Contains("dias") && drvPlazo["dias"] != DBNull.Value ? Convert.ToInt32(drvPlazo["dias"]) : 30;
                string nombreAmort = cboTipoAmort.Text ?? "";
                var tipo = AmortizacionService.ObtenerTipo(nombreAmort);

                var parametros = new ParametrosAmortizacion
                {
                    Monto = monto,
                    TasaMensual = tasa,
                    Plazo = plazo,
                    DiasPeriodo = diasPeriodo,
                    Tipo = tipo,
                    FechaApertura = dtpFechaApertura.Value.Date,
                    FechaPrimerPago = dtpFechaPrimerPago.Value.Date,
                    IncluyeSabado = chkSabado.Checked,
                    IncluyeDomingo = chkDomingo.Checked,
                    MontoSeguro = seguro,
                    SeguroRepartido = false,
                    GastoCierre = gastoCierre,
                    GastoCierreFinanciado = chkGastoFinanciado.Checked
                };

                _resultado = AmortizacionService.Calcular(parametros);
                dgvCuotas.DataSource = null;
                dgvCuotas.DataSource = _resultado.Cuotas;
                MessageBox.Show("Amortización calculada. Revise la tabla y luego presione Guardar.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (_resultado == null || _resultado.Cuotas == null || _resultado.Cuotas.Count == 0)
            {
                MessageBox.Show("Primero calcule la amortización.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            // Generar numeroPrestamo simple
                            string numeroPrestamo = "P-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                            int idTipoPrestamo = Convert.ToInt32(cboTipoPrestamo.SelectedValue);
                            int idTipoPlazo = Convert.ToInt32(cboTipoPlazo.SelectedValue);
                            int idTipoAmort = Convert.ToInt32(cboTipoAmort.SelectedValue);
                            decimal monto = decimal.Parse(txtMonto.Text.Trim());
                            int plazo = int.Parse(txtPlazo.Text.Trim());
                            decimal tasa = decimal.Parse(txtTasa.Text.Trim());
                            decimal seguro = decimal.TryParse(txtSeguro.Text.Trim(), out var s) ? s : 0m;
                            decimal gastoCierre = decimal.TryParse(txtGastoCierre.Text.Trim(), out var g) ? g : 0m;

                            int idPrestamoNuevo;
                            using (var cmd = new SqlCommand(@"
INSERT INTO Prestamo
(numeroPrestamo, idCliente, idTipoPrestamo, monto, plazo, tasaInteres, idTipoPlazo, idTipoAmortizacion,
 incluyeSabado, incluyeDomingo, tipoMora, valorMora, tipoSeguro, montoSeguro, gastoCierre, gastoCierreFinanciado,
 desembolso, fechaApertura, fechaPrimerPago, capitalPendiente, estado, fechaCreacion)
VALUES
(@numeroPrestamo, @idCliente, @idTipoPrestamo, @monto, @plazo, @tasa, @idTipoPlazo, @idTipoAmort,
 @incluyeSabado, @incluyeDomingo, NULL, NULL, NULL, @montoSeguro, @gastoCierre, @gastoFinanciado,
 @desembolso, @fechaApertura, @fechaPrimerPago, @capitalPendiente, 'Activo', GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@numeroPrestamo", numeroPrestamo);
                                cmd.Parameters.AddWithValue("@idCliente", _idCliente);
                                cmd.Parameters.AddWithValue("@idTipoPrestamo", idTipoPrestamo);
                                cmd.Parameters.AddWithValue("@monto", monto);
                                cmd.Parameters.AddWithValue("@plazo", plazo);
                                cmd.Parameters.AddWithValue("@tasa", tasa);
                                cmd.Parameters.AddWithValue("@idTipoPlazo", idTipoPlazo);
                                cmd.Parameters.AddWithValue("@idTipoAmort", idTipoAmort);
                                cmd.Parameters.AddWithValue("@incluyeSabado", chkSabado.Checked);
                                cmd.Parameters.AddWithValue("@incluyeDomingo", chkDomingo.Checked);
                                cmd.Parameters.AddWithValue("@montoSeguro", seguro);
                                cmd.Parameters.AddWithValue("@gastoCierre", gastoCierre);
                                cmd.Parameters.AddWithValue("@gastoFinanciado", chkGastoFinanciado.Checked);
                                cmd.Parameters.AddWithValue("@desembolso", _resultado.Desembolso);
                                cmd.Parameters.AddWithValue("@fechaApertura", dtpFechaApertura.Value.Date);
                                cmd.Parameters.AddWithValue("@fechaPrimerPago", dtpFechaPrimerPago.Value.Date);
                                cmd.Parameters.AddWithValue("@capitalPendiente", monto);
                                idPrestamoNuevo = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            foreach (var c in _resultado.Cuotas)
                            {
                                using (var cmd2 = new SqlCommand(@"
INSERT INTO PrestamosCuotas
(idPrestamo, numeroCuota, fechaPago, capital, interes, seguro, gastoCierre, moraAcumulada, valorCuota,
 capitalPagado, interesPagado, seguroPagado, moraPagada, balance, estado)
VALUES
(@idPrestamo, @numeroCuota, @fechaPago, @capital, @interes, @seguro, @gastoCierre, 0, @valorCuota,
 0, 0, 0, 0, @balance, @estado);", cn, tx))
                                {
                                    cmd2.Parameters.AddWithValue("@idPrestamo", idPrestamoNuevo);
                                    cmd2.Parameters.AddWithValue("@numeroCuota", c.NumeroCuota);
                                    cmd2.Parameters.AddWithValue("@fechaPago", c.FechaPago.Date);
                                    cmd2.Parameters.AddWithValue("@capital", c.Capital);
                                    cmd2.Parameters.AddWithValue("@interes", c.Interes);
                                    cmd2.Parameters.AddWithValue("@seguro", c.Seguro);
                                    cmd2.Parameters.AddWithValue("@gastoCierre", c.GastoCierre);
                                    cmd2.Parameters.AddWithValue("@valorCuota", c.ValorCuota);
                                    cmd2.Parameters.AddWithValue("@balance", c.Balance);
                                    cmd2.Parameters.AddWithValue("@estado", c.Estado ?? "Pendiente");
                                    cmd2.ExecuteNonQuery();
                                }
                            }

                            tx.Commit();
                            MessageBox.Show($"Préstamo guardado. N°: {numeroPrestamo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            _resultado = null;
                            dgvCuotas.DataSource = null;
                            txtCliente.Text = "";
                            _idCliente = 0;
                            txtMonto.Text = "";
                            txtPlazo.Text = "";
                            txtTasa.Text = "";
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
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
