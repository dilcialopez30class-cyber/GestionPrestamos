using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace GestionPrestamos
{
    /// <summary>
    /// Simulador de amortización. Utiliza AmortizacionService, el mismo código
    /// de cálculo empleado por apertura, recibos y renovaciones.
    /// </summary>
    public partial class FormAmortizacion : Form
    {
        public FormAmortizacion()
        {
            InitializeComponent();
            ConfigurarDiseno();
            this.Load += FormAmortizacion_Load;
            btnCalcular.Click += (s, e) => Calcular();
            btnLimpiar.Click += (s, e) => Limpiar();
            ConfigurarGrid();
        }

        private void ConfigurarDiseno()
        {
            pnlTop.Height = 68;
            pnlTop.BorderRadius = 14;
            pnlParametros.Height = 306;
            pnlParametros.BorderRadius = 12;
            pnlParametros.BorderThickness = 1;
            pnlParametros.BorderColor = UiTheme.Borde;
            pnlParametros.FillColor = UiTheme.Blanco;
            pnlResumen.Height = 52;

            UiFormulario.Organizar(pnlParametros,
                new[]
                {
                    new Control[] { lblMonto, numMonto },
                    new Control[] { lblTasa, numTasa },
                    new Control[] { lblPlazo, numPlazo }
                },
                new[]
                {
                    new Control[] { lblTipoPlazo, cboTipoPlazo },
                    new Control[] { lblTipoAmortizacion, cboTipoAmortizacion },
                    new Control[] { lblApertura, dtpApertura }
                },
                new[]
                {
                    new Control[] { lblSeguro, numSeguro },
                    new Control[] { lblGastoCierre, numGastoCierre },
                    new Control[] { chkSabado },
                    new Control[] { chkDomingo }
                },
                new[]
                {
                    new Control[] { chkSeguroRepartido },
                    new Control[] { chkGastoFinanciado },
                    new Control[] { btnCalcular },
                    new Control[] { btnLimpiar }
                });

            Controls.SetChildIndex(dgvCuotas, 0);
            Controls.SetChildIndex(pnlResumen, 1);
            Controls.SetChildIndex(pnlParametros, 2);
            Controls.SetChildIndex(pnlTop, 3);
        }

        private void FormAmortizacion_Load(object sender, EventArgs e)
        {
            cboTipoPlazo.Items.Clear();
            cboTipoPlazo.Items.Add(new TipoPlazoItem("Diario", 1));
            cboTipoPlazo.Items.Add(new TipoPlazoItem("Semanal", 7));
            cboTipoPlazo.Items.Add(new TipoPlazoItem("Quincenal", 15));
            cboTipoPlazo.Items.Add(new TipoPlazoItem("Mensual", 30));
            cboTipoPlazo.SelectedIndex = 3;

            cboTipoAmortizacion.Items.Clear();
            cboTipoAmortizacion.Items.Add("Saldo insoluto");
            cboTipoAmortizacion.Items.Add("Saldo fijo");
            cboTipoAmortizacion.Items.Add("Saldo absoluto");
            cboTipoAmortizacion.SelectedIndex = 0;

            dtpApertura.Value = DateTime.Today;
            numMonto.Value = 10000m;
            numTasa.Value = 5m;
            numPlazo.Value = 12;
        }

        private sealed class TipoPlazoItem
        {
            public string Nombre { get; private set; }
            public int Dias { get; private set; }

            public TipoPlazoItem(string nombre, int dias)
            {
                Nombre = nombre;
                Dias = dias;
            }

            public override string ToString()
            {
                return Nombre;
            }
        }

        private void ConfigurarGrid()
        {
            dgvCuotas.EnableHeadersVisualStyles = false;
            dgvCuotas.BorderStyle = BorderStyle.None;
            dgvCuotas.BackgroundColor = Color.White;
            dgvCuotas.AllowUserToAddRows = false;
            dgvCuotas.AllowUserToResizeRows = false;
            dgvCuotas.ReadOnly = true;
            dgvCuotas.RowHeadersVisible = false;
            dgvCuotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCuatosSafeHeaders();
        }

        private void dgvCuatosSafeHeaders()
        {
            dgvCuotas.ColumnHeadersHeight = 38;
            dgvCuotas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(17, 110, 79);
            dgvCuotas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCuotas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCuotas.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCuotas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229);
            dgvCuotas.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        }

        private void Calcular()
        {
            try
            {
                if (numMonto.Value <= 0 || numPlazo.Value <= 0)
                {
                    MessageBox.Show("Ingrese un monto y un plazo mayores que cero.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var tipoPlazo = cboTipoPlazo.SelectedItem as TipoPlazoItem;
                if (tipoPlazo == null)
                {
                    MessageBox.Show("Seleccione el tipo de plazo.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime apertura = dtpApertura.Value.Date;
                var parametros = new ParametrosAmortizacion
                {
                    Monto = numMonto.Value,
                    TasaMensual = numTasa.Value,
                    Plazo = Decimal.ToInt32(numPlazo.Value),
                    DiasPeriodo = tipoPlazo.Dias,
                    Tipo = AmortizacionService.ObtenerTipo(Convert.ToString(cboTipoAmortizacion.SelectedItem)),
                    FechaApertura = apertura,
                    FechaPrimerPago = AmortizacionService.CalcularFechaPrimerPago(
                        apertura, tipoPlazo.Dias, chkSabado.Checked, chkDomingo.Checked),
                    IncluyeSabado = chkSabado.Checked,
                    IncluyeDomingo = chkDomingo.Checked,
                    MontoSeguro = numSeguro.Value,
                    SeguroRepartido = chkSeguroRepartido.Checked,
                    GastoCierre = numGastoCierre.Value,
                    GastoCierreFinanciado = chkGastoFinanciado.Checked
                };

                ResultadoAmortizacion resultado = AmortizacionService.Calcular(parametros);

                var tabla = new DataTable();
                tabla.Columns.Add("Cuota", typeof(int));
                tabla.Columns.Add("Fecha de pago", typeof(string));
                tabla.Columns.Add("Capital", typeof(string));
                tabla.Columns.Add("Interés", typeof(string));
                tabla.Columns.Add("Seguro", typeof(string));
                tabla.Columns.Add("Gasto cierre", typeof(string));
                tabla.Columns.Add("Valor cuota", typeof(string));
                tabla.Columns.Add("Balance", typeof(string));

                foreach (var cuota in resultado.Cuotas)
                {
                    tabla.Rows.Add(
                        cuota.NumeroCuota,
                        cuota.FechaPago.ToString("dd/MM/yyyy"),
                        Dinero(cuota.Capital),
                        Dinero(cuota.Interes),
                        Dinero(cuota.Seguro),
                        Dinero(cuota.GastoCierre),
                        Dinero(cuota.ValorCuota),
                        Dinero(cuota.Balance));
                }

                dgvCuotas.DataSource = tabla;
                lblResumen.Text = string.Format(CultureInfo.InvariantCulture,
                    "Desembolso: RD$ {0:N2}     Cuota: RD$ {1:N2}     Intereses: RD$ {2:N2}     Seguro: RD$ {3:N2}     Gasto de cierre: RD$ {4:N2}     Primer pago: {5:dd/MM/yyyy}",
                    resultado.Desembolso, resultado.ValorCuota, resultado.TotalIntereses,
                    resultado.TotalSeguro, resultado.TotalGastoCierre, resultado.FechaPrimerPago);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo calcular la amortización: " + ex.Message,
                    "Amortización", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Dinero(decimal valor)
        {
            return valor.ToString("N2", CultureInfo.InvariantCulture);
        }

        private void Limpiar()
        {
            dgvCuotas.DataSource = null;
            lblResumen.Text = "Complete los datos y presione Calcular.";
            numMonto.Value = 10000m;
            numTasa.Value = 5m;
            numPlazo.Value = 12;
            numSeguro.Value = 0m;
            numGastoCierre.Value = 0m;
            chkSabado.Checked = false;
            chkDomingo.Checked = false;
            chkSeguroRepartido.Checked = false;
            chkGastoFinanciado.Checked = false;
        }
    }
}
