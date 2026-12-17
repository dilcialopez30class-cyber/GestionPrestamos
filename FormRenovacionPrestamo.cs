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
        private readonly DataTable _dtPrevios;

        public FormRenovacionPrestamo()
        {
            InitializeComponent();
            ConfigurarDiseno();
            _dtPrevios = new DataTable();
            _dtPrevios.Columns.Add("idPrestamo", typeof(int));
            _dtPrevios.Columns.Add("numeroPrestamo", typeof(string));
            _dtPrevios.Columns.Add("saldoSeleccionado", typeof(decimal));
            dgvPrevios.DataSource = _dtPrevios;
            ConfigurarColumnasPrevios();

            this.Load += (s, e) =>
            {
                cboModalidad.SelectedIndex = 0;
                dtpFechaCorte.Value = DateTime.Today;
                txtDescuento.Text = "0";
            };
            btnBuscarCliente.Click += BtnBuscarCliente_Click;
            btnAgregarPrestamo.Click += BtnAgregarPrestamo_Click;
            btnCalcular.Click += BtnCalcular_Click;
            btnGuardarRenovacion.Click += BtnGuardarRenovacion_Click;
        }

        private void ConfigurarDiseno()
        {
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 68;
            pnlTop.BorderRadius = 14;
            grpCliente.Dock = DockStyle.Top;
            grpCliente.Height = 108;
            grpPrevios.Dock = DockStyle.Fill;

            UiFormulario.Organizar(grpCliente,
                new[]
                {
                    new Control[] { lblCliente, txtCliente },
                    new Control[] { btnBuscarCliente }
                });

            var accionesPrevios = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = System.Drawing.Color.White,
                Padding = new System.Windows.Forms.Padding(8)
            };
            btnAgregarPrestamo.Dock = DockStyle.Right;
            btnAgregarPrestamo.Width = 180;
            btnAgregarPrestamo.Height = 38;
            accionesPrevios.Controls.Add(btnAgregarPrestamo);
            dgvPrevios.Dock = DockStyle.Fill;
            grpPrevios.Controls.Add(accionesPrevios);
            grpPrevios.Controls.SetChildIndex(dgvPrevios, 0);
            grpPrevios.Controls.SetChildIndex(accionesPrevios, 1);

            var grpCalculo = new UiCardPanel
            {
                Text = "Cálculo de la renovación",
                Dock = DockStyle.Bottom,
                Height = 216,
                BackColor = System.Drawing.Color.White,
                ForeColor = UiTheme.VerdeOscuro,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold)
            };
            Controls.Add(grpCalculo);

            UiFormulario.Organizar(grpCalculo,
                new[]
                {
                    new Control[] { lblModalidad, cboModalidad },
                    new Control[] { lblFechaCorte, dtpFechaCorte },
                    new Control[] { lblTotalSaldos, txtTotalSaldos }
                },
                new[]
                {
                    new Control[] { lblNuevoMonto, txtNuevoMonto },
                    new Control[] { lblDescuento, txtDescuento },
                    new Control[] { lblDesembolsoFinal, txtDesembolsoFinal }
                },
                new[]
                {
                    new Control[0],
                    new Control[] { btnCalcular },
                    new Control[] { btnGuardarRenovacion }
                });

            Controls.SetChildIndex(grpPrevios, 0);
            Controls.SetChildIndex(grpCalculo, 1);
            Controls.SetChildIndex(grpCliente, 2);
            Controls.SetChildIndex(pnlTop, 3);
        }

        private void ConfigurarColumnasPrevios()
        {
            dgvPrevios.AutoGenerateColumns = true;
            if (dgvPrevios.Columns.Contains("idPrestamo"))
            {
                dgvPrevios.Columns["idPrestamo"].HeaderText = "ID";
                dgvPrevios.Columns["idPrestamo"].FillWeight = 25F;
            }
            if (dgvPrevios.Columns.Contains("numeroPrestamo"))
            {
                dgvPrevios.Columns["numeroPrestamo"].HeaderText = "N° Préstamo";
                dgvPrevios.Columns["numeroPrestamo"].FillWeight = 50F;
            }
            if (dgvPrevios.Columns.Contains("saldoSeleccionado"))
            {
                dgvPrevios.Columns["saldoSeleccionado"].HeaderText = "Saldo seleccionado";
                dgvPrevios.Columns["saldoSeleccionado"].FillWeight = 60F;
                dgvPrevios.Columns["saldoSeleccionado"].DefaultCellStyle.Format = "N2";
            }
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
                    txtTotalSaldos.Text = "";
                    txtDesembolsoFinal.Text = "";
                }
            }
        }

        private void BtnAgregarPrestamo_Click(object sender, EventArgs e)
        {
            if (_idCliente <= 0)
            {
                MessageBox.Show("Seleccione un cliente primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_dtPrevios.Rows.Count >= 3)
            {
                MessageBox.Show("Máximo 3 préstamos anteriores.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var f = new FormBuscarPrestamoSimple())
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                foreach (DataRow r in _dtPrevios.Rows)
                {
                    if (Convert.ToInt32(r["idPrestamo"]) == f.IdPrestamo)
                    {
                        MessageBox.Show("Ese préstamo ya fue agregado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // La búsqueda lista préstamos de todos los clientes: se valida
                // aquí que el préstamo pertenezca al cliente de la renovación.
                try
                {
                    using (var cn = new SqlConnection(_cs))
                    using (var cmd = new SqlCommand("SELECT idCliente, ISNULL(estado,'') AS estado FROM Prestamo WHERE idPrestamo=@id", cn))
                    {
                        cn.Open();
                        cmd.Parameters.AddWithValue("@id", f.IdPrestamo);
                        using (var rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read())
                            {
                                MessageBox.Show("El préstamo no existe.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            if (Convert.ToInt32(rd["idCliente"]) != _idCliente)
                            {
                                MessageBox.Show("El préstamo seleccionado pertenece a otro cliente. Solo se pueden renovar préstamos del mismo cliente.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            string estado = Convert.ToString(rd["estado"]);
                            if (estado == "Renovado" || estado == "Cancelado" || estado == "Saldado")
                            {
                                MessageBox.Show("El préstamo está cerrado (" + estado + ") y no se puede renovar.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo validar el préstamo: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _dtPrevios.Rows.Add(f.IdPrestamo, f.NumeroPrestamo, 0m);
                txtTotalSaldos.Text = "";
                txtDesembolsoFinal.Text = "";
            }
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            if (_dtPrevios.Rows.Count == 0)
            {
                MessageBox.Show("Agregue al menos un préstamo anterior.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtNuevoMonto.Text.Trim(), out decimal nuevoMonto) || nuevoMonto <= 0)
            {
                MessageBox.Show("Monto nuevo inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtDescuento.Text.Trim(), out decimal descuento) || descuento < 0)
            {
                MessageBox.Show("Descuento inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string modalidad = cboModalidad.SelectedItem?.ToString() ?? "Capital pendiente";
            DateTime fechaCorte = dtpFechaCorte.Value.Date;

            try
            {
                decimal totalSaldos = 0m;
                decimal gastoNoFinanciado = 0m;
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    bool primero = true;
                    foreach (DataRow r in _dtPrevios.Rows)
                    {
                        int idp = Convert.ToInt32(r["idPrestamo"]);
                        decimal saldo = RenovacionService.CalcularSaldoPrevio(cn, idp, _idCliente, modalidad, fechaCorte);
                        r["saldoSeleccionado"] = saldo;
                        totalSaldos += saldo;
                        if (primero)
                        {
                            gastoNoFinanciado = RenovacionService.ObtenerGastoNoFinanciado(cn, idp);
                            primero = false;
                        }
                    }
                }

                totalSaldos = AmortizacionService.Redondear(totalSaldos);
                decimal neto = AmortizacionService.Redondear(totalSaldos - descuento);
                if (neto < 0m) neto = 0m;

                txtTotalSaldos.Text = totalSaldos.ToString("N2");
                decimal desembolso = AmortizacionService.Redondear(nuevoMonto - neto - gastoNoFinanciado);
                txtDesembolsoFinal.Text = desembolso.ToString("N2");

                if (nuevoMonto < totalSaldos + gastoNoFinanciado)
                    MessageBox.Show("El monto nuevo debe cubrir el saldo bruto seleccionado y el gasto no financiado. Ajuste el monto o el descuento.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Saldos calculados. Desembolso final: " + desembolso.ToString("N2"),
                        "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculando saldos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardarRenovacion_Click(object sender, EventArgs e)
        {
            if (_idCliente <= 0 || _dtPrevios.Rows.Count == 0)
            {
                MessageBox.Show("Complete cliente y préstamos anteriores.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtNuevoMonto.Text.Trim(), out decimal nuevoMonto) || nuevoMonto <= 0)
            {
                MessageBox.Show("Monto nuevo inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtDescuento.Text.Trim(), out decimal descuento) || descuento < 0)
            {
                MessageBox.Show("Descuento inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string modalidad = cboModalidad.SelectedItem?.ToString() ?? "Capital pendiente";
            DateTime fechaCorte = dtpFechaCorte.Value.Date;
            var ids = new System.Collections.Generic.List<int>();
            foreach (DataRow r in _dtPrevios.Rows)
                ids.Add(Convert.ToInt32(r["idPrestamo"]));

            try
            {
                RenovacionResultado resultado;
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            resultado = RenovacionService.Renovar(cn, tx, _idCliente, ids,
                                nuevoMonto, descuento, modalidad, fechaCorte, Sesion.IdUsuarioActual);
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "Renovación guardada correctamente.\n" +
                    "Nuevo préstamo: " + resultado.IdPrestamoNuevo + "\n" +
                    "Saldo cancelado: " + resultado.TotalCancelado.ToString("N2") + "\n" +
                    "Desembolso final: " + resultado.DesembolsoFinal.ToString("N2"),
                    "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _dtPrevios.Clear();
                txtCliente.Text = "";
                txtNuevoMonto.Text = "";
                txtDescuento.Text = "0";
                txtTotalSaldos.Text = "";
                txtDesembolsoFinal.Text = "";
                _idCliente = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error guardando renovación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
