using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace GestionPrestamos
{
    public partial class Form1 : Form
    {
        private Guna2TextBox txtUsuario;
        private Guna2TextBox txtContrasena;
        private Guna2Button btnIngresar;
        private Guna2CheckBox chkRecordar;

        public Form1()
        {
            InitializeComponent();
            CrearDiseno();
            PruebaConexion.Ejecutar();
        }

        private void CrearDiseno()
        {
            Controls.Clear();

            Text = "Gestión de Préstamos";
            Size = new Size(1100, 680);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Color.FromArgb(8, 35, 28);

            // Fondo
            PictureBox fondo = new PictureBox();
            fondo.Dock = DockStyle.Fill;
            fondo.SizeMode = PictureBoxSizeMode.StretchImage;

            string ruta = Path.Combine(
                Application.StartupPath, "Finanzas.jpg");

            if (File.Exists(ruta))
                fondo.Image = Image.FromFile(ruta);

            Controls.Add(fondo);

            // Capa oscura
            Panel capa = new Panel();
            capa.Dock = DockStyle.Fill;
            capa.BackColor = Color.FromArgb(100, 0, 20, 15);
            fondo.Controls.Add(capa);

            // Panel principal
            Panel tarjeta = new Panel();
            tarjeta.Size = new Size(430, 500);
            tarjeta.BackColor = Color.FromArgb(235, 10, 39, 31);
            tarjeta.Location = new Point(590, 90);
            tarjeta.BorderStyle = BorderStyle.FixedSingle;
            capa.Controls.Add(tarjeta);

            // Título
            Label titulo = new Label();
            titulo.Text = "GESTIÓN DE PRÉSTAMOS";
            titulo.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            titulo.ForeColor = Color.White;
            titulo.AutoSize = false;
            titulo.Size = new Size(390, 45);
            titulo.Location = new Point(20, 45);
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            tarjeta.Controls.Add(titulo);

            // Subtítulo
            Label subtitulo = new Label();
            subtitulo.Text = "Finanzas y crecimiento";
            subtitulo.Font = new Font("Segoe UI", 11);
            subtitulo.ForeColor = Color.FromArgb(160, 210, 185);
            subtitulo.AutoSize = false;
            subtitulo.Size = new Size(390, 30);
            subtitulo.Location = new Point(20, 90);
            subtitulo.TextAlign = ContentAlignment.MiddleCenter;
            tarjeta.Controls.Add(subtitulo);

            // Usuario
            Label lblUsuario = new Label();
            lblUsuario.Text = "Usuario";
            lblUsuario.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(45, 155);
            lblUsuario.AutoSize = true;
            tarjeta.Controls.Add(lblUsuario);

            txtUsuario = new Guna2TextBox();
            txtUsuario.PlaceholderText = "Ingrese su usuario";
            txtUsuario.Location = new Point(45, 185);
            txtUsuario.Size = new Size(340, 48);
            txtUsuario.BorderRadius = 10;
            txtUsuario.FillColor = Color.FromArgb(25, 55, 45);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.BorderColor = Color.FromArgb(50, 160, 110);
            tarjeta.Controls.Add(txtUsuario);

            // Contraseña
            Label lblContrasena = new Label();
            lblContrasena.Text = "Contraseña";
            lblContrasena.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblContrasena.ForeColor = Color.White;
            lblContrasena.Location = new Point(45, 255);
            lblContrasena.AutoSize = true;
            tarjeta.Controls.Add(lblContrasena);

            txtContrasena = new Guna2TextBox();
            txtContrasena.PlaceholderText = "Ingrese su contraseña";
            txtContrasena.Location = new Point(45, 285);
            txtContrasena.Size = new Size(340, 48);
            txtContrasena.BorderRadius = 10;
            txtContrasena.FillColor = Color.FromArgb(25, 55, 45);
            txtContrasena.ForeColor = Color.White;
            txtContrasena.BorderColor = Color.FromArgb(50, 160, 110);
            txtContrasena.PasswordChar = '●';
            tarjeta.Controls.Add(txtContrasena);

            // Recordar usuario
            chkRecordar = new Guna2CheckBox();
            chkRecordar.Text = "Recordar usuario";
            chkRecordar.ForeColor = Color.White;
            chkRecordar.Location = new Point(45, 355);
            chkRecordar.AutoSize = true;
            tarjeta.Controls.Add(chkRecordar);

            // Botón
            btnIngresar = new Guna2Button();
            btnIngresar.Text = "INICIAR SESIÓN";
            btnIngresar.Location = new Point(45, 405);
            btnIngresar.Size = new Size(340, 50);
            btnIngresar.BorderRadius = 10;
            btnIngresar.FillColor = Color.FromArgb(25, 145, 95);
            btnIngresar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Cursor = Cursors.Hand;

            btnIngresar.Click += (s, e) =>
            {
                MessageBox.Show(
                    "El diseño está listo. Falta conectar el inicio de sesión.",
                    "Gestión de Préstamos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            tarjeta.Controls.Add(btnIngresar);

            // Cerrar
            Label cerrar = new Label();
            cerrar.Text = "✕";
            cerrar.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            cerrar.ForeColor = Color.White;
            cerrar.Location = new Point(1050, 15);
            cerrar.AutoSize = true;
            cerrar.Cursor = Cursors.Hand;
            cerrar.Click += (s, e) => Close();
            capa.Controls.Add(cerrar);

            capa.BringToFront();
            cerrar.BringToFront();
        }
    }
}
