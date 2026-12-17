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
            ConfigurarDiseno();
            this.Load += (s, e) =>
            {
                cboTipoPago.SelectedIndex = 0;
                cboModoAbono.SelectedIndex = 0;
                dtpFecha.Value = DateTime.Today;
            };
            btnBuscarPrestamo.Click += BtnBuscarPrestamo_Click;
            btnAplicar.Click += BtnAplicar_Click;
        }

        private void ConfigurarDiseno()
        {
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 68;
            pnlTop.BorderRadius = 14;
            grpPrestamo.Dock = DockStyle.Top;
            grpPrestamo.Height = 108;
            grpPago.Dock = DockStyle.Top;
            grpPago.Height = 160;
            dgvCuotas.Dock = DockStyle.Fill;

            UiFormulario.Organizar(grpPrestamo,
                new[]
                {
                    new Control[] { lblPrestamo, txtPrestamo },
                    new Control[] { lblClienteInfo },
                    new Control[] { btnBuscarPrestamo }
                });

            UiFormulario.Organizar(grpPago,
                new[]
                {
                    new Control[] { lblTipoPago, cboTipoPago },
                    new Control[] { lblModoAbono, cboModoAbono },
                    new Control[] { lblMonto, txtMonto },
                    new Control[] { lblFecha, dtpFecha }
                },
                new[]
                {
                    new Control[0],
                    new Control[0],
                    new Control[0],
                    new Control[] { btnAplicar }
                });

            Controls.SetChildIndex(dgvCuotas, 0);
            Controls.SetChildIndex(grpPago, 1);
            Controls.SetChildIndex(grpPrestamo, 2);
            Controls.SetChildIndex(pnlTop, 3);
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
                    // Solo lectura: la mora NUNCA se genera al abrir o consultar.
                    using (var da = new SqlDataAdapter(@"
SELECT idCuota, numeroCuota, fechaPago, capital, interes, seguro, gastoCierre, moraAcumulada, valorCuota,
       capitalPagado, interesPagado, seguroPagado, moraPagada, gastoCierrePagado,
       ROUND((ISNULL(capital,0)-ISNULL(capitalPagado,0))
           + (ISNULL(interes,0)-ISNULL(interesPagado,0))
           + (ISNULL(seguro,0)-ISNULL(seguroPagado,0))
           + (ISNULL(gastoCierre,0)-ISNULL(gastoCierrePagado,0))
            + (ISNULL(moraAcumulada,0)-ISNULL(moraPagada,0)), 2) AS balance,
       CASE
           WHEN estado = 'Cancelada' THEN 'Cancelada'
           WHEN (ISNULL(capital,0)-ISNULL(capitalPagado,0))
              + (ISNULL(interes,0)-ISNULL(interesPagado,0))
              + (ISNULL(seguro,0)-ISNULL(seguroPagado,0))
              + (ISNULL(gastoCierre,0)-ISNULL(gastoCierrePagado,0))
               + (ISNULL(moraAcumulada,0)-ISNULL(moraPagada,0)) <= 0.005 THEN 'Pagada'
           WHEN fechaPago < CAST(GETDATE() AS DATE) THEN 'Vencida'
           WHEN ISNULL(capitalPagado,0)+ISNULL(interesPagado,0)+ISNULL(seguroPagado,0)+ISNULL(moraPagada,0) > 0 THEN 'Parcial'
           ELSE 'Pendiente'
       END AS estado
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
                int idRecibo;
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            decimal balancePosterior;
                            if (tipo == "Solo mora")
                            {
                                idRecibo = FinanzasService.AplicarSoloMora(cn, tx, _idPrestamo,
                                    dtpFecha.Value.Date, monto, Sesion.IdUsuarioActual, out balancePosterior);
                            }
                            else if (tipo == "Abono a capital")
                            {
                                string modo = cboModoAbono.SelectedItem?.ToString() ?? "Reducir cuota";
                                idRecibo = FinanzasService.AplicarAbonoCapital(cn, tx, _idPrestamo,
                                    dtpFecha.Value.Date, monto, Sesion.IdUsuarioActual, modo, out balancePosterior);
                            }
                            else
                            {
                                idRecibo = FinanzasService.AplicarPagoNormal(cn, tx, _idPrestamo,
                                    dtpFecha.Value.Date, monto, Sesion.IdUsuarioActual, out balancePosterior);
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Operación aplicada correctamente. Recibo N° " + idRecibo +
                    ".\nPuede imprimirlo o enviarlo desde Consultas > Recibos.",
                    "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarCuotas();
                txtMonto.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al aplicar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
