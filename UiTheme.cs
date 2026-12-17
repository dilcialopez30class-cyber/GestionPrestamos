using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace GestionPrestamos
{
    /// <summary>
    /// Apariencia común de la aplicación. Solo modifica presentación; no cambia
    /// eventos, datos, validaciones ni procesos de negocio.
    /// </summary>
    internal static class UiTheme
    {
        public static readonly Color Verde = Color.FromArgb(14, 120, 85);       // #0E7855
        public static readonly Color VerdeOscuro = Color.FromArgb(10, 92, 54); // #0A5C36
        public static readonly Color VerdeHover = Color.FromArgb(20, 140, 100);
        public static readonly Color VerdeClaro = Color.FromArgb(231, 245, 239);
        public static readonly Color Fondo = Color.FromArgb(244, 247, 246);     // #F4F7F6
        public static readonly Color Blanco = Color.White;
        public static readonly Color Borde = Color.FromArgb(226, 232, 240);     // #E2E8F0
        public static readonly Color BordeVerde = Color.FromArgb(166, 205, 190);
        public static readonly Color Texto = Color.FromArgb(38, 50, 56);        // #263238
        public static readonly Color TextoSecundario = Color.FromArgb(100, 116, 139); // #64748B

        // Radios comunes: los campos y botones comparten el mismo contorno y las
        // tarjetas/paneles usan un radio mayor. Así no conviven 6, 8, 10, 12 y 14.
        public const int RadioCampo = 8;
        public const int RadioBoton = 8;
        public const int RadioTarjeta = 14;
        public const int AltoCampo = 36;
        public const int AltoBoton = 36;

        private static readonly Color Peligro = Color.FromArgb(185, 28, 28);
        private static readonly Color PeligroBorde = Color.FromArgb(240, 180, 180);
        private static readonly Color PeligroFondo = Color.FromArgb(254, 242, 242);
        private static readonly Color DeshabilitadoFondo = Color.FromArgb(241, 245, 249);
        private static readonly Color DeshabilitadoTexto = Color.FromArgb(100, 116, 139);

        private static readonly HashSet<Form> FormulariosAplicados = new HashSet<Form>();
        private static bool _activo;

        public static void Iniciar()
        {
            if (_activo)
                return;

            _activo = true;
            Application.Idle += Application_Idle;
        }

        private static void Application_Idle(object sender, EventArgs e)
        {
            Form[] abiertos;
            try
            {
                abiertos = Application.OpenForms.Cast<Form>().ToArray();
            }
            catch
            {
                return;
            }

            foreach (Form formulario in abiertos)
            {
                if (formulario == null || formulario.IsDisposed || FormulariosAplicados.Contains(formulario))
                    continue;

                try
                {
                    Aplicar(formulario);
                }
                catch
                {
                    // Un control personalizado no debe impedir abrir la ventana.
                }

                FormulariosAplicados.Add(formulario);
            }

            FormulariosAplicados.RemoveWhere(f => f == null || f.IsDisposed);
        }

        public static void Aplicar(Form formulario)
        {
            if (formulario == null || formulario.IsDisposed || formulario is FrmLogin)
                return;

            formulario.BackColor = Fondo;
            UiPantallas.Aplicar(formulario);
            EstilizarControles(formulario, false, false);
            formulario.Invalidate(true);
        }

        private static void EstilizarControles(Control padre, bool dentroDelMenu, bool dentroDelEncabezado)
        {
            foreach (Control control in padre.Controls)
            {
                bool enMenu = dentroDelMenu || EsMenu(control);
                bool enEncabezado = dentroDelEncabezado || EsEncabezado(control);

                EstilizarControl(control, enMenu, enEncabezado);

                // Los campos Guna contienen controles nativos internos que ya
                // se estilizan en su propio metodo; recorrerlos volveria a
                // ponerles borde o fondo de sistema.
                bool contenedorGuna = control is Guna2TextBox ||
                                      control is Guna2NumericUpDown ||
                                      control is Guna2DateTimePicker ||
                                      control is Guna2ComboBox;
                if (control.HasChildren && !contenedorGuna)
                    EstilizarControles(control, enMenu, enEncabezado);
            }
        }

        private static bool EsMenu(Control control)
        {
            return control.Name == "pnlNavSidebar" ||
                   control.Name == "pnlSidebar" ||
                   control.Name == "flpMenu";
        }

        private static bool EsEncabezado(Control control)
        {
            return control.Name == "pnlTop" ||
                   control.Name == "pnlTopHeader" ||
                   control.Name == "pnlHeader" ||
                   control.Name == "panel2" ||
                   control.Name == "pnlTituloModulo";
        }

        private static void EstilizarControl(Control control, bool enMenu, bool enEncabezado)
        {
            Guna2Button gunaBoton = control as Guna2Button;
            if (gunaBoton != null)
            {
                EstilizarBotonGuna(gunaBoton, enMenu);
                return;
            }

            Guna2TextBox gunaTexto = control as Guna2TextBox;
            if (gunaTexto != null)
            {
                EstilizarTextoGuna(gunaTexto);
                return;
            }

            Guna2ComboBox gunaCombo = control as Guna2ComboBox;
            if (gunaCombo != null)
            {
                EstilizarComboGuna(gunaCombo);
                return;
            }

            Guna2DateTimePicker gunaFecha = control as Guna2DateTimePicker;
            if (gunaFecha != null)
            {
                gunaFecha.BorderRadius = RadioCampo;
                gunaFecha.BorderThickness = 1;
                gunaFecha.BorderColor = Borde;
                gunaFecha.FillColor = Blanco;
                gunaFecha.BackColor = Blanco;
                gunaFecha.ForeColor = Texto;
                gunaFecha.FocusedColor = Verde;
                gunaFecha.HoverState.BorderColor = BordeVerde;
                gunaFecha.HoverState.FillColor = Blanco;
                // El selector de fecha contiene un DateTimePicker nativo: si ya
                // se creó el control, su fondo se cambia directamente para que
                // no quede el gris del sistema.
                foreach (Control hijo in gunaFecha.Controls)
                {
                    hijo.BackColor = Blanco;
                    hijo.ForeColor = Texto;
                }
                return;
            }

            Guna2NumericUpDown gunaNumero = control as Guna2NumericUpDown;
            if (gunaNumero != null)
            {
                gunaNumero.BorderRadius = RadioCampo;
                gunaNumero.BorderThickness = 1;
                gunaNumero.BorderColor = Borde;
                gunaNumero.FillColor = Blanco;
                gunaNumero.ForeColor = Texto;
                gunaNumero.FocusedState.BorderColor = Verde;
                gunaNumero.FocusedState.FillColor = Blanco;
                gunaNumero.DisabledState.FillColor = DeshabilitadoFondo;
                gunaNumero.DisabledState.ForeColor = DeshabilitadoTexto;
                gunaNumero.DisabledState.BorderColor = Borde;
                gunaNumero.UpDownButtonFillColor = Blanco;
                gunaNumero.UpDownButtonForeColor = TextoSecundario;
                gunaNumero.UpDownButtonBorderVisible = false;
                foreach (Control hijo in gunaNumero.Controls)
                {
                    TextBox interno = hijo as TextBox;
                    if (interno != null)
                    {
                        interno.BorderStyle = BorderStyle.None;
                        interno.BackColor = Blanco;
                        interno.ForeColor = Texto;
                    }
                }
                return;
            }

            Guna2ToggleSwitch gunaSwitch = control as Guna2ToggleSwitch;
            if (gunaSwitch != null)
            {
                gunaSwitch.CheckedState.FillColor = Verde;
                gunaSwitch.UncheckedState.FillColor = Color.FromArgb(203, 213, 225);
                return;
            }

            Guna2CheckBox gunaCheck = control as Guna2CheckBox;
            if (gunaCheck != null)
            {
                gunaCheck.BackColor = Color.Transparent;
                gunaCheck.ForeColor = Texto;
                gunaCheck.CheckedState.FillColor = Verde;
                gunaCheck.CheckedState.BorderColor = Verde;
                gunaCheck.CheckedState.BorderThickness = 1;
                gunaCheck.CheckedState.BorderRadius = 4;
                gunaCheck.UncheckedState.FillColor = Blanco;
                gunaCheck.UncheckedState.BorderColor = BordeVerde;
                gunaCheck.UncheckedState.BorderThickness = 1;
                gunaCheck.UncheckedState.BorderRadius = 4;
                gunaCheck.CheckMarkColor = Blanco;
                return;
            }

            Guna2Separator gunaSeparador = control as Guna2Separator;
            if (gunaSeparador != null)
            {
                gunaSeparador.FillColor = Borde;
                return;
            }

            Guna2Panel gunaPanel = control as Guna2Panel;
            if (gunaPanel != null)
            {
                EstilizarPanelGuna(gunaPanel, enMenu, enEncabezado);
                return;
            }

            DataGridView grid = control as DataGridView;
            if (grid != null)
            {
                EstilizarGrid(grid);
                return;
            }

            Button boton = control as Button;
            if (boton != null)
            {
                EstilizarBotonEstandar(boton, enMenu);
                return;
            }

            TextBox texto = control as TextBox;
            if (texto != null)
            {
                // Los controles antiguos conservan un borde visible hasta que se
                // reemplazan por los campos redondeados de Guna.
                texto.BackColor = Blanco;
                texto.ForeColor = Texto;
                texto.BorderStyle = BorderStyle.FixedSingle;
                AjustarFuente(texto);
                return;
            }

            ComboBox combo = control as ComboBox;
            if (combo != null)
            {
                combo.BackColor = Blanco;
                combo.ForeColor = Texto;
                combo.FlatStyle = FlatStyle.Flat;
                AjustarFuente(combo);
                return;
            }

            NumericUpDown numero = control as NumericUpDown;
            if (numero != null)
            {
                numero.BackColor = Blanco;
                numero.ForeColor = Texto;
                numero.BorderStyle = BorderStyle.FixedSingle;
                AjustarFuente(numero);
                return;
            }

            DateTimePicker fecha = control as DateTimePicker;
            if (fecha != null)
            {
                fecha.BackColor = Blanco;
                fecha.CalendarForeColor = Texto;
                fecha.CalendarMonthBackground = Blanco;
                AjustarFuente(fecha);
                return;
            }

            CheckBox check = control as CheckBox;
            if (check != null)
            {
                check.BackColor = Color.Transparent;
                check.ForeColor = Texto;
                AjustarFuente(check);
                return;
            }

            GroupBox grupo = control as GroupBox;
            if (grupo != null)
            {
                grupo.BackColor = Blanco;
                grupo.ForeColor = VerdeOscuro;
                grupo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                return;
            }

            Label etiqueta = control as Label;
            if (etiqueta != null)
            {
                EstilizarEtiqueta(etiqueta, enEncabezado);
                return;
            }

            Panel panel = control as Panel;
            if (panel != null)
            {
                if (enEncabezado)
                {
                    panel.BackColor = Verde;
                    RedondearControl(panel, RadioTarjeta);
                }
                else if (!enMenu)
                {
                    // Los paneles contenedores no deben mostrar el gris del
                    // sistema detrás de los campos. Se vuelven transparentes
                    // sobre el fondo blanco de la ventana.
                    if (EsFondoGris(panel.BackColor) || panel.BackColor == SystemColors.Control)
                        panel.BackColor = Color.Transparent;
                }
            }
        }

        private static void EstilizarTextoGuna(Guna2TextBox texto)
        {
            texto.BorderRadius = RadioCampo;
            texto.BorderThickness = 1;
            texto.BorderColor = Borde;
            texto.FillColor = Blanco;
            texto.BackColor = Color.Transparent;
            texto.ForeColor = Texto;
            texto.PlaceholderForeColor = TextoSecundario;
            texto.FocusedState.BorderColor = Verde;
            texto.FocusedState.FillColor = Blanco;
            texto.HoverState.BorderColor = BordeVerde;
            texto.HoverState.FillColor = Blanco;
            texto.DisabledState.FillColor = DeshabilitadoFondo;
            texto.DisabledState.ForeColor = DeshabilitadoTexto;
            texto.DisabledState.BorderColor = Borde;

            // El cuadro de texto nativo interno dibuja su propio borde
            // rectangular dentro del contorno redondeado. Se deja sin borde
            // para que el campo muestre un solo contorno.
            foreach (Control hijo in texto.Controls)
            {
                TextBox interno = hijo as TextBox;
                if (interno != null)
                {
                    interno.BorderStyle = BorderStyle.None;
                    interno.BackColor = Blanco;
                    interno.ForeColor = Texto;
                }
            }
        }

        private static void EstilizarComboGuna(Guna2ComboBox combo)
        {
            combo.BorderRadius = RadioCampo;
            combo.BorderThickness = 1;
            combo.BorderColor = Borde;
            combo.FillColor = Blanco;
            combo.BackColor = Color.Transparent;
            combo.ForeColor = Texto;
            combo.FocusedColor = Verde;
            combo.FocusedState.BorderColor = Verde;
            combo.FocusedState.FillColor = Blanco;
            combo.HoverState.BorderColor = BordeVerde;
            combo.DisabledState.FillColor = DeshabilitadoFondo;
            combo.DisabledState.ForeColor = DeshabilitadoTexto;
            combo.DisabledState.BorderColor = Borde;
        }

        private static void EstilizarPanelGuna(Guna2Panel panel, bool enMenu, bool enEncabezado)
        {
            if (enEncabezado)
            {
                panel.FillColor = Verde;
                panel.BackColor = Color.Transparent;
                panel.BorderThickness = 0;
                panel.BorderRadius = RadioTarjeta;
                return;
            }

            if (enMenu)
            {
                if (panel.Name == "pnlSidebar" || panel.Name == "pnlNavSidebar")
                    panel.FillColor = Verde;
                return;
            }

            if (panel.BorderThickness > 0 || EsTarjeta(panel))
            {
                panel.BorderColor = Borde;
                panel.BorderThickness = 1;
            }
            panel.BorderRadius = RadioTarjeta;

            // Las tarjetas conservan su color de acento (resúmenes y avisos),
            // pero cualquier fondo gris de sistema se descarta.
            if (EsFondoGris(panel.FillColor) || panel.FillColor == Color.Empty || panel.FillColor == SystemColors.Control)
                panel.FillColor = Blanco;

            if (EsFondoGris(panel.BackColor) || panel.BackColor == SystemColors.Control)
                panel.BackColor = Color.Transparent;

            if (EsTarjeta(panel))
            {
                panel.FillColor = panel.Name == "pnlGaranteEncontrado" ? VerdeClaro : Blanco;
                panel.ShadowDecoration.Enabled = true;
                panel.ShadowDecoration.Depth = 4;
                panel.ShadowDecoration.Color = Color.FromArgb(218, 226, 223);
                panel.ShadowDecoration.BorderRadius = RadioTarjeta;
                panel.ShadowDecoration.Shadow = new Padding(0, 0, 2, 2);
            }
        }

        private static bool EsTarjeta(Control panel)
        {
            return panel is UiCardPanel ||
                   panel.Name.IndexOf("Card", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   panel.Name == "pnlCampos" || panel.Name == "pnlDatos" ||
                   panel.Name == "pnlPassword" || panel.Name == "pnlCenterForm" ||
                   panel.Name == "pnlLeftLista" || panel.Name == "pnlParametros" ||
                   panel.Name.StartsWith("uiCard", StringComparison.OrdinalIgnoreCase);
        }

        private static bool EsFondoGris(Color color)
        {
            return color == Color.FromArgb(241, 245, 249) ||
                   color == Color.FromArgb(244, 247, 250) ||
                   color == Color.FromArgb(248, 250, 252) ||
                   color == Color.FromArgb(226, 232, 240);
        }

        private static void EstilizarEtiqueta(Label etiqueta, bool enEncabezado)
        {
            if (EsFondoGris(etiqueta.BackColor) || etiqueta.BackColor == SystemColors.Control)
                etiqueta.BackColor = Color.Transparent;

            // El prefijo "RD$" que acompaña a los montos era un bloque gris
            // pegado al campo. Ahora es solo texto sobre el mismo fondo blanco.
            if (etiqueta.Name.IndexOf("prefijo", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                etiqueta.BackColor = Color.Transparent;
                etiqueta.ForeColor = VerdeOscuro;
                etiqueta.TextAlign = ContentAlignment.MiddleRight;
                etiqueta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            if (enEncabezado)
            {
                bool secundario = etiqueta.Name.IndexOf("subtitulo", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  etiqueta.Name.IndexOf("sistema", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  etiqueta.Name.IndexOf("fecha", StringComparison.OrdinalIgnoreCase) >= 0;
                etiqueta.ForeColor = secundario ? Color.FromArgb(221, 239, 232) : Blanco;
            }
            else if (etiqueta.ForeColor == Color.Black || etiqueta.ForeColor == SystemColors.ControlText)
            {
                etiqueta.ForeColor = Texto;
            }

            AjustarFuente(etiqueta);
        }

        private static void EstilizarBotonGuna(Guna2Button boton, bool enMenu)
        {
            boton.BorderRadius = RadioBoton;
            boton.Cursor = Cursors.Hand;
            boton.TextAlign = HorizontalAlignment.Center;
            boton.DisabledState.FillColor = DeshabilitadoFondo;
            boton.DisabledState.ForeColor = DeshabilitadoTexto;
            boton.DisabledState.BorderColor = Borde;

            bool esPestana = boton.Name.StartsWith("btnSub", StringComparison.OrdinalIgnoreCase) ||
                             boton.Name.StartsWith("btnTab", StringComparison.OrdinalIgnoreCase) ||
                             boton.Name.StartsWith("btnNav", StringComparison.OrdinalIgnoreCase);

            if (enMenu || esPestana)
                return;

            // Los iconos emoji de los botones no se dibujan de forma uniforme en
            // todos los Windows; el texto del boton queda limpio y legible.
            string textoLimpio = LimpiarTextoBoton(boton.Text);
            if (textoLimpio.Length > 0)
                boton.Text = textoLimpio;

            string clave = (boton.Name + " " + boton.Text).ToLowerInvariant();
            boton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            if (EsPeligro(clave))
            {
                boton.FillColor = Blanco;
                boton.ForeColor = Peligro;
                boton.BorderColor = PeligroBorde;
                boton.BorderThickness = 1;
                boton.HoverState.FillColor = PeligroFondo;
                boton.HoverState.ForeColor = Peligro;
                boton.HoverState.BorderColor = PeligroBorde;
                boton.PressedColor = Color.FromArgb(254, 226, 226);
                return;
            }

            if (EsPrimario(clave))
            {
                boton.FillColor = Verde;
                boton.ForeColor = Blanco;
                boton.BorderThickness = 0;
                boton.HoverState.FillColor = VerdeHover;
                boton.HoverState.ForeColor = Blanco;
                boton.PressedColor = VerdeOscuro;
                return;
            }

            boton.FillColor = Blanco;
            boton.ForeColor = Verde;
            boton.BorderColor = BordeVerde;
            boton.BorderThickness = 1;
            boton.HoverState.FillColor = VerdeClaro;
            boton.HoverState.ForeColor = VerdeOscuro;
            boton.HoverState.BorderColor = Verde;
            boton.PressedColor = Color.FromArgb(209, 240, 226);
        }

        private static void EstilizarBotonEstandar(Button boton, bool enMenu)
        {
            if (enMenu)
                return;

            // Fallback sin Region ni bordes negros. Los formularios antiguos se
            // migran a Guna2Button conservando nombres y eventos.
            string textoLimpio = LimpiarTextoBoton(boton.Text);
            if (textoLimpio.Length > 0)
                boton.Text = textoLimpio;

            string clave = (boton.Name + " " + boton.Text).ToLowerInvariant();
            boton.FlatStyle = FlatStyle.Flat;
            boton.UseVisualStyleBackColor = false;
            boton.Cursor = Cursors.Hand;
            boton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            boton.FlatAppearance.BorderSize = 1;
            RedondearControl(boton, RadioBoton);
            PintarBotonEstandar(boton, clave);

            boton.EnabledChanged -= BotonEstandar_EnabledChanged;
            boton.EnabledChanged += BotonEstandar_EnabledChanged;
        }

        private static void BotonEstandar_EnabledChanged(object sender, EventArgs e)
        {
            Button boton = sender as Button;
            if (boton != null)
                PintarBotonEstandar(boton, (boton.Name + " " + boton.Text).ToLowerInvariant());
        }

        private static void PintarBotonEstandar(Button boton, string clave)
        {
            if (!boton.Enabled)
            {
                boton.BackColor = DeshabilitadoFondo;
                boton.ForeColor = DeshabilitadoTexto;
                boton.FlatAppearance.BorderColor = Borde;
                boton.FlatAppearance.MouseOverBackColor = DeshabilitadoFondo;
                boton.FlatAppearance.MouseDownBackColor = DeshabilitadoFondo;
                return;
            }

            if (EsPeligro(clave))
            {
                boton.BackColor = Blanco;
                boton.ForeColor = Peligro;
                boton.FlatAppearance.BorderColor = PeligroBorde;
                boton.FlatAppearance.MouseOverBackColor = PeligroFondo;
                boton.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 226, 226);
                return;
            }

            if (EsPrimario(clave))
            {
                boton.BackColor = Verde;
                boton.ForeColor = Blanco;
                boton.FlatAppearance.BorderColor = Verde;
                boton.FlatAppearance.MouseOverBackColor = VerdeHover;
                boton.FlatAppearance.MouseDownBackColor = VerdeOscuro;
                return;
            }

            boton.BackColor = Blanco;
            boton.ForeColor = Verde;
            boton.FlatAppearance.BorderColor = BordeVerde;
            boton.FlatAppearance.MouseOverBackColor = VerdeClaro;
            boton.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 240, 226);
        }

        private static void EstilizarGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Blanco;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Verde;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Blanco;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Verde;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Blanco;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            if (grid.ColumnHeadersHeight < 38)
                grid.ColumnHeadersHeight = 38;

            if (grid.RowTemplate.Height < 32)
                grid.RowTemplate.Height = 32;

            grid.DefaultCellStyle.BackColor = Blanco;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.DefaultCellStyle.ForeColor = Texto;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 240, 226);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 252, 251);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 240, 226);
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        }

        /// <summary>
        /// Quita iconos emoji/simbolos decorativos del texto de los botones y
        /// normaliza espacios. Conserva letras, digitos, signos como + o &gt; y
        /// cualquier texto funcional del boton.
        /// </summary>
        internal static string LimpiarTextoBoton(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            var sb = new StringBuilder(texto.Length);
            bool espacioPendiente = false;
            foreach (char c in texto)
            {
                if (char.IsHighSurrogate(c) || char.IsLowSurrogate(c))
                    continue;

                UnicodeCategory categoria = CharUnicodeInfo.GetUnicodeCategory(c);
                if (categoria == UnicodeCategory.OtherSymbol ||
                    categoria == UnicodeCategory.PrivateUse ||
                    categoria == UnicodeCategory.Format ||
                    categoria == UnicodeCategory.Surrogate ||
                    c == '\uFE0E' || c == '\uFE0F' || c == '\u20E3')
                    continue;

                if (char.IsWhiteSpace(c) || char.IsControl(c))
                {
                    if (sb.Length > 0)
                        espacioPendiente = true;
                    continue;
                }

                if (espacioPendiente)
                {
                    sb.Append(' ');
                    espacioPendiente = false;
                }
                sb.Append(c);
            }
            return sb.ToString().Trim();
        }

        /// <summary>
        /// Ancho minimo recomendado para un boton con el texto indicado segun la
        /// fuente usada por los botones (Segoe UI 9pt negrita).
        /// </summary>
        internal static int AnchoBoton(string texto, int minimo = 104, int maximo = 320)
        {
            string limpio = LimpiarTextoBoton(texto);
            int anchoTexto;
            using (var fuente = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                anchoTexto = TextRenderer.MeasureText(limpio, fuente, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
            }
            return Math.Max(minimo, Math.Min(maximo, anchoTexto + 44));
        }

        private static bool EsPrimario(string clave)
        {
            return clave.Contains("guardar") ||
                   clave.Contains("grabar") ||
                   clave.Contains("aplicar") ||
                   clave.Contains("aceptar") ||
                   clave.Contains("calcular") ||
                   clave.Contains("buscar") ||
                   clave.Contains("iniciar") ||
                   clave.Contains("agregar") ||
                   clave.Contains("seleccionar");
        }

        private static bool EsPeligro(string clave)
        {
            return clave.Contains("eliminar") ||
                   clave.Contains("quitar") ||
                   clave.Contains("anular") ||
                   clave.Contains("borrar");
        }

        private static void RedondearControl(Control control, int radio)
        {
            Action aplicarRegion = () =>
            {
                if (control.IsDisposed || control.Width <= 1 || control.Height <= 1)
                    return;

                Rectangle rect = new Rectangle(0, 0, control.Width, control.Height);
                int diametro = Math.Min(radio * 2, Math.Min(rect.Width, rect.Height));
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(rect.X, rect.Y, diametro, diametro, 180, 90);
                    path.AddArc(rect.Right - diametro, rect.Y, diametro, diametro, 270, 90);
                    path.AddArc(rect.Right - diametro, rect.Bottom - diametro, diametro, diametro, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - diametro, diametro, diametro, 90, 90);
                    path.CloseFigure();

                    Region anterior = control.Region;
                    control.Region = new Region(path);
                    if (anterior != null)
                        anterior.Dispose();
                }
            };

            aplicarRegion();
            control.SizeChanged += (s, e) => aplicarRegion();
        }

        private static void AjustarFuente(Control control)
        {
            Font fuente = control.Font;
            if (fuente == null || fuente.Name.StartsWith("Segoe UI", StringComparison.OrdinalIgnoreCase))
                return;

            control.Font = new Font("Segoe UI", Math.Max(9F, fuente.Size), fuente.Style);
        }
    }

    /// <summary>
    /// Distribución en cuadrícula para los formularios de operaciones. Los
    /// controles conservan sus nombres y eventos; solo cambia su presentación.
    /// </summary>
    internal static class UiFormulario
    {
        public static void Organizar(Control contenedor, params Control[][][] filas)
        {
            OrganizarConPesos(contenedor, null, filas);
        }

        public static void OrganizarConPesos(Control contenedor, float[] pesos, params Control[][][] filas)
        {
            if (contenedor == null || filas == null || filas.Length == 0)
                return;

            int columnas = filas.Max(f => f == null ? 0 : f.Length);
            if (columnas == 0)
                return;

            // Alturas preferidas de las tarjetas antes de que el diseño las
            // adapte a la celda: permiten volver a su tamaño cuando se muestran.
            var alturasPreferidas = new Dictionary<Control, int>();
            foreach (Control[][] fila in filas)
            {
                if (fila == null)
                    continue;
                foreach (Control[] definicion in fila)
                {
                    if (definicion == null || definicion.Length != 1)
                        continue;
                    Control control = definicion[0];
                    if (control is Guna2Panel && !alturasPreferidas.ContainsKey(control))
                        alturasPreferidas[control] = control.Height;
                }
            }

            var tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = columnas,
                RowCount = filas.Length,
                Padding = new Padding(8, 3, 8, 5),
                AutoScroll = true,
                Tag = new object[] { filas, alturasPreferidas }
            };

            ScrollableControl desplazable = contenedor as ScrollableControl;
            if (desplazable != null)
                desplazable.AutoScroll = true;

            for (int c = 0; c < columnas; c++)
                tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columnas));

            // Las filas de campos usan una altura fija para que los controles
            // no se estiren ni se aplasten. Solo la fila de la cuadrícula (si
            // existe) ocupa el espacio restante.
            for (int f = 0; f < filas.Length; f++)
            {
                bool hayCuadricula;
                int alto = CalcularAltoFila(filas[f], alturasPreferidas, out hayCuadricula);

                if (hayCuadricula)
                    tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                else
                    tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Max(8, alto)));
            }

            for (int f = 0; f < filas.Length; f++)
            {
                if (filas[f] == null)
                    continue;

                for (int c = 0; c < filas[f].Length; c++)
                {
                    Control[] definicion = filas[f][c] ?? new Control[0];
                    if (definicion.Length == 0)
                        continue;

                    var zona = new Panel
                    {
                        Dock = DockStyle.Fill,
                        BackColor = Color.Transparent,
                        // Sin margen vertical: la etiqueta (20 px) y el campo
                        // (35 px) deben caber exactos en la fila de 55 px para
                        // que el borde inferior del campo no quede recortado.
                        Margin = new Padding(5, 0, 5, 0)
                    };

                    if (definicion.Length >= 2 && definicion[0] is Label)
                    {
                        Label etiqueta = (Label)definicion[0];
                        Control campo = definicion[1];
                        etiqueta.AutoSize = false;
                        etiqueta.Dock = DockStyle.Top;
                        etiqueta.Height = 24;
                        etiqueta.TextAlign = ContentAlignment.MiddleLeft;
                        etiqueta.ForeColor = UiTheme.Texto;
                        etiqueta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                        // El campo conserva una altura fija aunque la fila sea
                        // más alta por otro control (por ejemplo, un aviso).
                        var hostCampo = new Panel
                        {
                            Dock = DockStyle.Top,
                            Height = 36,
                            BackColor = Color.Transparent,
                            Margin = new Padding(0)
                        };
                        campo.Dock = DockStyle.Fill;
                        campo.Margin = new Padding(0);
                        hostCampo.Controls.Add(campo);
                        zona.Controls.Add(hostCampo);
                        zona.Controls.Add(etiqueta);
                    }
                    else if (definicion.Length == 1 && definicion[0] != null)
                    {
                        Control campo = definicion[0];
                        campo.Margin = new Padding(0);

                        if (campo is Guna2Button)
                        {
                            AnclarBoton(zona, (Guna2Button)campo);
                        }
                        else if (campo is Guna2ToggleSwitch)
                        {
                            var interruptor = (Guna2ToggleSwitch)campo;
                            interruptor.Dock = DockStyle.None;
                            interruptor.Anchor = AnchorStyles.Left;
                            interruptor.Size = new Size(46, 24);
                            interruptor.Left = 0;
                            interruptor.Top = 3;
                            zona.Controls.Add(interruptor);
                            zona.Resize += (s, e) =>
                            {
                                if (zona.IsDisposed || interruptor.IsDisposed)
                                    return;
                                interruptor.Left = 0;
                                interruptor.Top = Math.Max(0, (zona.ClientSize.Height - interruptor.Height) / 2);
                            };
                        }
                        else if (campo is CheckBox || campo is Guna2CheckBox)
                        {
                            campo.Dock = DockStyle.Fill;
                            if (campo is Guna2CheckBox)
                            {
                                ((Guna2CheckBox)campo).AutoSize = false;
                                ((Guna2CheckBox)campo).TextAlign = ContentAlignment.MiddleLeft;
                            }
                            else
                            {
                                ((CheckBox)campo).AutoSize = false;
                                ((CheckBox)campo).TextAlign = ContentAlignment.MiddleLeft;
                            }
                            zona.Controls.Add(campo);
                        }
                        else
                        {
                            campo.Dock = DockStyle.Fill;
                            if (campo is Label)
                            {
                                ((Label)campo).AutoSize = false;
                                ((Label)campo).TextAlign = ContentAlignment.MiddleLeft;
                            }
                            zona.Controls.Add(campo);
                        }
                    }

                    // Una fila con un solo contenido que es un título o una
                    // cuadrícula ocupa todo el ancho disponible.
                    int celdasConContenido = filas[f].Count(d => d != null && d.Length > 0);
                    bool esTitulo = definicion.Length == 1 && definicion[0] is Label;
                    bool esCuadricula = definicion.Length == 1 && definicion[0] is DataGridView;
                    bool esPanelContenedor = definicion.Length == 1 &&
                                             (definicion[0] is Panel || definicion[0] is Guna2Panel);
                    if (celdasConContenido == 1 && columnas > 1 && (esTitulo || esCuadricula || esPanelContenedor))
                        tabla.SetColumnSpan(zona, columnas);

                    tabla.Controls.Add(zona, c, f);
                }
            }

            contenedor.Controls.Add(tabla);
            tabla.BringToFront();
        }

        // Recalcula las alturas de fila cuando una tarjeta (Guna2Panel) cambia
        // de visibilidad y debe ocupar o liberar espacio en la cuadrícula.
        public static void Refrescar(Control contenedor)
        {
            if (contenedor == null)
                return;

            foreach (Control hijo in contenedor.Controls)
            {
                TableLayoutPanel tabla = hijo as TableLayoutPanel;
                if (tabla == null)
                    continue;

                object[] datos = tabla.Tag as object[];
                if (datos == null || datos.Length < 2)
                    continue;

                Control[][][] filas = datos[0] as Control[][][];
                Dictionary<Control, int> alturas = datos[1] as Dictionary<Control, int>;
                if (filas == null || filas.Length != tabla.RowStyles.Count)
                    continue;

                for (int f = 0; f < filas.Length; f++)
                {
                    bool hayCuadricula;
                    int alto = CalcularAltoFila(filas[f], alturas, out hayCuadricula);
                    if (!hayCuadricula && tabla.RowStyles[f].SizeType == SizeType.Absolute)
                        tabla.RowStyles[f].Height = Math.Max(8, alto);
                }
            }

            contenedor.PerformLayout();
        }

        private static int CalcularAltoFila(Control[][] fila, Dictionary<Control, int> alturasPreferidas, out bool hayCuadricula)
        {
            hayCuadricula = false;
            int alto = 0;

            if (fila == null)
                return alto;

            foreach (Control[] definicion in fila)
            {
                if (definicion == null || definicion.Length == 0)
                    continue;

                if (definicion.Length >= 2 && definicion[0] is Label)
                {
                    // Etiqueta arriba (24 px) y campo abajo (36 px), con un
                    // peque�o margen inferior para que no se toquen las filas.
                    alto = Math.Max(alto, 64);
                    continue;
                }

                Control control = definicion[0];
                if (control == null)
                    continue;

                // Una tarjeta oculta no debe reservar altura.
                if (control is Guna2Panel && !control.Visible)
                    continue;

                if (control is DataGridView)
                    hayCuadricula = true;
                else if (control is Guna2Button)
                    alto = Math.Max(alto, 44);
                else if (control is Label)
                    alto = Math.Max(alto, 30);
                else if (control is CheckBox || control is Guna2CheckBox || control is Guna2ToggleSwitch)
                    alto = Math.Max(alto, 30);
                else if (control is Guna2Panel)
                {
                    int preferido = control.Height;
                    if (alturasPreferidas != null && alturasPreferidas.ContainsKey(control))
                        preferido = alturasPreferidas[control];
                    alto = Math.Max(alto, Math.Min(96, Math.Max(64, preferido)));
                }
                else if (control is Panel || control is GroupBox)
                    alto = Math.Max(alto, 64);
                else
                    alto = Math.Max(alto, 42);
            }

            return alto;
        }

        private static void AnclarBoton(Panel zona, Guna2Button boton)
        {
            boton.Dock = DockStyle.None;
            boton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            boton.Height = UiTheme.AltoBoton;
            int anchoTexto = UiTheme.AnchoBoton(boton.Text, 112, 240);
            boton.Width = Math.Max(Math.Max(112, Math.Min(160, boton.Width)), anchoTexto);
            Action ubicar = () =>
            {
                if (zona.IsDisposed || boton.IsDisposed)
                    return;
                boton.Left = Math.Max(0, zona.ClientSize.Width - boton.Width);
                boton.Top = Math.Max(0, (zona.ClientSize.Height - boton.Height) / 2);
            };
            ubicar();
            zona.Resize += (s, e) => ubicar();
            zona.Controls.Add(boton);
        }
    }
}
