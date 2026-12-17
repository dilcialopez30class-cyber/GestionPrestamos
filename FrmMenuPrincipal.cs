using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace GestionPrestamos
{
    /// <summary>
    /// Contenedor principal de la aplicación.
    /// Mantiene el menú lateral y el encabezado siempre visibles y carga los
    /// módulos existentes dentro del panel central, sin abrir ventanas sueltas.
    /// </summary>
    public partial class FrmMenuPrincipal : Form
    {
        private static readonly Color VerdeOscuro = UiTheme.VerdeOscuro;
        private static readonly Color VerdeCategoria = UiTheme.Verde;
        private static readonly Color VerdeActivo = UiTheme.VerdeHover;
        private static readonly Color TextoMenu = Color.FromArgb(236, 253, 245);

        private readonly List<Guna2Button> _botonesModulo = new List<Guna2Button>();
        private readonly Dictionary<Guna2Button, FlowLayoutPanel> _categoriasMenu =
            new Dictionary<Guna2Button, FlowLayoutPanel>();
        private FlowLayoutPanel _categoriaExpandida;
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
        }

        public FrmMenuPrincipal()
        {
            InitializeComponent();
            pnlBienvenida = CrearPanelBienvenida();
            ConstruirMenu();
            flpMenu.SizeChanged += (s, e) => AjustarMenuEstatico();
            pnlHeader.SizeChanged += (s, e) => AjustarEncabezado();
            AjustarMenuEstatico();
            AjustarEncabezado();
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
            MostrarInicio();
        }

        // ==================================================================
        //  CONSTRUCCIÓN DEL MENÚ LATERAL
        // ==================================================================
        private void ConstruirMenu()
        {
            flpMenu.SuspendLayout();
            flpMenu.Controls.Clear();
            flpMenu.AutoScroll = false;
            _botonesModulo.Clear();
            _categoriasMenu.Clear();
            _categoriaExpandida = null;

            _btnInicio = CrearBotonMenu("🏠", "INICIO", true);
            _btnInicio.Margin = new Padding(0, 4, 0, 10);
            _btnInicio.Click += (s, e) => MostrarInicio();
            flpMenu.Controls.Add(_btnInicio);
            _botonesModulo.Add(_btnInicio);

            AgregarCategoria("⚙", "MANTENIMIENTOS", new[]
            {
                Opcion("👥", "Clientes y Garante", "Clientes y Garante", () => new FrmClientes()),
                Opcion("🏷", "Tipos de préstamos", "Tipos de préstamos", () => new FrmTiposPrestamo()),
                Opcion("📐", "Tipos de amortización", "Tipos de amortización", () => new FrmTiposAmortizacion()),
                Opcion("🗓", "Tipos de plazos", "Tipos de plazos", () => new FrmTiposPlazo()),
                Opcion("🪪", "Tipos de documentos", "Tipos de documentos", () => new FrmTiposDocumento()),
                Opcion("🌐", "Nacionalidades", "Nacionalidades", () => new FrmNacionalidades()),
                Opcion("👤", "Usuarios", "Usuarios", () => new FrmUsuarios())
            });

            AgregarCategoria("💼", "OPERACIONES", new[]
            {
                Opcion("📄", "Apertura de préstamos", "Apertura de préstamos", () => new FrmAperturaPrestamo()),
                Opcion("📊", "Amortización", "Amortización", () => new FormAmortizacion()),
                Opcion("🧾", "Recibos de ingreso", "Recibos de ingreso", () => new FormRecibosIngreso()),
                Opcion("🔄", "Renovaciones", "Renovación de préstamos", () => new FormRenovacionPrestamo())
            });

            AgregarCategoria("🔍", "CONSULTAS", new[]
            {
                Opcion("👥", "Clientes", "Consulta de clientes", () => new FormConsultasCliente()),
                Opcion("🛡", "Garantes", "Consulta de garantes", () => new FormConsultaGarantes()),
                Opcion("🏷", "Tipos de préstamos", "Consulta de tipos de préstamos", () => new FormConsultaTiposPrestamos()),
                Opcion("👤", "Usuarios", "Consulta de usuarios", () => new FormConsultaUsuarios()),
                Opcion("📅", "Cuotas", "Consulta de cuotas", () => new FormConsultaCuotas())
            });

            AgregarCategoria("📈", "REPORTES", new[]
            {
                Opcion("💼", "Cartera de préstamos", "Reporte de cartera de préstamos", () => new FormConsultaPrestamos()),
                Opcion("⚠", "Cartera en mora", "Reporte de cartera en mora", () => new FormConsultaCarteraMora()),
                Opcion("🧾", "Recibos", "Reporte de recibos", () => new FormConsultaRecibos()),
                Opcion("🔁", "Renovaciones", "Reporte de renovaciones", () => new FormConsultaRenovaciones())
            });

            var btnCerrarSesion = CrearBotonMenu("↪", "CERRAR SESIÓN", true);
            btnCerrarSesion.Margin = new Padding(0, 12, 0, 4);
            btnCerrarSesion.Click += (s, e) => CerrarSesion();
            flpMenu.Controls.Add(btnCerrarSesion);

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
                Tag = textoBase,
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
            header.Click += (s, e) => AlternarCategoria(header, subPanel);

            flpMenu.Controls.Add(header);
            _categoriasMenu.Add(header, subPanel);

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

        private void AlternarCategoria(Guna2Button encabezado, FlowLayoutPanel categoria)
        {
            _categoriaExpandida = ReferenceEquals(_categoriaExpandida, categoria) ? null : categoria;

            foreach (KeyValuePair<Guna2Button, FlowLayoutPanel> item in _categoriasMenu)
            {
                bool expandida = ReferenceEquals(item.Value, _categoriaExpandida);
                item.Value.Visible = expandida;
                item.Key.Text = Convert.ToString(item.Key.Tag) + (expandida ? "   ⌄" : "   ›");
            }

            AjustarMenuEstatico();
        }

        private void AjustarMenuEstatico()
        {
            if (flpMenu == null || flpMenu.IsDisposed)
                return;

            flpMenu.SuspendLayout();
            try
            {
                flpMenu.AutoScroll = false;
                bool compacto = flpMenu.ClientSize.Height < 620;
                int ancho = Math.Max(190, flpMenu.ClientSize.Width - flpMenu.Padding.Horizontal - 4);
                int altoBoton = compacto ? 34 : 40;

                foreach (Control control in flpMenu.Controls)
                {
                    Guna2Button boton = control as Guna2Button;
                    if (boton != null)
                    {
                        boton.Width = ancho;
                        boton.Height = altoBoton;
                    }
                }

                foreach (KeyValuePair<Guna2Button, FlowLayoutPanel> item in _categoriasMenu)
                {
                    item.Value.Width = Math.Max(178, ancho - 12);
                    item.Value.Margin = new Padding(12, 1, 0, compacto ? 3 : 6);
                    foreach (Guna2Button boton in item.Value.Controls.OfType<Guna2Button>())
                    {
                        boton.Width = item.Value.Width;
                        boton.Height = compacto ? 28 : 34;
                        boton.Font = new Font("Segoe UI", compacto ? 8.25F : 9F, boton.Font.Style);
                    }
                }

                if (_btnInicio != null)
                    _btnInicio.Margin = new Padding(0, 3, 0, compacto ? 4 : 8);

                // Calcula el alto disponible para la única categoría abierta. Así
                // el menú nunca necesita una barra de desplazamiento.
                if (_categoriaExpandida != null && _categoriaExpandida.Visible)
                {
                    int ocupado = flpMenu.Padding.Vertical;
                    foreach (Control control in flpMenu.Controls)
                    {
                        if (control.Visible && !ReferenceEquals(control, _categoriaExpandida))
                            ocupado += control.Height + control.Margin.Vertical;
                    }

                    Guna2Button[] opciones = _categoriaExpandida.Controls.OfType<Guna2Button>().ToArray();
                    if (opciones.Length > 0)
                    {
                        int disponible = flpMenu.ClientSize.Height - ocupado - _categoriaExpandida.Margin.Vertical;
                        int altoOpcion = disponible / opciones.Length - opciones[0].Margin.Vertical;
                        altoOpcion = Math.Max(22, Math.Min(compacto ? 30 : 36, altoOpcion));
                        foreach (Guna2Button boton in opciones)
                            boton.Height = altoOpcion;
                    }
                }
            }
            finally
            {
                flpMenu.ResumeLayout(true);
            }
        }

        private void AjustarEncabezado()
        {
            if (pnlHeader == null || lblModuloTitulo == null)
                return;

            int ancho = Math.Max(180, pnlHeader.ClientSize.Width - lblFechaHeader.Width - 64);
            lblModuloTitulo.Width = ancho;
            lblSistemaHeader.Width = ancho;
            lblModuloTitulo.AutoEllipsis = true;
            lblSistemaHeader.AutoEllipsis = true;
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
                // Los formularios se disenaron como ventanas independientes con
                // un tamano minimo mayor que el panel central del menu. Al
                // incrustarlos, ese minimo desbordaba y recortaba el lado derecho.
                formulario.MinimumSize = Size.Empty;
                formulario.MaximumSize = Size.Empty;
                formulario.Dock = DockStyle.Fill;
                formulario.Visible = false;

                pnlContenido.Controls.Add(formulario);
                formulario.FormClosed += FormularioHijo_FormClosed;
                formulario.Show();

                // Los formularios incrustados no son ventanas de nivel superior, por
                // lo que Application.OpenForms no los incluye en el estilo automatico.
                // Se aplica aqui el mismo tema y diseno adaptable que a las ventanas.
                UiTheme.Aplicar(formulario);

                // FrmClientes tiene su propio menú lateral antiguo: se oculta
                // para que solo se utilice el menú lateral del contenedor.
                var navInterno = formulario.Controls.Find("pnlNavSidebar", true).FirstOrDefault();
                if (navInterno != null)
                {
                    navInterno.Visible = false;
                    navInterno.Dock = DockStyle.None;
                    navInterno.Size = Size.Empty;
                }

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

            Sesion.Cerrar();
            Hide();
            Application.Restart();
        }
    }
}
