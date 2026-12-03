using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FrmUsuarios : Form
    {
        private class RolItem
        {
            public int IdRol { get; set; }
            public string Nombre { get; set; }
            public override string ToString() => Nombre;
        }

        private class UsuarioItem
        {
            public int IdUsuario { get; set; }
            public string NombreCompleto { get; set; }
            public string Usuario { get; set; }
            public string ClaveHash { get; set; }
            public int IdRol { get; set; }
            public string RolNombre { get; set; }
            public bool Estado { get; set; }
        }

        private readonly List<RolItem> _roles = new List<RolItem>();
        private readonly List<UsuarioItem> _usuarios = new List<UsuarioItem>();
        private UsuarioItem _seleccionado;

        public FrmUsuarios()
        {
            InitializeComponent();
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            CargarRolesDesdeBD();
            CargarUsuariosDesdeBD();
            RefrescarGrilla();
            LimpiarCampos();
        }

        private void CargarRolesDesdeBD()
        {
            _roles.Clear();
            cmbRol.Items.Clear();

            string sql = @"SELECT idRol, ISNULL(nombre, '') AS nombre
                           FROM Roles
                           ORDER BY idRol";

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
                            var rol = new RolItem
                            {
                                IdRol = dr.IsDBNull(0) ? 0 : dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? string.Empty : dr.GetString(1)
                            };
                            _roles.Add(rol);
                            cmbRol.Items.Add(rol);
                        }
                    }
                }

                if (cmbRol.Items.Count > 0)
                    cmbRol.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar roles desde SQL Server: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarUsuariosDesdeBD()
        {
            _usuarios.Clear();

            string sql = @"SELECT u.idUsuario,
                                  ISNULL(u.nombreCompleto, '') AS nombreCompleto,
                                  ISNULL(u.usuario, '') AS usuario,
                                  ISNULL(u.claveHash, '') AS claveHash,
                                  ISNULL(u.idRol, 0) AS idRol,
                                  ISNULL(r.nombre, '') AS rolNombre,
                                  ISNULL(u.estado, 0) AS estado
                           FROM Usuarios u
                           LEFT JOIN Roles r ON u.idRol = r.idRol
                           ORDER BY u.nombreCompleto, u.idUsuario DESC";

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
                            _usuarios.Add(new UsuarioItem
                            {
                                IdUsuario = dr.IsDBNull(0) ? 0 : dr.GetInt32(0),
                                NombreCompleto = dr.IsDBNull(1) ? string.Empty : dr.GetString(1),
                                Usuario = dr.IsDBNull(2) ? string.Empty : dr.GetString(2),
                                ClaveHash = dr.IsDBNull(3) ? string.Empty : dr.GetString(3),
                                IdRol = dr.IsDBNull(4) ? 0 : dr.GetInt32(4),
                                RolNombre = dr.IsDBNull(5) ? string.Empty : dr.GetString(5),
                                Estado = !dr.IsDBNull(6) && dr.GetBoolean(6)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios desde SQL Server: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarGrilla(string filtro = "")
        {
            var consulta = _usuarios.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                consulta = consulta.Where(u =>
                    u.Usuario.ToLower().Contains(f) ||
                    u.NombreCompleto.ToLower().Contains(f) ||
                    u.RolNombre.ToLower().Contains(f));
            }

            dgvUsuarios.Rows.Clear();
            foreach (var u in consulta)
            {
                dgvUsuarios.Rows.Add(
                    u.Usuario,
                    u.NombreCompleto,
                    u.RolNombre,
                    "-",
                    "-",
                    u.Estado ? "Activo" : "Inactivo"
                );
                dgvUsuarios.Rows[dgvUsuarios.Rows.Count - 1].Tag = u;
            }
        }

        private void EstablecerModoEdicion(bool habilitado)
        {
            txtNombreCompleto.Enabled = habilitado;
            txtUsuario.Enabled = habilitado;
            txtContraseña.Enabled = habilitado;
            cmbRol.Enabled = habilitado;
            tglEstado.Enabled = habilitado;

            btnGuardar.Enabled = habilitado;
            btnLimpiar.Enabled = habilitado;
            btnModificar.Enabled = !habilitado && _seleccionado != null;
            btnDesactivar.Enabled = !habilitado && _seleccionado != null;
        }

        private void LimpiarCampos()
        {
            _seleccionado = null;
            txtNombreCompleto.Clear();
            txtUsuario.Clear();
            txtContraseña.Clear();
            if (cmbRol.Items.Count > 0)
                cmbRol.SelectedIndex = 0;
            txtCorreo.Clear();
            txtTelefono.Clear();
            txtObservaciones.Clear();
            tglEstado.Checked = true;
            EstablecerModoEdicion(false);
        }

        private int ObtenerIdRolSeleccionado()
        {
            if (cmbRol.SelectedItem is RolItem rol)
                return rol.IdRol;

            var match = _roles.FirstOrDefault(r =>
                string.Equals(r.Nombre, cmbRol.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            return match?.IdRol ?? 0;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContraseña.Text) ||
                ObtenerIdRolSeleccionado() <= 0)
            {
                MessageBox.Show("Completa los campos obligatorios marcados con * y selecciona un rol válido.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            EstablecerModoEdicion(true);
            txtNombreCompleto.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            int idRol = ObtenerIdRolSeleccionado();

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    if (_seleccionado == null)
                    {
                        string insertSql = @"INSERT INTO Usuarios
                            (nombreCompleto, usuario, claveHash, idRol, estado)
                            VALUES (@nombreCompleto, @usuario, @claveHash, @idRol, @estado)";

                        using (SqlCommand cmd = new SqlCommand(insertSql, conexion))
                        {
                            AgregarParametrosUsuario(cmd, idRol);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string updateSql = @"UPDATE Usuarios SET
                            nombreCompleto = @nombreCompleto,
                            usuario = @usuario,
                            claveHash = @claveHash,
                            idRol = @idRol,
                            estado = @estado
                            WHERE idUsuario = @idUsuario";

                        using (SqlCommand cmd = new SqlCommand(updateSql, conexion))
                        {
                            cmd.Parameters.AddWithValue("@idUsuario", _seleccionado.IdUsuario);
                            AgregarParametrosUsuario(cmd, idRol);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                CargarUsuariosDesdeBD();
                RefrescarGrilla(txtBuscar.Text);
                LimpiarCampos();
                MessageBox.Show("Usuario guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar usuario en SQL Server: " + ex.Message,
                    "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarParametrosUsuario(SqlCommand cmd, int idRol)
        {
            cmd.Parameters.AddWithValue("@nombreCompleto", txtNombreCompleto.Text.Trim());
            cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
            cmd.Parameters.AddWithValue("@claveHash", txtContraseña.Text);
            cmd.Parameters.AddWithValue("@idRol", idRol);
            cmd.Parameters.AddWithValue("@estado", tglEstado.Checked);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (_seleccionado == null) return;
            EstablecerModoEdicion(true);
            txtNombreCompleto.Focus();
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (_seleccionado == null) return;

            bool nuevoEstado = !_seleccionado.Estado;
            string sql = "UPDATE Usuarios SET estado = @estado WHERE idUsuario = @idUsuario";

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    conexion.Open();
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@idUsuario", _seleccionado.IdUsuario);
                    cmd.ExecuteNonQuery();
                }

                CargarUsuariosDesdeBD();
                RefrescarGrilla(txtBuscar.Text);
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar estado del usuario: " + ex.Message,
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
            MessageBox.Show($"Total de usuarios en vista: {dgvUsuarios.Rows.Count}",
                "Reporte de Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvUsuarios.Rows[e.RowIndex].Tag is UsuarioItem item)
            {
                _seleccionado = item;
                txtNombreCompleto.Text = item.NombreCompleto;
                txtUsuario.Text = item.Usuario;
                txtContraseña.Text = item.ClaveHash;
                tglEstado.Checked = item.Estado;

                var rolMatch = cmbRol.Items.Cast<RolItem>()
                    .FirstOrDefault(r => r.IdRol == item.IdRol);
                if (rolMatch != null)
                    cmbRol.SelectedItem = rolMatch;

                EstablecerModoEdicion(false);
            }
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void txtObservaciones_TextChanged(object sender, EventArgs e)
        {
        }
    }
}