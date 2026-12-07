using Microsoft.Data.SqlClient;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

            Label lblEstado = ObtenerLabelEstado();
            if (lblEstado != null)
                lblEstado.Text = string.Empty;

            if (txtContrasena != null)
            {
                txtContrasena.UseSystemPasswordChar = false;
                txtContrasena.PasswordChar = '●';
            }

            if (txtUsuario != null)
                txtUsuario.Focus();

            Control btnLogin = ObtenerBotonIniciarSesion();
            if (btnLogin != null)
            {
                btnLogin.Click -= btnIniciarSesion_Click;
                btnLogin.Click += btnIniciarSesion_Click;
            }

            Control btnSalirCtrl = ObtenerBotonSalir();
            if (btnSalirCtrl != null)
            {
                btnSalirCtrl.Click -= btnSalir_Click;
                btnSalirCtrl.Click += btnSalir_Click;
            }
        }

        private Control ObtenerBotonIniciarSesion()
        {
            return this.Controls.Find("btnIniciarSesion", true).FirstOrDefault()
                ?? this.Controls.Find("btnLogin", true).FirstOrDefault()
                ?? this.Controls.Find("guna2Button1", true).FirstOrDefault();
        }

        private Control ObtenerBotonSalir()
        {
            return this.Controls.Find("btnSalir", true).FirstOrDefault()
                ?? this.Controls.Find("guna2Button2", true).FirstOrDefault();
        }

        private Label ObtenerLabelEstado()
        {
            return this.Controls.Find("lblEstadoLogin", true).FirstOrDefault() as Label
                ?? this.Controls.Find("lblEstado", true).FirstOrDefault() as Label;
        }

        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            if (txtContrasena != null)
                txtContrasena.PasswordChar = chkMostrarContrasena.Checked ? '\0' : '●';
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            Label lblEstado = ObtenerLabelEstado();
            if (lblEstado != null)
                lblEstado.Text = string.Empty;

            string usuario = txtUsuario?.Text.Trim() ?? string.Empty;
            string contrasena = txtContrasena?.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                string mensaje = "Ingresa tu usuario y contraseña.";
                if (lblEstado != null) lblEstado.Text = mensaje;
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql = @"SELECT TOP 1 idUsuario,
                                 LTRIM(RTRIM(ISNULL(nombres, '') + ' ' + ISNULL(apellidos, ''))) AS NombreCompleto,
                                 ISNULL(rol, '') AS RolNombre
                          FROM Usuarios
                          WHERE nombreUsuario = @Usuario
                            AND contraseñaHash = @Contrasena
                            AND estado = 1";

            try
            {
                bool accesoConcedido = false;
                string nombreCompleto = usuario;
                string rol = string.Empty;

                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    conexion.Open();
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Contrasena", contrasena);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            accesoConcedido = true;
                            string nombre = Convert.ToString(dr["NombreCompleto"]);
                            if (!string.IsNullOrWhiteSpace(nombre))
                                nombreCompleto = nombre.Trim();
                            rol = Convert.ToString(dr["RolNombre"]);
                        }
                    }
                }

                if (accesoConcedido)
                {
                    this.Hide();
                    using (var menu = new FrmMenuPrincipal(nombreCompleto, rol))
                    {
                        menu.ShowDialog(this);
                    }
                    this.Close();
                }
                else
                {
                    string mensajeError = "Usuario o contraseña incorrectos, o usuario inactivo.";
                    if (lblEstado != null) lblEstado.Text = mensajeError;
                    MessageBox.Show(mensajeError, "Inicio de Sesión",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContrasena?.SelectAll();
                    txtContrasena?.Focus();
                }
            }
            catch (Exception ex)
            {
                if (lblEstado != null) lblEstado.Text = "Error de conexión con la base de datos.";
                MessageBox.Show("No se pudo validar el inicio de sesión: " + ex.Message,
                    "Conexión SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblPieMarca_Click(object sender, EventArgs e)
        {
        }
    }
}