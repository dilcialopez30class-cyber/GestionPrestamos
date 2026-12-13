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
            _dtPrevios = new DataTable();
            _dtPrevios.Columns.Add("idPrestamo", typeof(int));
            _dtPrevios.Columns.Add("numeroPrestamo", typeof(string));
            _dtPrevios.Columns.Add("saldoSeleccionado", typeof(decimal));
            dgvPrevios.DataSource = _dtPrevios;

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
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    foreach (DataRow r in _dtPrevios.Rows)
                    {
                        int idp = Convert.ToInt32(r["idPrestamo"]);
                        decimal saldo = RenovacionService.CalcularSaldoPrevio(cn, idp, _idCliente, modalidad, fechaCorte);
                        r["saldoSeleccionado"] = saldo;
                        totalSaldos += saldo;
                    }
                }

                totalSaldos = Math.Round(totalSaldos, 2);
                decimal neto = Math.Round(totalSaldos - descuento, 2);
                if (neto < 0m) neto = 0m;

                txtTotalSaldos.Text = totalSaldos.ToString("N2");
                decimal desembolso = Math.Round(nuevoMonto - neto, 2);
                txtDesembolsoFinal.Text = desembolso.ToString("N2");

                if (nuevoMonto < neto)
                    MessageBox.Show("El monto nuevo es menor que el saldo neto a cancelar. Ajuste el monto o el descuento.",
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
