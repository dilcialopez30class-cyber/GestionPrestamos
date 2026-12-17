using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FrmUsuarios : Form
    {
        private readonly string _connectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;";

        private readonly Color _verde = Color.FromArgb(17, 110, 79);
        private readonly Color _rojo = Color.FromArgb(185, 28, 28);

        private const int IteracionesHash = 100000;

        private int _id = 0;            // 0 = usuario nuevo
        private bool _editando = false;

        public FrmUsuarios()
        {
            InitializeComponent();
            EstilizarGrid();
            EnlazarEventos();
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            cmbRol.Items.Clear();
            cmbRol.Items.AddRange(new object[] { "Administrador", "Empleado", "Usuario" });
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new object[] { "Activo", "Inactivo" });
            CargarLista();
            Nuevo();
        }

        private void EnlazarEventos()
        {
            this.Load += FrmUsuarios_Load;

            btnNuevo.Click += (s, e) => Nuevo();
            btnGuardar.Click += (s, e) => Guardar();
            btnModificar.Click += (s, e) => Modificar();
            btnEliminar.Click += (s, e) => Inactivar();
            btnCerrar.Click += (s, e) => this.Close();

            dgvLista.CellClick += DgvLista_CellClick;
            dgvLista.CellFormatting += DgvLista_CellFormatting;
            dgvLista.DataBindingComplete += (s, e) => ConfigurarColumnas();
            cmbEstado.SelectedIndexChanged += (s, e) => ActualizarIconoEstado();
        }

        // ====================== CONTRASEÑAS (PBKDF2 con sal) ======================
        // Formato guardado en contraseñaHash:  PBKDF2$iteraciones$sal$hash  (Base64)
        public static string HashContrasena(string contrasena)
        {
            byte[] sal = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(sal);

            using (var kdf = new Rfc2898DeriveBytes(contrasena, sal, IteracionesHash))
            {
                byte[] hash = kdf.GetBytes(32);
                return "PBKDF2$" + IteracionesHash + "$" + Convert.ToBase64String(sal) + "$" + Convert.ToBase64String(hash);
            }
        }

        // Úsalo en el login: VerificarContrasena(textoEscrito, contraseñaHash leído de la BD)
        public static bool VerificarContrasena(string contrasena, string almacenado)
        {
            if (string.IsNullOrEmpty(contrasena) || string.IsNullOrEmpty(almacenado)) return false;

            string[] p = almacenado.Split('$');
            int iteraciones;
            if (p.Length != 4 || p[0] != "PBKDF2" || !int.TryParse(p[1], out iteraciones)) return false;

            byte[] sal = Convert.FromBase64String(p[2]);
            byte[] esperado = Convert.FromBase64String(p[3]);

            using (var kdf = new Rfc2898DeriveBytes(contrasena, sal, iteraciones))
            {
                byte[] calculado = kdf.GetBytes(esperado.Length);
                int diferencia = 0;
                for (int i = 0; i < esperado.Length; i++)
                    diferencia |= esperado[i] ^ calculado[i];
                return diferencia == 0;
            }
        }

        // ====================== ESTILO ======================
        private void EstilizarGrid()
        {
            var g = dgvLista;
            g.EnableHeadersVisualStyles = false;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(226, 232, 240);
            g.AllowUserToResizeRows = false;
            g.AllowUserToAddRows = false;
            g.RowTemplate.Height = 34;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(167, 243, 208);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        }

        private void ConfigurarColumnas()
        {
            foreach (DataGridViewColumn c in dgvLista.Columns)
            {
                switch (c.Name)
                {
                    case "Id": c.HeaderText = "ID"; c.FillWeight = 25; break;
                    case "nombres": c.HeaderText = "Nombre"; break;
                    case "apellidos": c.HeaderText = "Apellido"; break;
                    case "nombreUsuario": c.HeaderText = "Usuario"; break;
                    case "rol": c.HeaderText = "Rol"; break;
                    case "Estado": c.HeaderText = "Estado"; c.FillWeight = 50; break;
                    case "fechaCreacion":
                        c.HeaderText = "Fecha Creación";
                        c.DefaultCellStyle.Format = "dd/MM/yyyy";
                        break;
                }
            }
        }

        private void DgvLista_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvLista.Columns[e.ColumnIndex].Name != "Estado") return;
            bool activo = Convert.ToString(e.Value) == "Activo";
            e.CellStyle.ForeColor = activo ? _verde : _rojo;
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void ActualizarIconoEstado()
        {
            bool activo = cmbEstado.SelectedIndex <= 0;
            lblEstadoIcono.Text = activo ? "✔" : "✖";
            lblEstadoIcono.ForeColor = activo ? _verde : _rojo;
        }

        // ====================== DATOS ======================
        private void CargarLista()
        {
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var da = new SqlDataAdapter(@"
                    SELECT idUsuario AS Id, nombres, apellidos, nombreUsuario, rol,
                           CASE WHEN estado = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado,
                           fechaCreacion
                    FROM Usuarios
                    ORDER BY idUsuario", cn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvLista.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando los usuarios: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvLista_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarDesdeFila(dgvLista.Rows[e.RowIndex]);
            EstadoConsulta();
        }

        private void CargarDesdeFila(DataGridViewRow r)
        {
            _id = Convert.ToInt32(r.Cells["Id"].Value);
            txtNombres.Text = Convert.ToString(r.Cells["nombres"].Value);
            txtApellidos.Text = Convert.ToString(r.Cells["apellidos"].Value);
            txtNombreUsuario.Text = Convert.ToString(r.Cells["nombreUsuario"].Value);

            string rol = Convert.ToString(r.Cells["rol"].Value);
            int pos = cmbRol.Items.IndexOf(rol);
            if (pos < 0 && !string.IsNullOrWhiteSpace(rol))
            {
                cmbRol.Items.Add(rol);   // rol que no estaba en la lista base
                pos = cmbRol.Items.Count - 1;
            }
            cmbRol.SelectedIndex = pos;

            cmbEstado.SelectedIndex = Convert.ToString(r.Cells["Estado"].Value) == "Activo" ? 0 : 1;
            txtContrasena.Clear();
            txtConfirmar.Clear();
        }

        private void SeleccionarFila(int id)
        {
            foreach (DataGridViewRow r in dgvLista.Rows)
            {
                if (Convert.ToInt32(r.Cells["Id"].Value) != id) continue;
                dgvLista.ClearSelection();
                r.Selected = true;
                dgvLista.CurrentCell = r.Cells[1];
                CargarDesdeFila(r);
                return;
            }
        }

        // ====================== MODOS ======================
        private void Habilitar(bool habilitar)
        {
            _editando = habilitar;
            foreach (Control c in new Control[] { txtNombres, txtApellidos, txtNombreUsuario, cmbRol, cmbEstado, txtContrasena, txtConfirmar })
                c.Enabled = habilitar;
        }

        private void EstadoConsulta()
        {
            Habilitar(false);
            btnGuardar.Enabled = false;
            btnModificar.Enabled = _id > 0;
            btnEliminar.Enabled = _id > 0 && cmbEstado.SelectedIndex == 0;
        }

        private void Nuevo()
        {
            _id = 0;
            txtNombres.Clear();
            txtApellidos.Clear();
            txtNombreUsuario.Clear();
            txtContrasena.Clear();
            txtConfirmar.Clear();
            cmbRol.SelectedIndex = -1;
            cmbEstado.SelectedIndex = 0;
            dgvLista.ClearSelection();
            Habilitar(true);
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombres.Focus();
        }

        private void Modificar()
        {
            if (_id <= 0)
            {
                MessageBox.Show("Seleccione un usuario de la lista para modificar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Habilitar(true);
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombres.Focus();
        }

        // ====================== GUARDAR / INACTIVAR ======================
        private bool Aviso(string mensaje, Control foco)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (foco != null) foco.Focus();
            return false;
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text))
                return Aviso("Ingrese los nombres del usuario.", txtNombres);
            if (txtNombres.Text.Trim().Length > 80)
                return Aviso("Los nombres no pueden exceder 80 caracteres.", txtNombres);

            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
                return Aviso("Ingrese los apellidos del usuario.", txtApellidos);
            if (txtApellidos.Text.Trim().Length > 80)
                return Aviso("Los apellidos no pueden exceder 80 caracteres.", txtApellidos);

            string usuario = txtNombreUsuario.Text.Trim();
            if (usuario.Length == 0)
                return Aviso("Ingrese el nombre de usuario.", txtNombreUsuario);
            if (usuario.Length > 50)
                return Aviso("El nombre de usuario no puede exceder 50 caracteres.", txtNombreUsuario);
            if (usuario.Contains(" "))
                return Aviso("El nombre de usuario no puede contener espacios.", txtNombreUsuario);

            if (cmbRol.SelectedIndex < 0)
                return Aviso("Seleccione un rol.", cmbRol);

            bool hayClave = txtContrasena.Text.Length > 0 || txtConfirmar.Text.Length > 0;
            if (_id == 0 && !hayClave)
                return Aviso("Ingrese una contraseña para el nuevo usuario.", txtContrasena);

            if (hayClave)
            {
                if (txtContrasena.Text.Length < 6)
                    return Aviso("La contraseña debe tener al menos 6 caracteres.", txtContrasena);
                if (txtContrasena.Text != txtConfirmar.Text)
                    return Aviso("La contraseña y su confirmación no coinciden.", txtConfirmar);
            }

            return true;
        }

        private void Guardar()
        {
            if (!_editando || !Validar()) return;

            try
            {
                using (var cn = new SqlConnection(_connectionString))
                {
                    cn.Open();

                    using (var chk = new SqlCommand(
                        "SELECT COUNT(1) FROM Usuarios WHERE nombreUsuario = @usuario AND idUsuario <> @id", cn))
                    {
                        chk.Parameters.AddWithValue("@usuario", txtNombreUsuario.Text.Trim());
                        chk.Parameters.AddWithValue("@id", _id);
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Ya existe un usuario con ese nombre de usuario.", "Duplicado",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtNombreUsuario.Focus();
                            return;
                        }
                    }

                    bool esNuevo = _id == 0;
                    bool cambiaClave = txtContrasena.Text.Length > 0;

                    string sql = esNuevo
                        ? @"INSERT INTO Usuarios (nombres, apellidos, nombreUsuario, [contraseñaHash], rol, estado, fechaCreacion)
                            VALUES (@nombres, @apellidos, @usuario, @hash, @rol, @estado, SYSDATETIME());
                            SELECT CAST(SCOPE_IDENTITY() AS int);"
                        : @"UPDATE Usuarios SET nombres = @nombres, apellidos = @apellidos, nombreUsuario = @usuario,
                                   rol = @rol, estado = @estado"
                          + (cambiaClave ? ", [contraseñaHash] = @hash" : "")
                          + " WHERE idUsuario = @id;";

                    using (var cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nombres", txtNombres.Text.Trim());
                        cmd.Parameters.AddWithValue("@apellidos", txtApellidos.Text.Trim());
                        cmd.Parameters.AddWithValue("@usuario", txtNombreUsuario.Text.Trim());
                        cmd.Parameters.AddWithValue("@rol", cmbRol.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@estado", cmbEstado.SelectedIndex == 0);
                        if (esNuevo || cambiaClave)
                            cmd.Parameters.AddWithValue("@hash", HashContrasena(txtContrasena.Text));

                        if (esNuevo)
                            _id = Convert.ToInt32(cmd.ExecuteScalar());
                        else
                        {
                            cmd.Parameters.AddWithValue("@id", _id);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(esNuevo ? "Usuario guardado correctamente." : "Usuario actualizado correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarLista();
                SeleccionarFila(_id);
                EstadoConsulta();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el usuario.\nDetalle: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Los usuarios no se borran: se marcan como inactivos
        private void Inactivar()
        {
            if (_id <= 0)
            {
                MessageBox.Show("Seleccione un usuario de la lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Desea inactivar este usuario?\nEl registro no se elimina, solo pasa a estado Inactivo.",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var cn = new SqlConnection(_connectionString))
                {
                    cn.Open();

                    // Nunca dejar el sistema sin un administrador activo
                    if (Convert.ToString(cmbRol.SelectedItem) == "Administrador")
                    {
                        using (var chk = new SqlCommand(
                            "SELECT COUNT(1) FROM Usuarios WHERE rol = 'Administrador' AND estado = 1 AND idUsuario <> @id", cn))
                        {
                            chk.Parameters.AddWithValue("@id", _id);
                            if (Convert.ToInt32(chk.ExecuteScalar()) == 0)
                            {
                                MessageBox.Show("No se puede inactivar al único administrador activo del sistema.",
                                    "Regla de negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }

                    using (var cmd = new SqlCommand("UPDATE Usuarios SET estado = 0 WHERE idUsuario = @id", cn))
                    {
                        cmd.Parameters.AddWithValue("@id", _id);
                        cmd.ExecuteNonQuery();
                    }
                }

                CargarLista();
                SeleccionarFila(_id);
                EstadoConsulta();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo inactivar el usuario.\nDetalle: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}