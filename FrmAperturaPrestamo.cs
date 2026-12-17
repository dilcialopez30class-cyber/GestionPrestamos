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
            ConfigurarDiseno();
            this.Load += FrmAperturaPrestamo_Load;
            btnBuscarCliente.Click += BtnBuscarCliente_Click;
            btnCalcular.Click += BtnCalcular_Click;
            btnGuardar.Click += BtnGuardar_Click;
            dtpFechaApertura.ValueChanged += (s, e) => ActualizarFechaPrimerPago();
        }

        private void ConfigurarDiseno()
        {
            pnlTop.Name = "pnlTop";
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 68;
            pnlTop.BorderRadius = 14;

            grpCliente.Dock = DockStyle.Top;
            grpCliente.Height = 108;
            grpDatos.Dock = DockStyle.Top;
            grpDatos.Height = 340;
            dgvCuotas.Dock = DockStyle.Fill;

            UiFormulario.Organizar(grpCliente,
                new[]
                {
                    new Control[] { lblCliente, txtCliente },
                    new Control[] { btnBuscarCliente }
                });

            UiFormulario.Organizar(grpDatos,
                new[]
                {
                    new Control[] { lblTipoPrestamo, cboTipoPrestamo },
                    new Control[] { lblTipoPlazo, cboTipoPlazo },
                    new Control[] { lblTipoAmort, cboTipoAmort }
                },
                new[]
                {
                    new Control[] { lblMonto, txtMonto },
                    new Control[] { lblPlazo, txtPlazo },
                    new Control[] { lblTasa, txtTasa },
                    new Control[] { lblFechaApertura, dtpFechaApertura }
                },
                new[]
                {
                    new Control[] { lblFechaPrimerPago, dtpFechaPrimerPago },
                    new Control[] { lblSeguro, txtSeguro },
                    new Control[] { lblGastoCierre, txtGastoCierre },
                    new Control[] { chkGastoFinanciado }
                },
                new[]
                {
                    new Control[] { lblTipoMora, cboTipoMora },
                    new Control[] { lblValorMora, txtValorMora },
                    new Control[] { lblTipoSeguro, cboTipoSeguro },
                    new Control[] { chkSeguroRepartido }
                },
                new[]
                {
                    new Control[] { chkSabado },
                    new Control[] { chkDomingo },
                    new Control[] { btnCalcular },
                    new Control[] { btnGuardar }
                });

            Controls.SetChildIndex(dgvCuotas, 0);
            Controls.SetChildIndex(grpDatos, 1);
            Controls.SetChildIndex(grpCliente, 2);
            Controls.SetChildIndex(pnlTop, 3);
        }

        private void FrmAperturaPrestamo_Load(object sender, EventArgs e)
        {
            CargarCombos();
            if (cboTipoMora.Items.Count > 0 && cboTipoMora.SelectedIndex < 0) cboTipoMora.SelectedIndex = 0;
            if (cboTipoSeguro.Items.Count > 0 && cboTipoSeguro.SelectedIndex < 0) cboTipoSeguro.SelectedIndex = 0;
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
                    SeguroRepartido = chkSeguroRepartido.Checked,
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
                if (_idCliente <= 0)
                {
                    MessageBox.Show("Seleccione un cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Se reconstruye el cronograma con los valores actuales de la
                // pantalla, de modo que la cabecera guardada y las cuotas siempre
                // coincidan (evita guardar un cálculo viejo tras editar campos).
                if (!decimal.TryParse(txtMonto.Text.Trim(), out decimal monto) || monto <= 0) { MessageBox.Show("Monto inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!int.TryParse(txtPlazo.Text.Trim(), out int plazo) || plazo <= 0) { MessageBox.Show("Plazo inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!decimal.TryParse(txtTasa.Text.Trim(), out decimal tasa)) { MessageBox.Show("Tasa inválida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                decimal.TryParse(txtSeguro.Text.Trim(), out decimal seguro);
                decimal.TryParse(txtGastoCierre.Text.Trim(), out decimal gastoCierre);
                decimal.TryParse(txtValorMora.Text.Trim(), out decimal valorMora);

                var drvPlazo = cboTipoPlazo.SelectedItem as DataRowView;
                int diasPeriodo = drvPlazo != null && drvPlazo.Row.Table.Columns.Contains("dias") && drvPlazo["dias"] != DBNull.Value
                    ? Convert.ToInt32(drvPlazo["dias"]) : 30;

                int idTipoPrestamo = Convert.ToInt32(cboTipoPrestamo.SelectedValue);
                int idTipoPlazo = Convert.ToInt32(cboTipoPlazo.SelectedValue);
                int idTipoAmort = Convert.ToInt32(cboTipoAmort.SelectedValue);
                var tipo = AmortizacionService.ObtenerTipo(cboTipoAmort.Text ?? "");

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
                    SeguroRepartido = chkSeguroRepartido.Checked,
                    GastoCierre = gastoCierre,
                    GastoCierreFinanciado = chkGastoFinanciado.Checked
                };
                var res = AmortizacionService.Calcular(parametros);

                var input = new PrestamoInput
                {
                    IdCliente = _idCliente,
                    IdTipoPrestamo = idTipoPrestamo,
                    IdTipoPlazo = idTipoPlazo,
                    IdTipoAmortizacion = idTipoAmort,
                    Plazo = plazo,
                    DiasPeriodo = diasPeriodo,
                    Monto = monto,
                    TasaMensual = tasa,
                    MontoSeguro = seguro,
                    GastoCierre = gastoCierre,
                    ValorMora = valorMora,
                    TipoMora = cboTipoMora.SelectedItem != null ? cboTipoMora.SelectedItem.ToString() : null,
                    TipoSeguro = cboTipoSeguro.SelectedItem != null ? cboTipoSeguro.SelectedItem.ToString() : null,
                    IncluyeSabado = chkSabado.Checked,
                    IncluyeDomingo = chkDomingo.Checked,
                    GastoCierreFinanciado = chkGastoFinanciado.Checked,
                    SeguroRepartido = chkSeguroRepartido.Checked,
                    FechaApertura = dtpFechaApertura.Value.Date,
                    FechaPrimerPago = dtpFechaPrimerPago.Value.Date,
                    IdUsuario = Sesion.IdUsuarioActual
                };

                int idPrestamoNuevo;
                string numeroPrestamo = "P-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            input.NumeroPrestamo = numeroPrestamo;
                            idPrestamoNuevo = PrestamoService.CrearPrestamo(cn, tx, input, res);
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show($"Préstamo guardado. N°: {numeroPrestamo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _resultado = null;
                dgvCuotas.DataSource = null;
                txtCliente.Text = "";
                _idCliente = 0;
                txtMonto.Text = "";
                txtPlazo.Text = "";
                txtTasa.Text = "";
                txtSeguro.Text = "0";
                txtGastoCierre.Text = "0";
                txtValorMora.Text = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
