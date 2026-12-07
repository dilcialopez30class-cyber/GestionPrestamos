using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    /// <summary>
    /// Contenedor principal de la aplicación.
    /// Mantiene el menú lateral y el encabezado siempre visibles y carga los
    /// módulos existentes dentro del panel central, sin abrir ventanas sueltas.
    /// </summary>
    public partial class FrmMenuPrincipal : Form
    {
        private static readonly Color VerdeOscuro = Color.FromArgb(17, 110, 79);
        private static readonly Color VerdeCategoria = Color.FromArgb(14, 92, 66);
        private static readonly Color VerdeActivo = Color.FromArgb(22, 128, 86);
        private static readonly Color TextoMenu = Color.FromArgb(236, 253, 245);

        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly List<Guna2Button> _botonesModulo = new List<Guna2Button>();
        private readonly Guna2Panel pnlBienvenida;
        private Guna2Button _btnInicio;
        private Form _formularioActual;
        private bool _navegando;
        private string _usuario = "Usuario conectado";
        private string _rol = "Administrador";

        private sealed class OpcionMenu
        {
            public string Icono;
            public string Texto;
            public string Titulo;
            public Func<Form> CrearFormulario;
            public Action<Form> AlAbrir;
            public Action Accion;
        }

        public FrmMenuPrincipal()
        {
            InitializeComponent();
            pnlBienvenida = CrearPanelBienvenida();
            ConstruirMenu();
        }

        public FrmMenuPrincipal(string usuario, string rol) : this()
        {
            if (!string.IsNullOrWhiteSpace(usuario))
                _usuario = usuario.Trim();
            if (!string.IsNullOrWhiteSpace(rol))
                _rol = rol.Trim();

            lblUsuarioActual.Text = _usuario;
            lblRolActual.Text = _rol;
            lblSistemaHeader.Text = "Gestión de Préstamos · " + _usuario;
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            lblFechaHeader.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy", new CultureInfo("es-ES"));
            GenerarMoraAlInicio();
            MostrarInicio();
        }

        // ==================================================================
        //  CONSTRUCCIÓN DEL MENÚ LATERAL
        // ==================================================================
        private void ConstruirMenu()
        {
            flpMenu.SuspendLayout();
            flpMenu.Controls.Clear();
            _botonesModulo.Clear();

            _btnInicio = CrearBotonMenu("🏠", "INICIO", true);
            _btnInicio.Margin = new Padding(0, 4, 0, 10);
            _btnInicio.Click += (s, e) => MostrarInicio();
            flpMenu.Controls.Add(_btnInicio);
            _botonesModulo.Add(_btnInicio);

            AgregarCategoria("👥", "GESTIÓN DE CLIENTES", new[]
            {
                Opcion("👥", "Clientes", "Clientes", () => new FrmClientes()),
                Opcion("➕", "Registrar cliente", "Registrar cliente", () => new FrmClientes(),
                    f => ((FrmClientes)f).IniciarNuevoCliente()),
                Opcion("🔍", "Consultar clientes", "Consultar clientes", () => new FormConsultasCliente()),
                Opcion("🛡", "Garantes", "Consulta de garantes", () => new FormConsultaGarantes())
            });

            AgregarCategoria("💼", "OPERACIONES", new[]
            {
                Opcion("📄", "Apertura de préstamos", "Apertura de préstamos", () => new FrmAperturaPrestamo()),
                Opcion("📊", "Amortización", "Amortización y cuotas", () => new FormConsultaCuotas()),
                Opcion("🧾", "Recibos de ingreso", "Recibos de ingreso", () => new FormRecibosIngreso()),
                Opcion("🔄", "Renovaciones", "Renovación de préstamos", () => new FormRenovacionPrestamo())
            });

            AgregarCategoria("📈", "CONSULTAS Y REPORTES", new[]
            {
                Opcion("💼", "Cartera de préstamos", "Cartera de préstamos", () => new FormConsultaPrestamos()),
                Opcion("⚠", "Cartera en mora", "Cartera en mora", () => new FormConsultaCarteraMora()),
                Opcion("📅", "Cuotas", "Consulta de cuotas", () => new FormConsultaCuotas()),
                Opcion("🧾", "Recibos", "Consulta de recibos", () => new FormConsultaRecibos()),
                Opcion("🔁", "Renovaciones", "Consulta de renovaciones", () => new FormConsultaRenovaciones())
            });

            AgregarCategoria("⚙", "MANTENIMIENTOS", new[]
            {
                Opcion("🏷", "Tipos de préstamos", "Tipos de préstamos", () => new FrmTiposPrestamo()),
                Opcion("📐", "Tipos de amortización", "Tipos de amortización", () => new FrmTiposAmortizacion()),
                Opcion("🗓", "Tipos de plazos", "Tipos de plazos", () => new FrmTiposPlazo()),
                Opcion("🪪", "Tipos de documentos", "Tipos de documentos", () => new FrmTiposDocumento()),
                Opcion("🌐", "Nacionalidades", "Nacionalidades", () => new FrmNacionalidades())
            });

            AgregarCategoria("🛠", "ADMINISTRACIÓN", new[]
            {
                Opcion("👤", "Usuarios", "Usuarios", () => new FrmUsuarios()),
                new OpcionMenu { Icono = "↪", Texto = "Cerrar sesión", Accion = CerrarSesion }
            });

            flpMenu.ResumeLayout(true);
        }

        private static OpcionMenu Opcion(string icono, string texto, string titulo, Func<Form> crear, Action<Form> alAbrir = null)
        {
            return new OpcionMenu
            {
                Icono = icono,
                Texto = texto,
                Titulo = titulo,
                CrearFormulario = crear,
                AlAbrir = alAbrir
            };
        }

        private void AgregarCategoria(string icono, string titulo, IEnumerable<OpcionMenu> opciones)
        {
            var subPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(12, 2, 0, 8),
                Width = 270,
                Visible = false,
                BackColor = Color.Transparent
            };

            string textoBase = "  " + icono + "   " + titulo;
            var header = new Guna2Button
            {
                Text = textoBase + "   ›",
                Width = 282,
                Height = 44,
                BorderRadius = 8,
                FillColor = VerdeCategoria,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Left,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 0, 2),
                HoverState = { FillColor = VerdeActivo }
            };
            header.Click += (s, e) =>
            {
                subPanel.Visible = !subPanel.Visible;
                header.Text = textoBase + (subPanel.Visible ? "   ⌄" : "   ›");
            };

            flpMenu.Controls.Add(header);

            foreach (var opcion in opciones)
            {
                var opcionLocal = opcion;
                var btn = CrearBotonMenu(opcionLocal.Icono, opcionLocal.Texto, false);
                btn.Click += (s, e) => EjecutarOpcion(btn, opcionLocal);
                subPanel.Controls.Add(btn);
                _botonesModulo.Add(btn);
            }

            flpMenu.Controls.Add(subPanel);
        }

        private static Guna2Button CrearBotonMenu(string icono, string texto, bool destacado)
        {
            return new Guna2Button
            {
                Text = (destacado ? "  " : "      ") + icono + "   " + texto,
                Width = destacado ? 282 : 264,
                Height = destacado ? 44 : 36,
                BorderRadius = 6,
                FillColor = destacado ? VerdeCategoria : Color.Transparent,
                ForeColor = destacado ? Color.White : TextoMenu,
                Font = new Font("Segoe UI", destacado ? 9.5F : 9F, destacado ? FontStyle.Bold : FontStyle.Regular),
                TextAlign = HorizontalAlignment.Left,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 1, 0, 1),
                HoverState = { FillColor = VerdeActivo }
            };
        }

        private void EjecutarOpcion(Guna2Button boton, OpcionMenu opcion)
        {
            if (opcion.Accion != null)
            {
                opcion.Accion();
                return;
            }

            if (opcion.CrearFormulario == null)
                return;

            MarcarBotonActivo(boton);
            AbrirFormularioHijo(opcion.CrearFormulario(), opcion.Titulo, opcion.AlAbrir);
        }

        private void MarcarBotonActivo(Guna2Button activo)
        {
            foreach (var btn in _botonesModulo)
            {
                bool esActivo = activo != null && ReferenceEquals(btn, activo);
                bool esInicio = ReferenceEquals(btn, _btnInicio);

                btn.FillColor = esActivo ? VerdeActivo : (esInicio ? VerdeCategoria : Color.Transparent);
                btn.ForeColor = esActivo || esInicio ? Color.White : TextoMenu;
                btn.Font = new Font(btn.Font, esActivo ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        // ==================================================================
        //  CONTENIDO CENTRAL
        // ==================================================================
        private Guna2Panel CrearPanelBienvenida()
        {
            var panel = new Guna2Panel
            {
                FillColor = Color.White,
                BorderColor = Color.FromArgb(203, 213, 225),
                BorderThickness = 1,
                BorderRadius = 12,
                Dock = DockStyle.Fill
            };

            panel.Controls.Add(new Label
            {
                Text = "Bienvenido al Sistema de Gestión de Préstamos",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = VerdeOscuro,
                AutoSize = true,
                Location = new Point(40, 42),
                BackColor = Color.Transparent
            });
            panel.Controls.Add(new Label
            {
                Text = "Seleccione una opción del menú lateral para abrir el módulo que desee.",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Location = new Point(44, 108),
                BackColor = Color.Transparent
            });
            panel.Controls.Add(new Label
            {
                Text = "El menú lateral permanece visible en todos los módulos. Puede cambiar de pantalla sin cerrar la ventana actual.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = VerdeActivo,
                AutoSize = true,
                Location = new Point(44, 158),
                BackColor = Color.Transparent
            });

            return panel;
        }

        private void MostrarInicio()
        {
            _navegando = true;
            try
            {
                LimpiarContenido();
                pnlBienvenida.Dock = DockStyle.Fill;
                pnlContenido.Controls.Add(pnlBienvenida);
            }
            finally
            {
                _navegando = false;
            }

            lblModuloTitulo.Text = "Panel principal";
            MarcarBotonActivo(_btnInicio);
        }

        private void LimpiarContenido()
        {
            _formularioActual = null;

            foreach (Control control in pnlContenido.Controls.Cast<Control>().ToList())
            {
                pnlContenido.Controls.Remove(control);
                if (!ReferenceEquals(control, pnlBienvenida))
                    control.Dispose();
            }
        }

        private void AbrirFormularioHijo(Form formulario, string nombreModulo, Action<Form> alAbrir = null)
        {
            if (formulario == null)
                return;

            _navegando = true;
            try
            {
                pnlContenido.SuspendLayout();
                LimpiarContenido();

                _formularioActual = formulario;
                formulario.TopLevel = false;
                formulario.FormBorderStyle = FormBorderStyle.None;
                formulario.WindowState = FormWindowState.Normal;
                formulario.Dock = DockStyle.Fill;
                formulario.Visible = false;

                pnlContenido.Controls.Add(formulario);
                formulario.FormClosed += FormularioHijo_FormClosed;
                formulario.Show();

                // FrmClientes tiene su propio menú lateral antiguo: se oculta
                // para que solo se utilice el menú lateral del contenedor.
                var navInterno = formulario.Controls.Find("pnlNavSidebar", true).FirstOrDefault();
                if (navInterno != null)
                    navInterno.Visible = false;

                lblModuloTitulo.Text = nombreModulo;

                if (alAbrir != null)
                    alAbrir(formulario);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el módulo \"" + nombreModulo + "\".\n" + ex.Message,
                    "Navegación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                pnlContenido.ResumeLayout(true);
                _navegando = false;
            }
        }

        private void FormularioHijo_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_navegando)
                return;

            if (ReferenceEquals(sender, _formularioActual))
            {
                _formularioActual = null;
                MostrarInicio();
            }
        }

        // ==================================================================
        //  SESIÓN Y TAREAS DE INICIO
        // ==================================================================
        private void CerrarSesion()
        {
            if (MessageBox.Show("¿Desea cerrar la sesión actual?", "Cerrar sesión",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Hide();
            Application.Restart();
        }

        private void GenerarMoraAlInicio()
        {
            try
            {
                using (var cn = new SqlConnection(_cs))
                {
                    cn.Open();
                    using (var cmd = new SqlCommand("SELECT idPrestamo FROM Prestamo WHERE ISNULL(estado,'')='Activo'", cn))
                    using (var rd = cmd.ExecuteReader())
                    {
                        var ids = new List<int>();
                        while (rd.Read()) ids.Add(Convert.ToInt32(rd["idPrestamo"]));
                        rd.Close();
                        foreach (var idp in ids)
                        {
                            AmortizacionService.GenerarMoraPendiente(cn, null, idp);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo generar mora automática al iniciar: " + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
