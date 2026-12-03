using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FrmTiposPrestamo : Form
    {
        private class TipoPrestamoItem
        {
            public int IdTipoPrestamo { get; set; }
            public string Nombre { get; set; }
            public string Descripcion { get; set; }
            public bool Estado { get; set; }
        }

        private readonly List<TipoPrestamoItem> _tipos = new List<TipoPrestamoItem>();
        private TipoPrestamoItem _seleccionado;

        public FrmTiposPrestamo()
        {
            InitializeComponent();
        }

        private void FrmTiposPrestamo_Load(object sender, EventArgs e)
        {
            CargarTiposDesdeBD();
            RefrescarGrilla();
            LimpiarCampos();
        }

        private void CargarTiposDesdeBD()
        {
            _tipos.Clear();

            string sql = @"SELECT idTipoPrestamo,
                                  ISNULL(nombre, '') AS nombre,
                                  ISNULL(descripcion, '') AS descripcion,
                                  ISNULL(estado, 0) AS estado
                           FROM TiposPrestamo
                           ORDER BY nombre, idTipoPrestamo DESC";

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    conexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            _tipos.Add(new TipoPrestamoItem
                            {
                                IdTipoPrestamo = dr.IsDBNull(0) ? 0 : dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? string.Empty : dr.GetString(1),
                                Descripcion = dr.IsDBNull(2) ? string.Empty : dr.GetString(2),
                                Estado = !dr.IsDBNull(3) && dr.GetBoolean(3)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos de préstamo desde SQL Server: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarGrilla(string filtro = "")
        {
            var consulta = _tipos.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                consulta = consulta.Where(t =>
                    t.Nombre.ToLower().Contains(f) ||
                    t.Descripcion.ToLower().Contains(f));
            }

            dgvTiposPrestamo.Rows.Clear();
            foreach (var t in consulta)
            {
                dgvTiposPrestamo.Rows.Add(
                    t.Nombre,
                    "-",
                    "-",
                    "-",
                    t.Descripcion,
                    t.Estado ? "Activo" : "Inactivo"
                );
                dgvTiposPrestamo.Rows[dgvTiposPrestamo.Rows.Count - 1].Tag = t;
            }
        }

        private void EstablecerModoEdicion(bool habilitado)
        {
            txtNombreTipo.Enabled = habilitado;
            txtDescripcion.Enabled = habilitado;
            tglEstado.Enabled = habilitado;

            btnGuardar.Enabled = habilitado;
            btnLimpiar.Enabled = habilitado;
            btnModificar.Enabled = !habilitado && _seleccionado != null;
            btnDesactivar.Enabled = !habilitado && _seleccionado != null;
        }

        private void LimpiarCampos()
        {
            _seleccionado = null;
            txtNombreTipo.Clear();
            txtDescripcion.Clear();
            tglEstado.Checked = true;
            EstablecerModoEdicion(false);
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombreTipo.Text))
            {
                MessageBox.Show("Ingresa el nombre del tipo de préstamo.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreTipo.Focus();
                return false;
            }
            return true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            EstablecerModoEdicion(true);
            txtNombreTipo.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    if (_seleccionado == null)
                    {
                        string insertSql = @"INSERT INTO TiposPrestamo
                            (nombre, descripcion, estado)
                            VALUES (@nombre, @descripcion, @estado)";

                        using (SqlCommand cmd = new SqlCommand(insertSql, conexion))
                        {
                            AgregarParametrosTipo(cmd);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string updateSql = @"UPDATE TiposPrestamo SET
                            nombre = @nombre,
                            descripcion = @descripcion,
                            estado = @estado
                            WHERE idTipoPrestamo = @idTipoPrestamo";

                        using (SqlCommand cmd = new SqlCommand(updateSql, conexion))
                        {
                            cmd.Parameters.Add("@idTipoPrestamo", SqlDbType.Int).Value = _seleccionado.IdTipoPrestamo;
                            AgregarParametrosTipo(cmd);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                CargarTiposDesdeBD();
                RefrescarGrilla(txtBuscar.Text);
                LimpiarCampos();
                MessageBox.Show("Tipo de préstamo guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar tipo de préstamo en SQL Server: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarParametrosTipo(SqlCommand cmd)
        {
            cmd.Parameters.Add("@nombre", SqlDbType.NVarChar, 100).Value = txtNombreTipo.Text.Trim();
            cmd.Parameters.Add("@descripcion", SqlDbType.NVarChar, 250).Value =
                string.IsNullOrWhiteSpace(txtDescripcion.Text) ? (object)DBNull.Value : txtDescripcion.Text.Trim();
            cmd.Parameters.Add("@estado", SqlDbType.Bit).Value = tglEstado.Checked;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (_seleccionado == null) return;
            EstablecerModoEdicion(true);
            txtNombreTipo.Focus();
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (_seleccionado == null) return;

            bool nuevoEstado = !_seleccionado.Estado;
            string sql = "UPDATE TiposPrestamo SET estado = @estado WHERE idTipoPrestamo = @idTipoPrestamo";

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    conexion.Open();
                    cmd.Parameters.Add("@estado", SqlDbType.Bit).Value = nuevoEstado;
                    cmd.Parameters.Add("@idTipoPrestamo", SqlDbType.Int).Value = _seleccionado.IdTipoPrestamo;
                    cmd.ExecuteNonQuery();
                }

                CargarTiposDesdeBD();
                RefrescarGrilla(txtBuscar.Text);
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar estado en SQL Server: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            RefrescarGrilla(txtBuscar.Text);
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            RefrescarGrilla(txtBuscar.Text);
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Total de tipos de préstamo en vista: {dgvTiposPrestamo.Rows.Count}",
                "Reporte de Tipos de Préstamo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvTiposPrestamo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvTiposPrestamo.Rows[e.RowIndex].Tag is TipoPrestamoItem item)
            {
                _seleccionado = item;
                txtNombreTipo.Text = item.Nombre;
                txtDescripcion.Text = item.Descripcion;
                tglEstado.Checked = item.Estado;
                EstablecerModoEdicion(false);
            }
        }

        private void txtNombreTipo_TextChanged(object sender, EventArgs e)
        {
        }
    }
}