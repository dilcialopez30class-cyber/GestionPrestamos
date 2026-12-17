using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace GestionPrestamos
{
    /// <summary>
    /// Plantilla visual reutilizable. Reorganiza los controles existentes sin
    /// reemplazarlos, de modo que nombres, eventos, enlaces y validaciones siguen
    /// siendo los mismos. FrmLogin nunca pasa por esta clase.
    /// </summary>
    internal static class UiPantallas
    {
        private const string Marca = "UiPantallas.Aplicado";

        internal static void Aplicar(Form formulario)
        {
            if (formulario == null || formulario is FrmLogin || ReferenceEquals(formulario.Tag, Marca))
                return;

            formulario.Tag = Marca;
            formulario.Font = new Font("Segoe UI", 9F);
            formulario.BackColor = UiTheme.Fondo;

            if (formulario is FrmMenuPrincipal)
            {
                ConfigurarMenu(formulario);
                return;
            }

            if (formulario is FrmClientes)
            {
                ConfigurarEncabezado(formulario, Buscar(formulario, "pnlTopHeader"));
                return;
            }

            if (formulario is FormBuscarPrestamoSimple)
            {
                OrganizarBuscarPrestamo(formulario);
                return;
            }

            Control encabezado = Buscar(formulario, "pnlTop", "pnlHeader", "panel2", "pnlTopHeader");
            ConfigurarEncabezado(formulario, encabezado);

            if (formulario is FrmBuscarCliente)
            {
                OrganizarBuscarCliente(formulario, encabezado);
                return;
            }

            Control contenido = Buscar(formulario, "pnlContenido");
            DataGridView gridMantenimiento = Buscar(formulario, "dgvLista") as DataGridView;
            if (contenido != null && gridMantenimiento != null && encabezado != null)
            {
                OrganizarMantenimiento(formulario, contenido, gridMantenimiento);
                return;
            }

            Guna2Panel filtros = Buscar(formulario, "pnlFiltrosCard") as Guna2Panel;
            if (filtros != null)
            {
                OrganizarConsulta(formulario, filtros, encabezado);
                return;
            }

            if (EsOperacion(formulario))
                OrganizarOperacion(formulario, encabezado);
        }

        private static bool EsOperacion(Form formulario)
        {
            return formulario is FrmAperturaPrestamo || formulario is FormAmortizacion ||
                   formulario is FormRecibosIngreso || formulario is FormRenovacionPrestamo;
        }

        private static Control Buscar(Control raiz, params string[] nombres)
        {
            if (raiz == null)
                return null;
            foreach (string nombre in nombres)
            {
                Control[] encontrados = raiz.Controls.Find(nombre, true);
                if (encontrados.Length > 0)
                    return encontrados[0];
            }
            return null;
        }

        private static void ConfigurarMenu(Form formulario)
        {
            Control sidebar = Buscar(formulario, "pnlSidebar");
            if (sidebar != null)
            {
                sidebar.Width = 280;
                sidebar.BackColor = UiTheme.VerdeOscuro;
                Guna2Panel guna = sidebar as Guna2Panel;
                if (guna != null) guna.FillColor = UiTheme.VerdeOscuro;
            }

            Control contenido = Buscar(formulario, "pnlContenido");
            if (contenido != null)
            {
                contenido.BackColor = UiTheme.Fondo;
                contenido.Padding = new Padding(10);
                ((Panel)contenido).AutoScroll = false;
            }

            Control logo = Buscar(formulario, "pnlLogo");
            if (logo != null) logo.BackColor = UiTheme.VerdeOscuro;
            Control pie = Buscar(formulario, "pnlPieUsuario");
            if (pie != null) pie.BackColor = UiTheme.VerdeOscuro;
            Control menu = Buscar(formulario, "flpMenu");
            if (menu != null)
            {
                menu.BackColor = UiTheme.VerdeOscuro;
                ((FlowLayoutPanel)menu).AutoScroll = true;
            }

            Control encabezado = Buscar(formulario, "pnlHeader");
            if (encabezado != null)
            {
                encabezado.Height = 76;
                encabezado.BackColor = UiTheme.Verde;
            }
        }

        private static void ConfigurarEncabezado(Form formulario, Control encabezado)
        {
            if (encabezado == null)
                return;

            encabezado.Dock = DockStyle.Top;
            encabezado.Height = formulario is FrmClientes ? 88 : 86;
            encabezado.BackColor = UiTheme.Verde;
            Guna2Panel guna = encabezado as Guna2Panel;
            if (guna != null)
            {
                guna.FillColor = UiTheme.Verde;
                guna.BorderRadius = UiTheme.RadioTarjeta;
                guna.BorderThickness = 0;
            }

            Label titulo = Buscar(encabezado, "lblTitulo", "label1", "lblTituloHeader", "lblModuloTitulo") as Label;
            Label subtitulo = Buscar(encabezado, "lblSubtituloHeader", "lblSistemaHeader", "uiSubtituloHeader") as Label;
            Label icono = Buscar(encabezado, "lblIcono", "uiIconoHeader", "uiIconoClientes") as Label;

            // Respaldo: algunos formularios crearon su etiqueta de titulo sin
            // asignarle un Name. Se toma la etiqueta de mayor tamano distinta
            // del subtitulo y del icono para que nunca quede debajo del icono.
            if (titulo == null)
            {
                titulo = encabezado.Controls.OfType<Label>()
                    .Where(l => !ReferenceEquals(l, subtitulo) && !ReferenceEquals(l, icono) &&
                                l.Name.IndexOf("Icono", StringComparison.OrdinalIgnoreCase) < 0 &&
                                l.Name.IndexOf("Fecha", StringComparison.OrdinalIgnoreCase) < 0 &&
                                l.Name.IndexOf("Subtitulo", StringComparison.OrdinalIgnoreCase) < 0 &&
                                !string.IsNullOrWhiteSpace(l.Text))
                    .OrderByDescending(l => l.Font.SizeInPoints)
                    .FirstOrDefault();
            }

            if (icono == null)
            {
                icono = new Label
                {
                    Name = "uiIconoHeader",
                    AutoSize = false,
                    Size = new Size(44, 44),
                    Font = new Font("Segoe UI Symbol", 20F, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent
                };
                encabezado.Controls.Add(icono);
            }
            icono.Text = IconoPara(formulario);
            icono.ForeColor = UiTheme.Blanco;
            icono.SetBounds(18, 20, 44, 44);

            if (titulo != null)
            {
                titulo.AutoSize = false;
                titulo.AutoEllipsis = true;
                titulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                titulo.ForeColor = UiTheme.Blanco;
                titulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            }

            if (subtitulo == null)
            {
                subtitulo = new Label
                {
                    Name = "uiSubtituloHeader",
                    AutoSize = false,
                    Font = new Font("Segoe UI", 9F),
                    BackColor = Color.Transparent
                };
                encabezado.Controls.Add(subtitulo);
            }
            if (string.IsNullOrWhiteSpace(subtitulo.Text) || subtitulo.Name == "uiSubtituloHeader")
                subtitulo.Text = DescripcionPara(formulario);
            subtitulo.AutoEllipsis = true;
            subtitulo.ForeColor = Color.FromArgb(221, 239, 232);
            subtitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Action ajustar = () =>
            {
                if (encabezado.IsDisposed) return;
                int derecha = 20;
                if (formulario is FrmMenuPrincipal)
                {
                    Control fecha = Buscar(encabezado, "lblFechaHeader");
                    if (fecha != null) derecha += fecha.Width;
                }
                else if (formulario is FrmClientes)
                {
                    Control actualizar = Buscar(encabezado, "btnActualizar");
                    if (actualizar != null) derecha += actualizar.Width + 14;
                }
                int ancho = Math.Max(160, encabezado.ClientSize.Width - 76 - derecha - 12);
                if (titulo != null && !titulo.IsDisposed) titulo.SetBounds(74, 9, ancho, 34);
                subtitulo.SetBounds(76, 46, ancho, 23);
            };
            encabezado.Resize += (s, e) => ajustar();
            ajustar();
        }

        private static string IconoPara(Form formulario)
        {
            if (formulario is FrmClientes || formulario is FrmBuscarCliente || formulario is FormConsultasCliente)
                return "♙";
            if (formulario is FrmUsuarios || formulario is FormConsultaUsuarios) return "♙";
            if (formulario is FrmAperturaPrestamo || formulario is FormConsultaPrestamos) return "▤";
            if (formulario is FormAmortizacion || formulario is FormConsultaCuotas) return "▦";
            if (formulario is FormRecibosIngreso || formulario is FormConsultaRecibos) return "▧";
            if (formulario is FormRenovacionPrestamo || formulario is FormConsultaRenovaciones) return "↻";
            if (formulario is FrmNacionalidades) return "◎";
            if (formulario is FrmTiposDocumento) return "▣";
            if (formulario is FrmTiposPlazo) return "◷";
            if (formulario is FrmTiposAmortizacion) return "≋";
            if (formulario is FrmTiposPrestamo || formulario is FormConsultaTiposPrestamos) return "◆";
            if (formulario is FormConsultaCarteraMora) return "⚠";
            if (formulario is FrmMenuPrincipal) return "⌂";
            return "🔍";
        }

        private static string DescripcionPara(Form formulario)
        {
            if (formulario is FrmClientes) return "Registre, modifique y administre la información de sus clientes";
            if (formulario is FrmBuscarCliente) return "Localice un cliente por nombre o documento y selecciónelo";
            if (formulario is FormBuscarPrestamoSimple) return "Consulte los préstamos y seleccione un registro";
            if (formulario is FrmAperturaPrestamo) return "Registre un préstamo y revise su tabla de amortización";
            if (formulario is FormAmortizacion) return "Simule cuotas, intereses, seguros y balances";
            if (formulario is FormRecibosIngreso) return "Aplique pagos y consulte las cuotas del préstamo";
            if (formulario is FormRenovacionPrestamo) return "Consolide préstamos anteriores y calcule el desembolso";
            if (formulario is FormConsultaRecibos) return "Consulte recibos y utilice las opciones de impresión y envío";
            if (formulario is FormConsultaCarteraMora) return "Analice los préstamos con cuotas vencidas";
            if (formulario is FormConsultaCuotas) return "Consulte el detalle de cuotas, pagos y balances";
            if (formulario is FormConsultaPrestamos) return "Filtre la cartera y revise el estado de cada préstamo";
            if (formulario is FormConsultaRenovaciones) return "Revise el historial de renovaciones registradas";
            if (formulario is FormConsultaGarantes) return "Consulte los garantes asociados a los clientes";
            if (formulario is FormConsultaUsuarios) return "Consulte las cuentas y el estado de los usuarios";
            if (formulario is FormConsultaTiposPrestamos) return "Consulte el catálogo de tipos de préstamo";
            if (formulario is FormConsultasCliente) return "Busque clientes por nombre o número de documento";
            if (formulario is FrmUsuarios) return "Administre cuentas, roles y credenciales de acceso";
            if (formulario is FrmNacionalidades) return "Administre el catálogo de nacionalidades";
            if (formulario is FrmTiposDocumento) return "Administre documentos, longitudes y máscaras";
            if (formulario is FrmTiposPlazo) return "Administre los períodos utilizados en los préstamos";
            if (formulario is FrmTiposAmortizacion) return "Administre los métodos de amortización";
            if (formulario is FrmTiposPrestamo) return "Administre el catálogo de productos de préstamo";
            return "Consulte y administre la información del sistema";
        }

        // ------------------------------------------------------------------
        // Mantenimientos
        // ------------------------------------------------------------------
        private static void OrganizarMantenimiento(Form formulario, Control contenido, DataGridView grid)
        {
            if (formulario.TopLevel)
                formulario.MinimumSize = new Size(900, 620);

            var tarjetas = contenido.Controls.OfType<Guna2Panel>().ToList();
            var botones = contenido.Controls.OfType<Guna2Button>().OrderBy(b => b.TabIndex).ToList();
            contenido.Controls.Clear();
            contenido.Dock = DockStyle.Fill;
            contenido.BackColor = UiTheme.Fondo;

            int altoCampos = 0;
            foreach (Guna2Panel tarjeta in tarjetas)
            {
                int columnas = tarjetas.Count > 1 ? 2 : (ContarCampos(tarjeta) >= 5 ? 3 : 2);
                altoCampos = Math.Max(altoCampos, PrepararTarjetaCampos(tarjeta, columnas));
            }
            altoCampos = Math.Max(100, altoCampos + 8);

            var tabla = CrearTablaBase(3);
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, altoCampos));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Control zonaCampos;
            if (tarjetas.Count == 1)
            {
                var host = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
                CentrarTarjeta(host, tarjetas[0], 920);
                zonaCampos = host;
            }
            else
            {
                var doble = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.Transparent,
                    ColumnCount = tarjetas.Count,
                    RowCount = 1,
                    Margin = new Padding(0)
                };
                for (int i = 0; i < tarjetas.Count; i++)
                {
                    doble.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / tarjetas.Count));
                    tarjetas[i].Dock = DockStyle.Fill;
                    tarjetas[i].Margin = new Padding(i == 0 ? 0 : 6, 0, i == tarjetas.Count - 1 ? 0 : 6, 0);
                    doble.Controls.Add(tarjetas[i], i, 0);
                }
                doble.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                zonaCampos = doble;
            }
            tabla.Controls.Add(zonaCampos, 0, 0);
            tabla.Controls.Add(CrearBarraAcciones(botones.Cast<Control>().ToList(), false), 0, 1);
            tabla.Controls.Add(CrearTarjetaGrid(grid, "Registros", true), 0, 2);
            contenido.Controls.Add(tabla);
        }

        private static int ContarCampos(Control tarjeta)
        {
            return ObtenerPares(tarjeta).Count;
        }

        private static int PrepararTarjetaCampos(Guna2Panel tarjeta, int columnas)
        {
            List<Control[]> pares = ObtenerPares(tarjeta);
            Label titulo = tarjeta.Controls.OfType<Label>().FirstOrDefault(l => l.Name.IndexOf("Titulo", StringComparison.OrdinalIgnoreCase) >= 0);
            Label nota = tarjeta.Controls.OfType<Label>().FirstOrDefault(l => l.Name.IndexOf("Nota", StringComparison.OrdinalIgnoreCase) >= 0);
            Label iconoEstado = Buscar(tarjeta, "lblEstadoIcono") as Label;

            tarjeta.Controls.Clear();
            tarjeta.AutoScroll = true;
            tarjeta.Padding = new Padding(12);
            tarjeta.Margin = new Padding(0);

            if (titulo != null)
            {
                titulo.Dock = DockStyle.Top;
                titulo.Height = 28;
                titulo.AutoSize = false;
                titulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                titulo.ForeColor = UiTheme.VerdeOscuro;
                titulo.TextAlign = ContentAlignment.MiddleLeft;
                tarjeta.Controls.Add(titulo);
            }
            if (nota != null)
            {
                nota.Dock = DockStyle.Bottom;
                nota.Height = 56;
                nota.AutoSize = false;
                nota.AutoEllipsis = false;
                nota.ForeColor = UiTheme.TextoSecundario;
                nota.TextAlign = ContentAlignment.MiddleLeft;
                tarjeta.Controls.Add(nota);
            }

            int filas = Math.Max(1, (int)Math.Ceiling(pares.Count / (double)Math.Max(1, columnas)));
            var tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = columnas,
                RowCount = filas,
                Padding = new Padding(2),
                AutoScroll = true
            };
            for (int c = 0; c < columnas; c++)
                tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columnas));
            for (int f = 0; f < filas; f++)
                tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));

            for (int i = 0; i < pares.Count; i++)
            {
                Label etiqueta = pares[i][0] as Label;
                Control campo = pares[i][1];
                Panel zona = CrearCampo(etiqueta, campo);
                if (etiqueta != null && etiqueta.Name.IndexOf("Estado", StringComparison.OrdinalIgnoreCase) >= 0 && iconoEstado != null)
                {
                    iconoEstado.Visible = false; // el estado ya se expresa en el propio selector
                }
                tabla.Controls.Add(zona, i % columnas, i / columnas);
            }

            tarjeta.Controls.Add(tabla);
            tabla.BringToFront();
            return filas * 64 + (titulo != null ? 28 : 0) + (nota != null ? 56 : 0) + 26;
        }

        private static List<Control[]> ObtenerPares(Control tarjeta)
        {
            var resultado = new List<Control[]>();
            var campos = tarjeta.Controls.OfType<Control>().Where(EsCampo).ToList();
            foreach (Label etiqueta in tarjeta.Controls.OfType<Label>().OrderBy(l => l.TabIndex))
            {
                if (etiqueta.Name.IndexOf("Icono", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    etiqueta.Name.IndexOf("Titulo", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    etiqueta.Name.IndexOf("Nota", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    etiqueta.Name.IndexOf("Prefijo", StringComparison.OrdinalIgnoreCase) >= 0)
                    continue;

                string sufijo = etiqueta.Name.StartsWith("lbl", StringComparison.OrdinalIgnoreCase) ? etiqueta.Name.Substring(3) : "";
                Control campo = campos.FirstOrDefault(c => c.Name.EndsWith(sufijo, StringComparison.OrdinalIgnoreCase));
                if (campo == null && sufijo.Length > 0)
                    campo = campos.FirstOrDefault(c => string.Equals(c.Name, "txt" + sufijo, StringComparison.OrdinalIgnoreCase) ||
                                                       string.Equals(c.Name, "cmb" + sufijo, StringComparison.OrdinalIgnoreCase));
                if (campo != null)
                    resultado.Add(new Control[] { etiqueta, campo });
            }
            return resultado;
        }

        private static bool EsCampo(Control control)
        {
            return control is Guna2TextBox || control is Guna2ComboBox || control is Guna2DateTimePicker ||
                   control is Guna2NumericUpDown || control is TextBox || control is ComboBox ||
                   control is DateTimePicker || control is NumericUpDown;
        }

        // ------------------------------------------------------------------
        // Consultas y reportes
        // ------------------------------------------------------------------
        private static void OrganizarConsulta(Form formulario, Guna2Panel filtros, Control encabezado)
        {
            Control padre = filtros.Parent;
            DataGridView grid = padre.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid == null)
                grid = Buscar(padre, "dgv", "dgvPrestamos", "dgvClientes", "dataGridView1") as DataGridView;
            if (grid == null)
                return;

            if (formulario.TopLevel)
                formulario.MinimumSize = new Size(900, 620);

            var acciones = padre.Controls.OfType<Control>()
                .Where(c => (c is Guna2Button || c is Button) && !ReferenceEquals(c, grid))
                .OrderBy(c => c.TabIndex).ToList();
            padre.Controls.Clear();
            if (encabezado != null)
            {
                encabezado.Dock = DockStyle.Top;
                padre.Controls.Add(encabezado);
            }

            PrepararFiltros(filtros);
            var cuerpo = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.Fondo };
            var tabla = CrearTablaBase(acciones.Count > 0 ? 3 : 2);
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tabla.Controls.Add(filtros, 0, 0);
            filtros.Dock = DockStyle.Fill;
            filtros.Margin = new Padding(0, 0, 0, 10);
            tabla.Controls.Add(CrearTarjetaGrid(grid, "Resultados", false), 0, 1);
            if (acciones.Count > 0)
            {
                tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                tabla.Controls.Add(CrearBarraAcciones(acciones, false), 0, 2);
            }
            cuerpo.Controls.Add(tabla);
            padre.Controls.Add(cuerpo);
            cuerpo.BringToFront();
        }

        private static void PrepararFiltros(Guna2Panel filtros)
        {
            var entradas = filtros.Controls.OfType<Control>().Where(EsCampo).OrderBy(c => c.Left).ToList();
            var etiquetas = filtros.Controls.OfType<Label>().ToList();
            var botones = filtros.Controls.OfType<Control>().Where(c => c is Guna2Button || c is Button)
                .OrderBy(c => c.Left).ToList();
            var pares = new List<Control[]>();

            foreach (Control entrada in entradas)
            {
                Label etiqueta = etiquetas
                    .Where(l => l.Bottom <= entrada.Top + 14)
                    .OrderBy(l => Math.Abs(l.Left - entrada.Left) * 3 + Math.Max(0, entrada.Top - l.Bottom))
                    .FirstOrDefault();
                if (etiqueta != null)
                {
                    etiquetas.Remove(etiqueta);
                    pares.Add(new Control[] { etiqueta, entrada });
                }
                else
                {
                    pares.Add(new Control[] { CrearEtiqueta("Filtro"), entrada });
                }
            }

            filtros.Controls.Clear();
            filtros.AutoScroll = true;
            int totalColumnas = Math.Max(1, pares.Count + botones.Count);
            var tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = totalColumnas,
                RowCount = 1,
                Padding = new Padding(10, 8, 10, 8),
                Margin = new Padding(0)
            };
            foreach (Control[] par in pares)
                tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / Math.Max(1, pares.Count)));
            foreach (Control boton in botones)
                tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, botones.Count > 1 ? 126 : 132));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            int columna = 0;
            foreach (Control[] par in pares)
                tabla.Controls.Add(CrearCampo(par[0] as Label, par[1]), columna++, 0);
            foreach (Control boton in botones)
            {
                var zona = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(5, 22, 5, 0) };
                boton.Dock = DockStyle.Fill;
                boton.Height = UiTheme.AltoBoton;
                boton.Margin = new Padding(0);
                zona.Controls.Add(boton);
                tabla.Controls.Add(zona, columna++, 0);
            }
            filtros.Controls.Add(tabla);
        }

        private static void OrganizarBuscarCliente(Form formulario, Control encabezado)
        {
            Control contenido = Buscar(formulario, "pnlContenido");
            var grid = Buscar(contenido, "dgvClientes") as DataGridView;
            var texto = Buscar(contenido, "txtBuscar") as Guna2TextBox;
            var buscar = Buscar(contenido, "btnBuscar") as Guna2Button;
            var seleccionar = Buscar(contenido, "btnSeleccionar") as Guna2Button;
            var cancelar = Buscar(contenido, "btnCancelar") as Guna2Button;
            if (contenido == null || grid == null || texto == null)
                return;

            contenido.Controls.Clear();
            var filtros = new Guna2Panel { Name = "uiCardFiltros", FillColor = UiTheme.Blanco };
            var etiqueta = CrearEtiqueta("Nombre o documento");
            filtros.Controls.Add(etiqueta);
            filtros.Controls.Add(texto);
            if (buscar != null) filtros.Controls.Add(buscar);
            PrepararFiltros(filtros);

            var tabla = CrearTablaBase(3);
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            filtros.Dock = DockStyle.Fill;
            filtros.Margin = new Padding(0, 0, 0, 10);
            tabla.Controls.Add(filtros, 0, 0);
            tabla.Controls.Add(CrearTarjetaGrid(grid, "Clientes encontrados", false), 0, 1);
            tabla.Controls.Add(CrearBarraAcciones(new Control[] { seleccionar, cancelar }.Where(c => c != null).ToList(), true), 0, 2);
            contenido.Controls.Add(tabla);
            if (formulario.TopLevel) formulario.MinimumSize = new Size(760, 520);
        }

        private static void OrganizarBuscarPrestamo(Form formulario)
        {
            var grid = Buscar(formulario, "dgv") as DataGridView;
            Control texto = Buscar(formulario, "txtFiltro");
            Control buscar = Buscar(formulario, "btnBuscar");
            Control seleccionar = Buscar(formulario, "btnSeleccionar");
            Label etiqueta = Buscar(formulario, "lblFiltro") as Label;
            if (grid == null || texto == null)
                return;

            formulario.Controls.Clear();
            var encabezado = new Guna2Panel { Name = "pnlTop", Dock = DockStyle.Top, FillColor = UiTheme.Verde };
            var titulo = new Label { Name = "lblTitulo", Text = "Buscar préstamo" };
            encabezado.Controls.Add(titulo);
            formulario.Controls.Add(encabezado);
            ConfigurarEncabezado(formulario, encabezado);

            var contenido = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.Fondo };
            var filtros = new Guna2Panel { Name = "uiCardFiltros", FillColor = UiTheme.Blanco };
            filtros.Controls.Add(etiqueta ?? CrearEtiqueta("Préstamo o cliente"));
            filtros.Controls.Add(texto);
            if (buscar != null) filtros.Controls.Add(buscar);
            PrepararFiltros(filtros);

            var tabla = CrearTablaBase(3);
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            filtros.Dock = DockStyle.Fill;
            filtros.Margin = new Padding(0, 0, 0, 10);
            tabla.Controls.Add(filtros, 0, 0);
            tabla.Controls.Add(CrearTarjetaGrid(grid, "Préstamos encontrados", false), 0, 1);
            if (seleccionar != null)
                tabla.Controls.Add(CrearBarraAcciones(new List<Control> { seleccionar }, true), 0, 2);
            contenido.Controls.Add(tabla);
            formulario.Controls.Add(contenido);
            contenido.BringToFront();
            formulario.ClientSize = new Size(820, 560);
            formulario.MinimumSize = new Size(720, 500);
            formulario.BackColor = UiTheme.Fondo;
        }

        // ------------------------------------------------------------------
        // Operaciones
        // ------------------------------------------------------------------
        private static void OrganizarOperacion(Form formulario, Control encabezado)
        {
            if (formulario.TopLevel)
                formulario.MinimumSize = new Size(980, 680);
            formulario.Padding = new Padding(14);
            formulario.BackColor = UiTheme.Fondo;

            foreach (UiCardPanel tarjeta in formulario.Controls.OfType<UiCardPanel>())
            {
                tarjeta.FillColor = UiTheme.Blanco;
                tarjeta.BorderColor = UiTheme.Borde;
                tarjeta.BorderRadius = UiTheme.RadioTarjeta;
            }

            DataGridView grid = formulario.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid != null)
            {
                formulario.Controls.Remove(grid);
                Guna2Panel tarjeta = CrearTarjetaGrid(grid,
                    formulario is FormRenovacionPrestamo ? "Movimientos" : "Tabla de cuotas", false);
                tarjeta.Dock = DockStyle.Fill;
                tarjeta.Margin = new Padding(0, 10, 0, 0);
                formulario.Controls.Add(tarjeta);
                formulario.Controls.SetChildIndex(tarjeta, 0);
            }

            Control resumen = Buscar(formulario, "pnlResumen");
            if (resumen != null)
            {
                resumen.BackColor = UiTheme.Blanco;
                resumen.Height = 48;
                resumen.Padding = new Padding(8, 0, 8, 0);
            }
        }

        // ------------------------------------------------------------------
        // Componentes de composición
        // ------------------------------------------------------------------
        private static TableLayoutPanel CrearTablaBase(int filas)
        {
            var tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = filas,
                Padding = new Padding(16),
                Margin = new Padding(0)
            };
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return tabla;
        }

        private static Panel CrearCampo(Label etiqueta, Control campo)
        {
            var zona = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(6, 0, 6, 0)
            };
            etiqueta.AutoSize = false;
            etiqueta.Dock = DockStyle.Top;
            etiqueta.Height = 24;
            etiqueta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etiqueta.ForeColor = UiTheme.Texto;
            etiqueta.TextAlign = ContentAlignment.MiddleLeft;
            etiqueta.AutoEllipsis = true;

            var host = new Panel { Dock = DockStyle.Top, Height = UiTheme.AltoCampo, BackColor = Color.Transparent };
            campo.Dock = DockStyle.Fill;
            campo.Height = UiTheme.AltoCampo;
            campo.Margin = new Padding(0);

            int ancho = AnchoPreferido(campo.Name);
            if (ancho > 0)
            {
                campo.Dock = DockStyle.None;
                campo.Anchor = AnchorStyles.Left | AnchorStyles.Top;
                campo.Width = ancho;
                campo.Left = 0;
                campo.Top = 0;
            }
            host.Controls.Add(campo);
            zona.Controls.Add(host);
            zona.Controls.Add(etiqueta);
            return zona;
        }

        private static int AnchoPreferido(string nombre)
        {
            string n = (nombre ?? "").ToLowerInvariant();
            if (n.Contains("codigo") || n == "txtid") return 110;
            if (n.Contains("fecha") || n.Contains("apertura") || n.Contains("corte")) return 165;
            if (n.Contains("telefono") || n.Contains("documento") || n.Contains("cedula")) return 190;
            if (n.Contains("longitud") || n.Contains("dias") || n.Contains("plazo") || n.Contains("tasa")) return 130;
            if (n.Contains("monto") || n.Contains("sueldo") || n.Contains("limite") || n.Contains("saldo") || n.Contains("descuento")) return 175;
            return 0;
        }

        private static Label CrearEtiqueta(string texto)
        {
            return new Label { Text = texto, AutoSize = false, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        }

        private static Control CrearBarraAcciones(IList<Control> botones, bool derecha)
        {
            var flujo = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                FlowDirection = derecha ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 6, 0, 0),
                Margin = new Padding(0)
            };
            foreach (Control boton in botones.Where(b => b != null))
            {
                boton.Dock = DockStyle.None;
                boton.Anchor = AnchorStyles.Top;
                boton.Height = UiTheme.AltoBoton;
                string texto = UiTheme.LimpiarTextoBoton(boton.Text ?? "");
                if (texto.Length > 0)
                    boton.Text = texto;
                boton.Width = UiTheme.AnchoBoton(texto, 104, 300);
                boton.Margin = new Padding(0, 0, 8, 0);
                boton.AutoSize = false;
                flujo.Controls.Add(boton);
            }
            return flujo;
        }

        private static Guna2Panel CrearTarjetaGrid(DataGridView grid, string titulo, bool conBuscador)
        {
            var tarjeta = new Guna2Panel
            {
                Name = "uiCardGrid" + grid.Name,
                Dock = DockStyle.Fill,
                FillColor = UiTheme.Blanco,
                BorderColor = UiTheme.Borde,
                BorderThickness = 1,
                BorderRadius = UiTheme.RadioTarjeta,
                Padding = new Padding(12),
                Margin = new Padding(0)
            };
            var cabecera = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.Transparent };
            var etiqueta = new Label
            {
                Text = titulo,
                Dock = DockStyle.Left,
                Width = 260,
                AutoSize = false,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = UiTheme.VerdeOscuro,
                TextAlign = ContentAlignment.MiddleLeft
            };
            cabecera.Controls.Add(etiqueta);

            if (conBuscador)
            {
                var buscar = new Guna2TextBox
                {
                    Name = "txtBuscar" + grid.Name,
                    Dock = DockStyle.Right,
                    Width = 280,
                    Height = 34,
                    PlaceholderText = "Buscar en los registros...",
                    Font = new Font("Segoe UI", 9F)
                };
                cabecera.Controls.Add(buscar);
                ConfigurarBusquedaGrid(grid, buscar);
            }

            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(0);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ScrollBars = ScrollBars.Both;
            // El panel de cabecera debe conservar el indice mayor que el grid
            // para que el motor de dock lo procese primero (Top) y el grid
            // (Fill) ocupe solo el espacio restante debajo de la cabecera.
            tarjeta.Controls.Add(grid);
            tarjeta.Controls.Add(cabecera);
            return tarjeta;
        }

        private static void ConfigurarBusquedaGrid(DataGridView grid, Guna2TextBox buscar)
        {
            Action aplicar = () =>
            {
                DataTable datos = grid.DataSource as DataTable;
                BindingSource enlace = grid.DataSource as BindingSource;
                if (datos == null && enlace != null) datos = enlace.DataSource as DataTable;
                if (datos == null) return;

                string filtro = (buscar.Text ?? "").Trim();
                if (filtro.Length == 0)
                {
                    datos.DefaultView.RowFilter = "";
                    return;
                }
                string valor = filtro.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
                var partes = datos.Columns.Cast<DataColumn>()
                    .Select(c => "Convert([" + c.ColumnName + "], 'System.String') LIKE '%" + valor + "%'");
                try { datos.DefaultView.RowFilter = string.Join(" OR ", partes); }
                catch { datos.DefaultView.RowFilter = ""; }
            };
            buscar.TextChanged += (s, e) => aplicar();
            grid.DataBindingComplete += (s, e) => aplicar();
        }

        private static void CentrarTarjeta(Panel host, Control tarjeta, int anchoMaximo)
        {
            tarjeta.Dock = DockStyle.None;
            host.Controls.Add(tarjeta);
            Action centrar = () =>
            {
                if (host.IsDisposed || tarjeta.IsDisposed) return;
                tarjeta.Width = Math.Max(260, Math.Min(anchoMaximo, host.ClientSize.Width));
                tarjeta.Height = host.ClientSize.Height;
                tarjeta.Left = Math.Max(0, (host.ClientSize.Width - tarjeta.Width) / 2);
                tarjeta.Top = 0;
            };
            host.Resize += (s, e) => centrar();
            centrar();
        }
    }
}
