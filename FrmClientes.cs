using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Guna2Button = Guna.UI2.WinForms.Guna2Button;
using Guna2TextBox = Guna.UI2.WinForms.Guna2TextBox;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FrmClientes : Form
    {
        private readonly string _connectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;";

        // ===== Paleta =====
        private readonly Color _colorNavActivo = Color.FromArgb(22, 128, 86);
        private readonly Color _colorNavInactivo = Color.Transparent;
        private readonly Color _colorVerdeActivo = Color.FromArgb(17, 110, 79);
        private readonly Color _colorTabInactivo = Color.FromArgb(241, 245, 249);
        private readonly Color _colorTextoTabInactivo = Color.FromArgb(51, 65, 85);
        private readonly Color _colorBotonNeutro = Color.White;
        private readonly Color _colorTextoBotonNeutro = Color.FromArgb(30, 41, 59);
        private readonly Color _colorBotonGris = Color.FromArgb(241, 245, 249);

        // ===== Estado del formulario =====
        private int _idClienteSeleccionado = 0;
        private int? _idGaranteSeleccionado = null;
        private int _idUsuarioActual = Sesion.IdUsuarioActual;
        private bool _sincronizando = false;   // evita bucles entre controles espejo
        private bool _formateando = false;     // evita bucles al formatear texto

        private readonly DataTable _dtTelefonos = new DataTable();
        private readonly DataTable _dtGaranteAsignado = new DataTable();
        private readonly DataTable _dtFamiliares = new DataTable();
        private readonly DataTable _dtReferencias = new DataTable();
        private string _tabInferiorActual = "Familiares";

        public FrmClientes()
        {
            InitializeComponent();
            ConfigurarTablasMemoria();
            ConfigurarEstilosGrids();
            EnlazarEventos();
            ConfigurarNavegacionLateral();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            // Solo se maximiza cuando el formulario se abre como ventana propia.
            // Dentro de FrmMenuPrincipal se muestra embebido en el panel central.
            if (this.TopLevel)
                this.WindowState = FormWindowState.Maximized;

            CargarCatalogos();
            CargarListadoClientes();
            PrepararNuevoCliente();
            MostrarSeccionCentro("DatosGenerales");
            MostrarSubTabMasInfo("Garante");
            CambiarTabInferior("Familiares");
            ActualizarResumenDireccion();
            ActualizarResumenCrediticio(null, null);
            ResetearColoresIniciales();
        }

        // Deja resaltada la pestaña/botón con el que arranca la pantalla (como en el diseño)
        private void ResetearColoresIniciales()
        {
            ResaltarSubTab(btnSubDatosGenerales);
            ResaltarSubTabMasInfo(btnSubTabGarante);
            ResaltarBotonAccion(null);
            ResaltarTabInferior(btnTabFamiliares);
            MarcarBotonMenuActivo(btnNavClientes);
        }

        // =====================================================================
        //  EVENTOS
        // =====================================================================
        private void EnlazarEventos()
        {
            this.Load += FrmClientes_Load;

            // ---- Pestañas principales del centro ----
            btnSubDatosGenerales.Click += (s, e) => { ResaltarSubTab(btnSubDatosGenerales); MostrarSeccionCentro("DatosGenerales"); };
            btnSubDireccion.Click += (s, e) => { ResaltarSubTab(btnSubDireccion); MostrarSeccionCentro("Direccion"); ActualizarResumenDireccion(); };
            btnSubTelefonos.Click += (s, e) => { ResaltarSubTab(btnSubTelefonos); MostrarSeccionCentro("Telefonos"); };
            btnSubCrediticios.Click += (s, e) => { ResaltarSubTab(btnSubCrediticios); MostrarSeccionCentro("Crediticios"); ActualizarResumenCrediticio(null, null); };
            btnSubMasInfo.Click += (s, e) => { ResaltarSubTab(btnSubMasInfo); MostrarSeccionCentro("MasInfo"); };

            // ---- Sub-pestañas de Más información ----
            btnSubTabGarante.Click += (s, e) => { ResaltarSubTabMasInfo(btnSubTabGarante); MostrarSubTabMasInfo("Garante"); };
            btnSubTabFamiliares.Click += (s, e) => { ResaltarSubTabMasInfo(btnSubTabFamiliares); MostrarSubTabMasInfo("Familiares"); };
            btnSubTabLaboral.Click += (s, e) => { ResaltarSubTabMasInfo(btnSubTabLaboral); MostrarSubTabMasInfo("Laboral"); };

            // ---- Datos Generales: documento con formato y validación visual ----
            txtNumeroDocumento.TextChanged += (s, e) => ActualizarFormatoDocumentoCliente();
            cmbTipoDocumento.SelectedIndexChanged += (s, e) => ActualizarFormatoDocumentoCliente();

            txtDocGarante.TextChanged += (s, e) =>
            {
                AplicarFormato(txtDocGarante, FormatearCedula);
                if (_sincronizando) return;
                _sincronizando = true;
                txtDocumentoGarante.Text = txtDocGarante.Text;
                _sincronizando = false;
            };
            txtDocumentoGarante.TextChanged += (s, e) =>
            {
                AplicarFormato(txtDocumentoGarante, FormatearCedula);
                if (_sincronizando) return;
                _sincronizando = true;
                txtDocGarante.Text = txtDocumentoGarante.Text;
                _sincronizando = false;
            };

            btnBuscarGaranteDG.Click += (s, e) => BuscarGaranteDesdeDatosGenerales();
            txtDocGarante.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BuscarGaranteDesdeDatosGenerales(); }
            };
            btnVerGarante.Click += (s, e) =>
                MessageBox.Show(
                    "Nombre: " + txtNombreGarante.Text + "\nDocumento: " + txtDocumentoGarante.Text +
                    "\nTeléfono: " + (string.IsNullOrWhiteSpace(txtTelefonoGarante.Text) ? "—" : txtTelefonoGarante.Text),
                    "Datos del garante", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // ---- Estado / límite / clasificación (Datos Generales <-> Datos Crediticios) ----
            swEstadoCliente.CheckedChanged += (s, e) => CambiarEstado(swEstadoCliente.Checked);
            swEstadoClienteDG.CheckedChanged += (s, e) => CambiarEstado(swEstadoClienteDG.Checked);

            txtLimiteCredito.TextChanged += (s, e) =>
            {
                if (_sincronizando) return;
                _sincronizando = true; txtLimiteCreditoDG.Text = txtLimiteCredito.Text; _sincronizando = false;
                ActualizarResumenCrediticio(null, null);
            };
            txtLimiteCreditoDG.TextChanged += (s, e) =>
            {
                if (_sincronizando) return;
                _sincronizando = true; txtLimiteCredito.Text = txtLimiteCreditoDG.Text; _sincronizando = false;
                ActualizarResumenCrediticio(null, null);
            };
            cmbClasificacion.SelectedIndexChanged += (s, e) =>
            {
                if (_sincronizando) return;
                _sincronizando = true; cmbClasificacionDG.SelectedIndex = cmbClasificacion.SelectedIndex; _sincronizando = false;
                ActualizarResumenCrediticio(null, null);
            };
            cmbClasificacionDG.SelectedIndexChanged += (s, e) =>
            {
                if (_sincronizando) return;
                _sincronizando = true; cmbClasificacion.SelectedIndex = cmbClasificacionDG.SelectedIndex; _sincronizando = false;
                ActualizarResumenCrediticio(null, null);
            };

            // Montos: solo números y formato 0,000.00 al salir del campo
            foreach (var t in new[] { txtLimiteCredito, txtLimiteCreditoDG, txtSueldo })
            {
                t.KeyPress += SoloMonto_KeyPress;
                t.Leave += Monto_Leave;
            }

            // ---- Dirección ----
            cmbProvincia.SelectedIndexChanged += (s, e) => ActualizarResumenDireccion();
            cmbMunicipio.SelectedIndexChanged += (s, e) => ActualizarResumenDireccion();
            txtSector.TextChanged += (s, e) => ActualizarResumenDireccion();
            txtDireccion.TextChanged += (s, e) => ActualizarResumenDireccion();
            txtReferenciaDireccion.TextChanged += (s, e) => ActualizarResumenDireccion();

            btnDirGuardar.Click += (s, e) =>
            {
                ActualizarResumenDireccion();
                MessageBox.Show("Dirección actualizada en el formulario del cliente.", "Dirección",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            btnDirLimpiar.Click += (s, e) =>
            {
                cmbProvincia.SelectedIndex = -1;
                cmbMunicipio.SelectedIndex = -1;
                txtSector.Clear();
                txtDireccion.Clear();
                txtReferenciaDireccion.Clear();
                ActualizarResumenDireccion();
            };

            // ---- Datos crediticios ----
            btnCredGuardar.Click += (s, e) =>
            {
                ActualizarResumenCrediticio(null, null);
                MessageBox.Show("Datos crediticios actualizados en el formulario del cliente.", "Datos crediticios",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            btnCredLimpiar.Click += (s, e) =>
            {
                txtLimiteCredito.Text = "0.00";
                cmbClasificacion.SelectedIndex = -1;
                swEstadoCliente.Checked = true;
                ActualizarResumenCrediticio(null, null);
            };

            // ---- Teléfonos ----
            txtNumeroTelefono.TextChanged += (s, e) => AplicarFormato(txtNumeroTelefono, FormatearTelefono);
            btnAgregarTelefono.Click += BtnAgregarTelefono_Click;
            btnModificarTelefono.Click += BtnModificarTelefono_Click;
            btnQuitarTelefono.Click += BtnQuitarTelefono_Click;
            dgvTelefonos.CellFormatting += DgvTelefonos_CellFormatting;
            dgvTelefonos.CellMouseClick += DgvTelefonos_CellMouseClick;

            // ---- Garante (Más información) ----
            btnBuscarGarante.Click += BtnBuscarGarante_Click;
            btnSeleccionarGarante.Click += BtnSeleccionarGarante_Click;
            btnRegistrarNuevaPersona.Click += (s, e) =>
            {
                if (MessageBox.Show("Se limpiará el formulario para registrar una nueva persona. ¿Desea continuar?",
                        "Nueva persona", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    PrepararNuevoCliente();
            };

            // ---- Familiares (Más información) ----
            btnAgregarFamiliar.Click += (s, e) =>
            {
                _dtFamiliares.Rows.Add(0, "Familiar Cercano", "Nuevo Familiar", "Parentesco", "", "");
            };
            btnQuitarFamiliar.Click += (s, e) =>
            {
                if (dgvFamiliares.CurrentRow != null && dgvFamiliares.CurrentRow.Index < _dtFamiliares.Rows.Count)
                    _dtFamiliares.Rows.RemoveAt(dgvFamiliares.CurrentRow.Index);
            };

            // ---- Pestañas inferiores ----
            btnTabFamiliares.Click += (s, e) => { ResaltarTabInferior(btnTabFamiliares); CambiarTabInferior("Familiares"); };
            btnTabLaboral.Click += (s, e) => { ResaltarTabInferior(btnTabLaboral); CambiarTabInferior("Laboral"); };
            btnTabReferencias.Click += (s, e) => { ResaltarTabInferior(btnTabReferencias); CambiarTabInferior("Referencias"); };
            btnAgregarDetalle.Click += BtnAgregarDetalle_Click;
            btnQuitarDetalle.Click += BtnQuitarDetalle_Click;

            // ---- Botones principales ----
            btnGuardar.Click += (s, e) => { ResaltarBotonAccion(btnGuardar); BtnGuardar_Click(s, e); ResaltarBotonAccion(null); };
            btnModificar.Click += (s, e) => { ResaltarBotonAccion(btnModificar); BtnModificar_Click(s, e); ResaltarBotonAccion(null); };
            btnNuevo.Click += (s, e) => { PrepararNuevoCliente(); ResaltarBotonAccion(null); };
            btnLimpiar.Click += (s, e) => { LimpiarCampos(); ResaltarBotonAccion(null); };
            btnCancelar.Click += (s, e) =>
            {
                LimpiarCampos();
                CargarListadoClientes();
                PrepararNuevoCliente();
                ResaltarBotonAccion(null);
            };
            btnActualizar.Click += (s, e) =>
            {
                txtBuscarLista.Clear();
                txtBuscarGlobal.Clear();
                CargarListadoClientes();
            };

            // ---- Lista de clientes ----
            txtBuscarLista.TextChanged += (s, e) => CargarListadoClientes(txtBuscarLista.Text.Trim());
            txtBuscarGlobal.TextChanged += (s, e) => CargarListadoClientes(txtBuscarGlobal.Text.Trim());
            dgvClientes.CellClick += DgvClientes_CellClick;
            dgvClientes.DataBindingComplete += DgvClientes_DataBindingComplete;
            dgvClientes.CellFormatting += DgvClientes_CellFormatting;

            // ---- Grids en memoria: ocultar ids y títulos legibles ----
            foreach (var g in new[] { dgvTelefonos, dgvGaranteAsignado, dgvFamiliares, dgvDetalleSecundario })
            {
                var grid = g;
                grid.DataBindingComplete += (s, e) => ConfigurarColumnasGrid(grid);
                grid.DataError += (s, e) => e.ThrowException = false;
            }
        }

        // =====================================================================
        //  ESTILOS
        // =====================================================================
        private void ConfigurarEstilosGrids()
        {
            EstilizarGrid(dgvClientes, false);
            EstilizarGrid(dgvTelefonos, true);
            EstilizarGrid(dgvGaranteAsignado, false);
            EstilizarGrid(dgvFamiliares, false);
            EstilizarGrid(dgvDetalleSecundario, false);
        }

        private void EstilizarGrid(DataGridView g, bool encabezadoVerde)
        {
            Color fondoHeader = encabezadoVerde ? _colorVerdeActivo : Color.FromArgb(241, 245, 249);
            Color textoHeader = encabezadoVerde ? Color.White : Color.FromArgb(51, 65, 85);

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
            g.ColumnHeadersDefaultCellStyle.BackColor = fondoHeader;
            g.ColumnHeadersDefaultCellStyle.ForeColor = textoHeader;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = fondoHeader;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = textoHeader;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            g.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        }

        private int Esc(int px)
        {
            using (var gr = this.CreateGraphics())
                return (int)(px * gr.DpiX / 96f);
        }

        private void ConfigurarColumnasGrid(DataGridView g)
        {
            foreach (DataGridViewColumn c in g.Columns)
            {
                // idCliente, idTelefono, idFamiliar, idReferencia... no se muestran
                if (c.Name.Length > 2 && c.Name.StartsWith("id", StringComparison.Ordinal) && char.IsUpper(c.Name[2]))
                    c.Visible = false;

                switch (c.Name)
                {
                    case "tipo": c.HeaderText = "Tipo"; break;
                    case "nombre": c.HeaderText = "Nombre"; break;
                    case "parentesco": c.HeaderText = "Parentesco"; break;
                    case "telefono": c.HeaderText = "Teléfono"; break;
                    case "direccion": c.HeaderText = "Dirección"; break;
                }
            }

            if (g == dgvTelefonos && g.Columns["Acciones"] != null)
                g.Columns["Acciones"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void DgvClientes_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ConfigurarColumnasGrid(dgvClientes);
            var cols = dgvClientes.Columns;

            if (cols["Num"] != null)
            {
                cols["Num"].HeaderText = "N°";
                cols["Num"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                cols["Num"].Width = Esc(48);
                cols["Num"].DisplayIndex = 0;
            }
            if (cols["NombreCompleto"] != null)
            {
                cols["NombreCompleto"].HeaderText = "Nombre Completo";
                cols["NombreCompleto"].DisplayIndex = 1;
            }
            if (cols["Documento"] != null)
            {
                cols["Documento"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                cols["Documento"].Width = Esc(115);
                cols["Documento"].DisplayIndex = 2;
            }
            if (cols["Estado"] != null)
            {
                cols["Estado"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                cols["Estado"].Width = Esc(80);
                cols["Estado"].DisplayIndex = 3;
                cols["Estado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void DgvClientes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvClientes.Columns[e.ColumnIndex].Name != "Estado") return;

            bool activo = Convert.ToString(e.Value) == "Activo";
            e.CellStyle.ForeColor = activo ? _colorVerdeActivo : Color.FromArgb(185, 28, 28);
            e.CellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        }

        private void DgvTelefonos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTelefonos.Columns[e.ColumnIndex].Name != "Principal") return;

            bool si = Convert.ToString(e.Value) == "Sí";
            Color fondo = si ? Color.FromArgb(209, 250, 229) : Color.FromArgb(241, 245, 249);
            e.CellStyle.BackColor = fondo;
            e.CellStyle.SelectionBackColor = fondo;
            e.CellStyle.ForeColor = si ? _colorVerdeActivo : Color.FromArgb(71, 85, 105);
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            e.CellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        // Columna "Acciones": mitad izquierda = editar, mitad derecha = eliminar
        private void DgvTelefonos_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTelefonos.Columns[e.ColumnIndex].Name != "Acciones") return;

            dgvTelefonos.ClearSelection();
            dgvTelefonos.Rows[e.RowIndex].Selected = true;
            dgvTelefonos.CurrentCell = dgvTelefonos.Rows[e.RowIndex].Cells[e.ColumnIndex];

            if (e.X < dgvTelefonos.Columns[e.ColumnIndex].Width / 2)
                BtnModificarTelefono_Click(null, EventArgs.Empty);
            else
                BtnQuitarTelefono_Click(null, EventArgs.Empty);
        }

        private void ResaltarSubTab(Guna2Button activo)
        {
            foreach (var t in new[] { btnSubDatosGenerales, btnSubDireccion, btnSubTelefonos, btnSubCrediticios, btnSubMasInfo })
            {
                bool esActivo = activo != null && t == activo;
                t.FillColor = esActivo ? _colorVerdeActivo : _colorTabInactivo;
                t.ForeColor = esActivo ? Color.White : _colorTextoTabInactivo;
            }
        }

        private void ResaltarSubTabMasInfo(Guna2Button activo)
        {
            foreach (var t in new[] { btnSubTabGarante, btnSubTabFamiliares, btnSubTabLaboral })
            {
                bool esActivo = activo != null && t == activo;
                t.FillColor = esActivo ? _colorVerdeActivo : _colorTabInactivo;
                t.ForeColor = esActivo ? Color.White : _colorTextoTabInactivo;
            }
        }

        private void ResaltarTabInferior(Guna2Button activo)
        {
            foreach (var t in new[] { btnTabFamiliares, btnTabLaboral, btnTabReferencias })
            {
                bool esActivo = activo != null && t == activo;
                t.FillColor = esActivo ? _colorVerdeActivo : _colorTabInactivo;
                t.ForeColor = esActivo ? Color.White : _colorTextoTabInactivo;
            }
        }

        // Guardar siempre va en verde (botón principal); los demás se pintan verde al hacer clic
        private void ResaltarBotonAccion(Guna2Button activo)
        {
            foreach (var b in new[] { btnGuardar, btnModificar, btnNuevo, btnLimpiar, btnCancelar })
            {
                bool verde = b == btnGuardar || (activo != null && b == activo);
                b.FillColor = verde ? _colorVerdeActivo : _colorBotonNeutro;
                b.ForeColor = verde ? Color.White : _colorTextoBotonNeutro;
            }
        }

        // =====================================================================
        //  NAVEGACIÓN LATERAL
        // =====================================================================
        private void ConfigurarNavegacionLateral()
        {
            btnNavClientes.Click += (s, e) => MarcarBotonMenuActivo(btnNavClientes);
            btnNavTiposDoc.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavTiposDoc, () => new Form());
            btnNavNacionalidades.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavNacionalidades, () => new Form());
            btnNavTiposPlazo.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavTiposPlazo, () => new Form());
            btnNavTiposPrestamo.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavTiposPrestamo, () => new Form());
            btnNavTiposAmort.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavTiposAmort, () => new Form());
            btnNavUsuarios.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavUsuarios, () => new Form());

            btnNavApertura.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavApertura, () => new Form());
            btnNavRecibos.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavRecibos, () => new Form());
            btnNavRenovacion.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavRenovacion, () => new Form());

            btnNavConsultas.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavConsultas, () => new FormConsultasCliente());
            btnNavReportes.Click += (s, e) => AbrirFormularioDesdeMenu(btnNavReportes, () => new FormConsultaPrestamos());

            btnCerrarSesion.Click += (s, e) =>
            {
                MarcarBotonMenuActivo(btnCerrarSesion);
                this.Close();
            };
        }

        private void MarcarBotonMenuActivo(Guna2Button botonActivo)
        {
            Guna2Button[] botonesMenu =
            {
                btnNavClientes, btnNavTiposDoc, btnNavNacionalidades, btnNavTiposPlazo, btnNavTiposPrestamo,
                btnNavTiposAmort, btnNavUsuarios, btnNavApertura, btnNavRecibos, btnNavRenovacion,
                btnNavConsultas, btnNavReportes
            };

            foreach (var btn in botonesMenu)
            {
                btn.FillColor = _colorNavInactivo;
                btn.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            }

            if (botonActivo != null && botonActivo != btnCerrarSesion)
            {
                botonActivo.FillColor = _colorNavActivo;
                botonActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
        }

        private void AbrirFormularioDesdeMenu(Guna2Button botonPresionado, Func<Form> crearFormulario)
        {
            MarcarBotonMenuActivo(botonPresionado);

            try
            {
                using (Form frm = crearFormulario())
                {
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.ShowDialog(this);
                }
            }
            finally
            {
                MarcarBotonMenuActivo(btnNavClientes);
            }
        }

        // =====================================================================
        //  TABLAS EN MEMORIA Y COMBOS FIJOS
        // =====================================================================
        private void ConfigurarTablasMemoria()
        {
            _dtTelefonos.Columns.Add("idTelefono", typeof(int));
            _dtTelefonos.Columns.Add("Tipo", typeof(string));
            _dtTelefonos.Columns.Add("Número", typeof(string));
            _dtTelefonos.Columns.Add("Principal", typeof(string));
            _dtTelefonos.Columns.Add("Acciones", typeof(string));

            _dtGaranteAsignado.Columns.Add("Nombre", typeof(string));
            _dtGaranteAsignado.Columns.Add("Documento", typeof(string));
            _dtGaranteAsignado.Columns.Add("Teléfono", typeof(string));
            _dtGaranteAsignado.Columns.Add("Fecha asignación", typeof(string));

            _dtFamiliares.Columns.Add("idFamiliar", typeof(int));
            _dtFamiliares.Columns.Add("tipo", typeof(string));
            _dtFamiliares.Columns.Add("nombre", typeof(string));
            _dtFamiliares.Columns.Add("parentesco", typeof(string));
            _dtFamiliares.Columns.Add("telefono", typeof(string));
            _dtFamiliares.Columns.Add("direccion", typeof(string));

            _dtReferencias.Columns.Add("idReferencia", typeof(int));
            _dtReferencias.Columns.Add("nombre", typeof(string));
            _dtReferencias.Columns.Add("telefono", typeof(string));

            dgvTelefonos.DataSource = _dtTelefonos;
            dgvGaranteAsignado.DataSource = _dtGaranteAsignado;
            dgvFamiliares.DataSource = _dtFamiliares;

            cmbTipoTelefono.Items.Clear();
            cmbTipoTelefono.Items.AddRange(new object[] { "Celular", "Residencial", "Trabajo" });
            cmbTipoTelefono.SelectedIndex = 0;

            cmbProvincia.Items.Clear();
            cmbProvincia.Items.AddRange(new object[]
            {
                "Santiago", "Distrito Nacional", "Santo Domingo", "La Vega", "Puerto Plata", "Duarte"
            });

            cmbMunicipio.Items.Clear();
            cmbMunicipio.Items.AddRange(new object[]
            {
                "Santiago de los Caballeros", "Tamboril", "Navarrete", "Puñal", "Villa González"
            });

            cmbTipoDocGarante.Items.Clear();
            cmbTipoDocGarante.Items.AddRange(new object[] { "Cédula", "Pasaporte" });
            cmbTipoDocGarante.SelectedIndex = 0;

            cmbEstadoCivil.Items.Clear();
            cmbEstadoCivil.Items.AddRange(new object[] { "Soltero/a", "Casado/a", "Unión libre", "Divorciado/a", "Viudo/a" });

            object[] clasificaciones = { "A - Excelente", "B - Bueno", "C - Regular", "D - Riesgo" };
            cmbClasificacion.Items.Clear();
            cmbClasificacion.Items.AddRange(clasificaciones);
            cmbClasificacionDG.Items.Clear();
            cmbClasificacionDG.Items.AddRange(clasificaciones);
        }

        private void CargarCatalogos()
        {
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                {
                    cn.Open();

                    using (var da = new SqlDataAdapter(
                        "SELECT idTipoDocumento, nombre FROM TiposDocumento WHERE estado = 1 ORDER BY nombre", cn))
                    {
                        var dtDoc = new DataTable();
                        da.Fill(dtDoc);
                        cmbTipoDocumento.DisplayMember = "nombre";
                        cmbTipoDocumento.ValueMember = "idTipoDocumento";
                        cmbTipoDocumento.DataSource = dtDoc;
                        cmbTipoDocumento.SelectedIndex = -1;
                    }

                    using (var da = new SqlDataAdapter(
                        "SELECT idNacionalidad, nombre FROM Nacionalidades WHERE estado = 1 ORDER BY nombre", cn))
                    {
                        var dtNac = new DataTable();
                        da.Fill(dtNac);
                        cmbNacionalidad.DisplayMember = "nombre";
                        cmbNacionalidad.ValueMember = "idNacionalidad";
                        cmbNacionalidad.DataSource = dtNac;
                        cmbNacionalidad.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando catálogos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarListadoClientes(string filtro = "")
        {
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY idCliente DESC) AS Num,
                        idCliente,
                        numeroDocumento AS Documento,
                        (nombre + ' ' + apellido) AS NombreCompleto,
                        CASE WHEN UPPER(LTRIM(RTRIM(CONVERT(nvarchar(30), estado))))
                                  IN ('1', 'ACTIVO', 'ACTIVE') THEN 'Activo' ELSE 'Inactivo' END AS Estado
                    FROM Clientes
                    WHERE (@filtro = ''
                        OR numeroDocumento LIKE '%' + @filtro + '%'
                        OR nombre LIKE '%' + @filtro + '%'
                        OR apellido LIKE '%' + @filtro + '%')
                    ORDER BY idCliente DESC", cn))
                {
                    cmd.Parameters.AddWithValue("@filtro", filtro ?? string.Empty);
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgvClientes.DataSource = dt;

                    lblResumenLista.Text = $"Mostrando {dt.Rows.Count} registro(s)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando clientes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  FORMATOS / UTILIDADES
        // =====================================================================
        private void AplicarFormato(Guna2TextBox txt, Func<string, string> formatear)
        {
            if (_formateando) return;
            string f = formatear(txt.Text);
            if (f == txt.Text) return;

            _formateando = true;
            txt.Text = f;
            txt.SelectionStart = txt.Text.Length;
            _formateando = false;
        }

        // 00100000001 -> 001-0000000-1 (si trae letras se deja tal cual: pasaporte)
        private static string FormatearCedula(string texto)
        {
            if (string.IsNullOrEmpty(texto) || texto.Any(char.IsLetter)) return texto;

            string d = new string(texto.Where(char.IsDigit).ToArray());
            if (d.Length > 11) d = d.Substring(0, 11);

            if (d.Length > 10) return d.Substring(0, 3) + "-" + d.Substring(3, 7) + "-" + d.Substring(10);
            if (d.Length > 3) return d.Substring(0, 3) + "-" + d.Substring(3);
            return d;
        }

        private static string FormatearTelefono(string texto)
        {
            if (string.IsNullOrEmpty(texto) || texto.Any(c => char.IsLetter(c) || c == '+')) return texto;

            string d = new string(texto.Where(char.IsDigit).ToArray());
            if (d.Length > 10) return texto; // número internacional: se respeta lo escrito
            if (d.Length > 6) return d.Substring(0, 3) + "-" + d.Substring(3, 3) + "-" + d.Substring(6);
            if (d.Length > 3) return d.Substring(0, 3) + "-" + d.Substring(3);
            return d;
        }

        // Validación del dígito verificador de la cédula dominicana
        private static bool EsCedulaValida(string cedula)
        {
            string d = new string((cedula ?? string.Empty).Where(char.IsDigit).ToArray());
            if (d.Length != 11) return false;

            int suma = 0;
            for (int i = 0; i < 10; i++)
            {
                int n = (d[i] - '0') * (i % 2 == 0 ? 1 : 2);
                if (n > 9) n = (n / 10) + (n % 10);
                suma += n;
            }
            return (10 - (suma % 10)) % 10 == d[10] - '0';
        }

        private void ActualizarFormatoDocumentoCliente()
        {
            bool esPasaporte = cmbTipoDocumento.Text.IndexOf("pasaporte", StringComparison.OrdinalIgnoreCase) >= 0;
            if (esPasaporte)
            {
                lblDocOk.Visible = false;
                return;
            }

            AplicarFormato(txtNumeroDocumento, FormatearCedula);
            lblDocOk.Visible = EsCedulaValida(txtNumeroDocumento.Text);
        }

        private static decimal ParseMonto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return 0m;
            string limpio = texto.Replace("RD$", "").Replace(",", "").Replace(" ", "");
            decimal v;
            return decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.InvariantCulture, out v) ? v : 0m;
        }

        private static string FormatoMonto(decimal v)
        {
            return v.ToString("N2", CultureInfo.InvariantCulture);
        }

        private void SoloMonto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
                e.Handled = true;
        }

        private void Monto_Leave(object sender, EventArgs e)
        {
            var t = (Guna2TextBox)sender;
            if (!string.IsNullOrWhiteSpace(t.Text))
                t.Text = FormatoMonto(ParseMonto(t.Text));
        }

        private void CambiarEstado(bool activo)
        {
            if (_sincronizando) return;

            _sincronizando = true;
            swEstadoCliente.Checked = activo;
            swEstadoClienteDG.Checked = activo;
            _sincronizando = false;

            string texto = activo ? "Activo" : "Inactivo";
            Color color = activo ? _colorVerdeActivo : Color.FromArgb(185, 28, 28);
            lblEstadoTexto.Text = texto;
            lblEstadoTexto.ForeColor = color;
            lblEstadoTextoDG.Text = texto;
            lblEstadoTextoDG.ForeColor = color;

            ActualizarResumenCrediticio(null, null);
        }

        private void ActualizarResumenDireccion()
        {
            string prov = cmbProvincia.SelectedItem?.ToString() ?? string.Empty;
            string muni = cmbMunicipio.SelectedItem?.ToString() ?? string.Empty;
            string sec = txtSector.Text.Trim();
            string calle = txtDireccion.Text.Trim();
            string refe = txtReferenciaDireccion.Text.Trim();

            lblResDirProvincia.Text = $"Provincia:     {prov}";
            lblResDirMunicipio.Text = $"Municipio:   {muni}";
            lblResDirSector.Text = $"Sector:        {sec}";
            lblResDirCalle.Text = $"Calle:          {calle}";
            lblResDirReferencia.Text = $"Referencia:  {refe}";
        }

        private void ActualizarResumenCrediticio(object fechaCreacion, object fechaModificacion)
        {
            decimal limite = ParseMonto(txtLimiteCredito.Text);
            string clasif = cmbClasificacion.SelectedItem?.ToString() ?? string.Empty;
            string estado = swEstadoCliente.Checked ? "Activo" : "Inactivo";

            string fCreacion = fechaCreacion != null && fechaCreacion != DBNull.Value
                ? Convert.ToDateTime(fechaCreacion).ToString("dd/MM/yyyy hh:mm tt")
                : "—";

            string fMod = fechaModificacion != null && fechaModificacion != DBNull.Value
                ? Convert.ToDateTime(fechaModificacion).ToString("dd/MM/yyyy hh:mm tt")
                : "—";

            lblInfoLimite.Text = $"Límite de crédito:       RD$ {FormatoMonto(limite)}";
            lblInfoClasificacion.Text = $"Clasificación:            {clasif}";
            lblInfoEstado.Text = $"Estado:                     {estado}";
            lblInfoFechaCreacion.Text = $"Fecha de creación:    {fCreacion}";
            lblInfoUltimaMod.Text = $"Última modificación:  {fMod}";
        }

        // Tarjeta verde "Garante encontrado" de Datos Generales
        private void MostrarGaranteEnDatosGenerales()
        {
            bool hay = _idGaranteSeleccionado.HasValue && !string.IsNullOrWhiteSpace(txtNombreGarante.Text);
            pnlGaranteEncontrado.Visible = hay;
            lblGaranteNombre.Text = hay ? txtNombreGarante.Text : string.Empty;
        }

        // =====================================================================
        //  NUEVO / LIMPIAR / VALIDAR
        // =====================================================================
        private void PrepararNuevoCliente()
        {
            _idClienteSeleccionado = 0;
            LimpiarCampos();
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
            txtNumeroDocumento.Focus();
        }

        // Punto de entrada usado por el menú "Registrar cliente" del contenedor.
        public void IniciarNuevoCliente()
        {
            PrepararNuevoCliente();
            ResaltarSubTab(btnSubDatosGenerales);
            MostrarSeccionCentro("DatosGenerales");
        }

        // La columna Clientes.estado es nvarchar y puede contener "Activo",
        // "Inactivo" o valores heredados como 1/0. Se interpreta sin forzar
        // conversiones numéricas en SQL Server ni en C#.
        private static bool EsEstadoActivo(object valor)
        {
            if (valor == null || valor == DBNull.Value) return false;
            if (valor is bool) return (bool)valor;

            string texto = Convert.ToString(valor).Trim();
            int numero;
            if (int.TryParse(texto, out numero)) return numero != 0;

            return texto.Equals("Activo", StringComparison.OrdinalIgnoreCase)
                || texto.Equals("Active", StringComparison.OrdinalIgnoreCase)
                || texto.Equals("Si", StringComparison.OrdinalIgnoreCase)
                || texto.Equals("Sí", StringComparison.OrdinalIgnoreCase);
        }

        private void LimpiarCampos()
        {
            _idClienteSeleccionado = 0;
            _idGaranteSeleccionado = null;

            cmbTipoDocumento.SelectedIndex = -1;
            txtNumeroDocumento.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            cmbNacionalidad.SelectedIndex = -1;

            dtpFechaNacimiento.Checked = false;
            cmbEstadoCivil.SelectedIndex = -1;
            txtCorreo.Clear();
            lblDocOk.Visible = false;

            cmbProvincia.SelectedIndex = -1;
            cmbMunicipio.SelectedIndex = -1;
            txtSector.Clear();
            txtDireccion.Clear();
            txtReferenciaDireccion.Clear();
            ActualizarResumenDireccion();

            txtLimiteCredito.Text = "0.00";
            cmbClasificacion.SelectedIndex = -1;
            swEstadoCliente.Checked = true;
            CambiarEstado(true);

            txtDocumentoGarante.Clear();
            txtNombreGarante.Clear();
            txtTelefonoGarante.Clear();
            _dtGaranteAsignado.Clear();
            MostrarGaranteEnDatosGenerales();

            txtEmpresa.Clear();
            txtCargoOcupacion.Clear();
            txtTiempoLaborando.Clear();
            txtSueldo.Clear();
            txtTelefonoEmpresa.Clear();
            txtDireccionEmpresa.Clear();

            txtNumeroTelefono.Clear();
            chkTelefonoPrincipal.Checked = false;

            _dtTelefonos.Clear();
            _dtFamiliares.Clear();
            _dtReferencias.Clear();
        }

        private bool Aviso(string mensaje, Control foco)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ResaltarSubTab(btnSubDatosGenerales);
            MostrarSeccionCentro("DatosGenerales");
            if (foco != null) foco.Focus();
            return false;
        }

        private bool ValidarDatosMinimos()
        {
            if (cmbTipoDocumento.SelectedValue == null)
                return Aviso("Seleccione un tipo de documento.", cmbTipoDocumento);

            if (string.IsNullOrWhiteSpace(txtNumeroDocumento.Text))
                return Aviso("Ingrese el número de documento del cliente.", txtNumeroDocumento);

            if (string.IsNullOrWhiteSpace(txtNombres.Text))
                return Aviso("Ingrese los nombres del cliente.", txtNombres);

            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
                return Aviso("Ingrese los apellidos del cliente.", txtApellidos);

            if (cmbNacionalidad.SelectedValue == null)
                return Aviso("Seleccione una nacionalidad.", cmbNacionalidad);

            if (!dtpFechaNacimiento.Checked)
                return Aviso("Seleccione la fecha de nacimiento.", dtpFechaNacimiento);

            if (dtpFechaNacimiento.Value.Date > DateTime.Today.AddYears(-18))
                return Aviso("El cliente debe ser mayor de edad (18 años o más).", dtpFechaNacimiento);

            if (cmbEstadoCivil.SelectedIndex < 0)
                return Aviso("Seleccione el estado civil.", cmbEstadoCivil);

            string correo = txtCorreo.Text.Trim();
            if (correo.Length > 0 && !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return Aviso("El correo electrónico no tiene un formato válido.", txtCorreo);

            return true;
        }

        private string ComponerDireccionCompleta()
        {
            var partes = new[]
            {
                txtDireccion.Text.Trim(),
                txtSector.Text.Trim(),
                cmbMunicipio.SelectedItem?.ToString(),
                cmbProvincia.SelectedItem?.ToString()
            }.Where(p => !string.IsNullOrWhiteSpace(p));

            return string.Join(", ", partes);
        }

        private bool ExisteDocumento(SqlConnection cn, string documento, int excluirId)
        {
            using (var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Clientes WHERE numeroDocumento = @doc AND idCliente <> @id", cn))
            {
                cmd.Parameters.AddWithValue("@doc", documento);
                cmd.Parameters.AddWithValue("@id", excluirId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // =====================================================================
        //  GUARDAR / MODIFICAR
        // =====================================================================
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatosMinimos()) return;

            decimal limite = ParseMonto(txtLimiteCredito.Text);
            string dirCompleta = ComponerDireccionCompleta();

            using (var cn = new SqlConnection(_connectionString))
            {
                cn.Open();

                if (ExisteDocumento(cn, txtNumeroDocumento.Text.Trim(), 0))
                {
                    MessageBox.Show("Ya existe un cliente registrado con ese número de documento.",
                        "Documento duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        int nuevoIdCliente;
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO Clientes
                            (idTipoDocumento, numeroDocumento, nombre, apellido, idNacionalidad,
                             fechaNacimiento, estadoCivil, correo, direccion, referenciaDireccion,
                             limiteCredito, estado, fechaCreacion, idUsuarioCreacion)
                            VALUES
                            (@idTipoDocumento, @numeroDocumento, @nombre, @apellido, @idNacionalidad,
                             @fechaNacimiento, @estadoCivil, @correo, @direccion, @referenciaDireccion,
                             @limiteCredito, @estado, GETDATE(), @idUsuarioCreacion);
                            SELECT SCOPE_IDENTITY();", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@idTipoDocumento", Convert.ToInt32(cmbTipoDocumento.SelectedValue));
                            cmd.Parameters.AddWithValue("@numeroDocumento", txtNumeroDocumento.Text.Trim());
                            cmd.Parameters.AddWithValue("@nombre", txtNombres.Text.Trim());
                            cmd.Parameters.AddWithValue("@apellido", txtApellidos.Text.Trim());
                            cmd.Parameters.AddWithValue("@idNacionalidad", Convert.ToInt32(cmbNacionalidad.SelectedValue));
                            cmd.Parameters.AddWithValue("@fechaNacimiento",
                                dtpFechaNacimiento.Checked ? (object)dtpFechaNacimiento.Value.Date : DBNull.Value);
                            cmd.Parameters.AddWithValue("@estadoCivil",
                                cmbEstadoCivil.SelectedItem != null ? (object)cmbEstadoCivil.SelectedItem.ToString() : DBNull.Value);
                            cmd.Parameters.AddWithValue("@correo", string.IsNullOrWhiteSpace(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text.Trim());
                            cmd.Parameters.AddWithValue("@direccion", string.IsNullOrWhiteSpace(dirCompleta) ? (object)DBNull.Value : dirCompleta);
                            cmd.Parameters.AddWithValue("@referenciaDireccion", string.IsNullOrWhiteSpace(txtReferenciaDireccion.Text) ? (object)DBNull.Value : txtReferenciaDireccion.Text.Trim());
                            cmd.Parameters.AddWithValue("@limiteCredito", limite);
                            cmd.Parameters.Add("@estado", SqlDbType.NVarChar, 30).Value = swEstadoCliente.Checked ? "Activo" : "Inactivo";
                            cmd.Parameters.AddWithValue("@idUsuarioCreacion", _idUsuarioActual);

                            nuevoIdCliente = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        GuardarDatosRelacionados(cn, tx, nuevoIdCliente);

                        tx.Commit();
                        MessageBox.Show("Cliente registrado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarListadoClientes();
                        PrepararNuevoCliente();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        MessageBox.Show("No se pudo guardar el cliente. Se revirtieron los cambios.\nDetalle: " + ex.Message,
                            "Error de Transacción", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (_idClienteSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un cliente de la lista para modificar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidarDatosMinimos()) return;

            decimal limite = ParseMonto(txtLimiteCredito.Text);
            string dirCompleta = ComponerDireccionCompleta();

            using (var cn = new SqlConnection(_connectionString))
            {
                cn.Open();

                if (ExisteDocumento(cn, txtNumeroDocumento.Text.Trim(), _idClienteSeleccionado))
                {
                    MessageBox.Show("Ya existe otro cliente con ese número de documento.",
                        "Documento duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand(@"
                            UPDATE Clientes SET
                                idTipoDocumento = @idTipoDocumento,
                                numeroDocumento = @numeroDocumento,
                                nombre = @nombre,
                                apellido = @apellido,
                                idNacionalidad = @idNacionalidad,
                                fechaNacimiento = @fechaNacimiento,
                                estadoCivil = @estadoCivil,
                                correo = @correo,
                                direccion = @direccion,
                                referenciaDireccion = @referenciaDireccion,
                                limiteCredito = @limiteCredito,
                                estado = @estado,
                                fechaModificacion = GETDATE(),
                                idUsuarioModificacion = @idUsuarioModificacion
                            WHERE idCliente = @idCliente;", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@idCliente", _idClienteSeleccionado);
                            cmd.Parameters.AddWithValue("@idTipoDocumento", Convert.ToInt32(cmbTipoDocumento.SelectedValue));
                            cmd.Parameters.AddWithValue("@numeroDocumento", txtNumeroDocumento.Text.Trim());
                            cmd.Parameters.AddWithValue("@nombre", txtNombres.Text.Trim());
                            cmd.Parameters.AddWithValue("@apellido", txtApellidos.Text.Trim());
                            cmd.Parameters.AddWithValue("@idNacionalidad", Convert.ToInt32(cmbNacionalidad.SelectedValue));
                            cmd.Parameters.AddWithValue("@fechaNacimiento",
                                dtpFechaNacimiento.Checked ? (object)dtpFechaNacimiento.Value.Date : DBNull.Value);
                            cmd.Parameters.AddWithValue("@estadoCivil",
                                cmbEstadoCivil.SelectedItem != null ? (object)cmbEstadoCivil.SelectedItem.ToString() : DBNull.Value);
                            cmd.Parameters.AddWithValue("@correo", string.IsNullOrWhiteSpace(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text.Trim());
                            cmd.Parameters.AddWithValue("@direccion", string.IsNullOrWhiteSpace(dirCompleta) ? (object)DBNull.Value : dirCompleta);
                            cmd.Parameters.AddWithValue("@referenciaDireccion", string.IsNullOrWhiteSpace(txtReferenciaDireccion.Text) ? (object)DBNull.Value : txtReferenciaDireccion.Text.Trim());
                            cmd.Parameters.AddWithValue("@limiteCredito", limite);
                            cmd.Parameters.Add("@estado", SqlDbType.NVarChar, 30).Value = swEstadoCliente.Checked ? "Activo" : "Inactivo";
                            cmd.Parameters.AddWithValue("@idUsuarioModificacion", _idUsuarioActual);

                            cmd.ExecuteNonQuery();
                        }

                        foreach (string tabla in new[] { "ClienteTelefono", "ClienteGarante", "ClienteLaborales", "ClienteFamiliares", "ClienteReferencias" })
                        {
                            using (var del = new SqlCommand("DELETE FROM " + tabla + " WHERE idCliente = @idCliente", cn, tx))
                            {
                                del.Parameters.AddWithValue("@idCliente", _idClienteSeleccionado);
                                del.ExecuteNonQuery();
                            }
                        }

                        GuardarDatosRelacionados(cn, tx, _idClienteSeleccionado);

                        tx.Commit();
                        MessageBox.Show("Cliente actualizado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarListadoClientes(txtBuscarLista.Text.Trim());
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        MessageBox.Show("Error al actualizar el cliente.\nDetalle: " + ex.Message,
                            "Error de Transacción", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void GuardarDatosRelacionados(SqlConnection cn, SqlTransaction tx, int idCliente)
        {
            bool hayPrincipal = false;
            foreach (System.Data.DataRow r in _dtTelefonos.Rows)
            {
                string p = r["Principal"]?.ToString() ?? string.Empty;
                if (p == "Sí" || p == "Si" || p == "S�")
                {
                    hayPrincipal = true;
                    break;
                }
            }
            for (int i = 0; i < _dtTelefonos.Rows.Count; i++)
            {
                var row = _dtTelefonos.Rows[i];
                bool esPrincipal = hayPrincipal ? (row["Principal"]?.ToString() == "Sí") : (i == 0);

                using (var cmd = new SqlCommand(@"
                    INSERT INTO ClienteTelefono (idCliente, tipo, numero, principal)
                    VALUES (@idCliente, @tipo, @numero, @principal);", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);
                    cmd.Parameters.AddWithValue("@tipo", row["Tipo"].ToString());
                    cmd.Parameters.AddWithValue("@numero", row["Número"].ToString());
                    cmd.Parameters.AddWithValue("@principal", esPrincipal);
                    cmd.ExecuteNonQuery();
                }
            }

            if (_idGaranteSeleccionado.HasValue && _idGaranteSeleccionado.Value != idCliente)
            {
                using (var cmd = new SqlCommand(@"
                    INSERT INTO ClienteGarante (idCliente, idGarante, fechaAsignacion)
                    VALUES (@idCliente, @idGarante, GETDATE());", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);
                    cmd.Parameters.AddWithValue("@idGarante", _idGaranteSeleccionado.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            if (!string.IsNullOrWhiteSpace(txtEmpresa.Text) || !string.IsNullOrWhiteSpace(txtCargoOcupacion.Text))
            {
                decimal sueldo = ParseMonto(txtSueldo.Text);
                using (var cmd = new SqlCommand(@"
                    INSERT INTO ClienteLaborales
                    (idCliente, empresa, cargoOcupacion, tiempoLaborando, sueldo, telefonoEmpresa, direccionEmpresa)
                    VALUES
                    (@idCliente, @empresa, @cargoOcupacion, @tiempoLaborando, @sueldo, @telefonoEmpresa, @direccionEmpresa);", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);
                    cmd.Parameters.AddWithValue("@empresa", txtEmpresa.Text.Trim());
                    cmd.Parameters.AddWithValue("@cargoOcupacion", txtCargoOcupacion.Text.Trim());
                    cmd.Parameters.AddWithValue("@tiempoLaborando", txtTiempoLaborando.Text.Trim());
                    cmd.Parameters.AddWithValue("@sueldo", sueldo);
                    cmd.Parameters.AddWithValue("@telefonoEmpresa", txtTelefonoEmpresa.Text.Trim());
                    cmd.Parameters.AddWithValue("@direccionEmpresa", txtDireccionEmpresa.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }

            foreach (DataRow row in _dtFamiliares.Rows)
            {
                using (var cmd = new SqlCommand(@"
                    INSERT INTO ClienteFamiliares (idCliente, tipo, nombre, parentesco, telefono, direccion)
                    VALUES (@idCliente, @tipo, @nombre, @parentesco, @telefono, @direccion);", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);
                    cmd.Parameters.AddWithValue("@tipo", row["tipo"].ToString());
                    cmd.Parameters.AddWithValue("@nombre", row["nombre"].ToString());
                    cmd.Parameters.AddWithValue("@parentesco", row["parentesco"].ToString());
                    cmd.Parameters.AddWithValue("@telefono", row["telefono"].ToString());
                    cmd.Parameters.AddWithValue("@direccion", row["direccion"].ToString());
                    cmd.ExecuteNonQuery();
                }
            }

            foreach (DataRow row in _dtReferencias.Rows)
            {
                using (var cmd = new SqlCommand(@"
                    INSERT INTO ClienteReferencias (idCliente, nombre, telefono)
                    VALUES (@idCliente, @nombre, @telefono);", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);
                    cmd.Parameters.AddWithValue("@nombre", row["nombre"].ToString());
                    cmd.Parameters.AddWithValue("@telefono", row["telefono"].ToString());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // =====================================================================
        //  TELÉFONOS
        // =====================================================================
        private void BtnAgregarTelefono_Click(object sender, EventArgs e)
        {
            string numero = txtNumeroTelefono.Text.Trim();
            int digitos = numero.Count(char.IsDigit);

            if (digitos < 7)
            {
                MessageBox.Show("Ingrese un número telefónico válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumeroTelefono.Focus();
                return;
            }

            bool esPrincipal = chkTelefonoPrincipal.Checked || _dtTelefonos.Rows.Count == 0;
            if (esPrincipal)
            {
                foreach (DataRow r in _dtTelefonos.Rows)
                    r["Principal"] = "No";
            }

            _dtTelefonos.Rows.Add(
                0,
                cmbTipoTelefono.SelectedItem?.ToString() ?? "Celular",
                numero,
                esPrincipal ? "Sí" : "No",
                "✎  🗑"
            );

            txtNumeroTelefono.Clear();
            chkTelefonoPrincipal.Checked = false;
        }

        // Pasa el teléfono seleccionado al formulario para editarlo; al pulsar Agregar vuelve a la lista
        private void BtnModificarTelefono_Click(object sender, EventArgs e)
        {
            if (dgvTelefonos.CurrentRow == null || dgvTelefonos.CurrentRow.Index >= _dtTelefonos.Rows.Count) return;

            int idx = dgvTelefonos.CurrentRow.Index;
            DataRow row = _dtTelefonos.Rows[idx];

            int posTipo = cmbTipoTelefono.Items.IndexOf(row["Tipo"].ToString());
            cmbTipoTelefono.SelectedIndex = posTipo >= 0 ? posTipo : 0;
            txtNumeroTelefono.Text = row["Número"].ToString();
            chkTelefonoPrincipal.Checked = row["Principal"].ToString() == "Sí";

            _dtTelefonos.Rows.RemoveAt(idx);
            txtNumeroTelefono.Focus();
        }

        private void BtnQuitarTelefono_Click(object sender, EventArgs e)
        {
            if (dgvTelefonos.CurrentRow == null || dgvTelefonos.CurrentRow.Index >= _dtTelefonos.Rows.Count) return;
            _dtTelefonos.Rows.RemoveAt(dgvTelefonos.CurrentRow.Index);
        }

        // =====================================================================
        //  GARANTE
        // =====================================================================
        private void BuscarGaranteDesdeDatosGenerales()
        {
            txtDocumentoGarante.Text = txtDocGarante.Text.Trim();
            BtnBuscarGarante_Click(null, EventArgs.Empty);
        }

        private void BtnBuscarGarante_Click(object sender, EventArgs e)
        {
            string docGarante = txtDocumentoGarante.Text.Trim();
            if (string.IsNullOrWhiteSpace(docGarante))
            {
                _idGaranteSeleccionado = null;
                txtNombreGarante.Clear();
                txtTelefonoGarante.Clear();
                MostrarGaranteEnDatosGenerales();
                return;
            }

            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 1
                        c.idCliente,
                        (c.nombre + ' ' + c.apellido) AS NombreCompleto,
                        ISNULL((SELECT TOP 1 numero FROM ClienteTelefono WHERE idCliente = c.idCliente ORDER BY principal DESC), '') AS Telefono
                    FROM Clientes c
                    WHERE c.numeroDocumento = @doc
                       OR REPLACE(c.numeroDocumento, '-', '') = REPLACE(@doc, '-', '')", cn))
                {
                    cmd.Parameters.AddWithValue("@doc", docGarante);
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            int idEncontrado = Convert.ToInt32(rd["idCliente"]);
                            if (_idClienteSeleccionado > 0 && idEncontrado == _idClienteSeleccionado)
                            {
                                MessageBox.Show("El cliente no puede ser su propio garante.",
                                    "Regla de negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            _idGaranteSeleccionado = idEncontrado;
                            txtNombreGarante.Text = rd["NombreCompleto"].ToString();
                            txtTelefonoGarante.Text = rd["Telefono"].ToString();
                        }
                        else
                        {
                            _idGaranteSeleccionado = null;
                            txtNombreGarante.Clear();
                            txtTelefonoGarante.Clear();
                            MessageBox.Show("No se encontró ninguna persona con ese documento.",
                                "Garante", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error buscando el garante: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            MostrarGaranteEnDatosGenerales();
        }

        private void BtnSeleccionarGarante_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreGarante.Text) && string.IsNullOrWhiteSpace(txtDocumentoGarante.Text))
            {
                MessageBox.Show("Busque o ingrese los datos del garante antes de asignarlo.",
                    "Garante", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _dtGaranteAsignado.Clear();
            _dtGaranteAsignado.Rows.Add(
                txtNombreGarante.Text.Trim(),
                txtDocumentoGarante.Text.Trim(),
                txtTelefonoGarante.Text.Trim(),
                DateTime.Now.ToString("dd/MM/yyyy")
            );

            MostrarGaranteEnDatosGenerales();
        }

        // =====================================================================
        //  PANEL INFERIOR (Familiares / Referencias)
        // =====================================================================
        private void BtnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (_tabInferiorActual == "Familiares")
                _dtFamiliares.Rows.Add(0, "Familiar Cercano", "Nuevo Familiar", "Parentesco", "", "");
            else if (_tabInferiorActual == "Referencias")
                _dtReferencias.Rows.Add(0, "Nueva Referencia", "");
        }

        private void BtnQuitarDetalle_Click(object sender, EventArgs e)
        {
            if (dgvDetalleSecundario.CurrentRow == null) return;
            int idx = dgvDetalleSecundario.CurrentRow.Index;

            if (_tabInferiorActual == "Familiares" && idx < _dtFamiliares.Rows.Count)
                _dtFamiliares.Rows.RemoveAt(idx);
            else if (_tabInferiorActual == "Referencias" && idx < _dtReferencias.Rows.Count)
                _dtReferencias.Rows.RemoveAt(idx);
        }

        // =====================================================================
        //  SELECCIÓN DE UN CLIENTE EN LA LISTA
        // =====================================================================
        private void DgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvClientes.CurrentRow == null) return;
            if (dgvClientes.CurrentRow.Cells["idCliente"].Value == null) return;

            _idClienteSeleccionado = Convert.ToInt32(dgvClientes.CurrentRow.Cells["idCliente"].Value);
            CargarClientePorId(_idClienteSeleccionado);
            btnModificar.Enabled = true;
            btnGuardar.Enabled = false; // un cliente existente se actualiza con Modificar
        }

        private void CargarClientePorId(int idCliente)
        {
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                {
                    cn.Open();

                    using (var cmd = new SqlCommand("SELECT * FROM Clientes WHERE idCliente = @id", cn))
                    {
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        using (var rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                cmbTipoDocumento.SelectedValue = rd["idTipoDocumento"];
                                txtNumeroDocumento.Text = rd["numeroDocumento"]?.ToString() ?? string.Empty;
                                txtNombres.Text = rd["nombre"]?.ToString() ?? string.Empty;
                                txtApellidos.Text = rd["apellido"]?.ToString() ?? string.Empty;
                                cmbNacionalidad.SelectedValue = rd["idNacionalidad"];

                                if (rd["fechaNacimiento"] != DBNull.Value)
                                {
                                    dtpFechaNacimiento.Checked = true;
                                    dtpFechaNacimiento.Value = Convert.ToDateTime(rd["fechaNacimiento"]);
                                }
                                else
                                {
                                    dtpFechaNacimiento.Checked = false;
                                }

                                cmbEstadoCivil.SelectedItem = rd["estadoCivil"]?.ToString();
                                txtCorreo.Text = rd["correo"]?.ToString() ?? string.Empty;
                                txtDireccion.Text = rd["direccion"]?.ToString() ?? string.Empty;
                                txtReferenciaDireccion.Text = rd["referenciaDireccion"]?.ToString() ?? string.Empty;
                                txtLimiteCredito.Text = rd["limiteCredito"] != DBNull.Value
                                    ? FormatoMonto(Convert.ToDecimal(rd["limiteCredito"]))
                                    : "0.00";

                                bool activo = EsEstadoActivo(rd["estado"]);
                                swEstadoCliente.Checked = activo;
                                CambiarEstado(activo);

                                ActualizarResumenDireccion();
                                ActualizarResumenCrediticio(rd["fechaCreacion"], rd["fechaModificacion"]);
                            }
                        }
                    }

                    // Teléfonos
                    _dtTelefonos.Clear();
                    using (var cmd = new SqlCommand(
                        "SELECT idTelefono, tipo, numero, principal FROM ClienteTelefono WHERE idCliente = @id", cn))
                    {
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        using (var rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                bool ppal = rd["principal"] != DBNull.Value && Convert.ToBoolean(rd["principal"]);
                                _dtTelefonos.Rows.Add(
                                    Convert.ToInt32(rd["idTelefono"]),
                                    rd["tipo"]?.ToString() ?? "Celular",
                                    rd["numero"]?.ToString() ?? string.Empty,
                                    ppal ? "Sí" : "No",
                                    "✎  🗑"
                                );
                            }
                        }
                    }

                    // Garante
                    _idGaranteSeleccionado = null;
                    txtDocumentoGarante.Clear();
                    txtNombreGarante.Clear();
                    txtTelefonoGarante.Clear();
                    _dtGaranteAsignado.Clear();
                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 1
                            c.idCliente,
                            c.numeroDocumento,
                            (c.nombre + ' ' + c.apellido) AS NombreCompleto,
                            ISNULL((SELECT TOP 1 numero FROM ClienteTelefono WHERE idCliente = c.idCliente ORDER BY principal DESC), '') AS Telefono,
                            g.fechaAsignacion
                        FROM ClienteGarante g
                        INNER JOIN Clientes c ON c.idCliente = g.idGarante
                        WHERE g.idCliente = @id
                        ORDER BY g.fechaAsignacion DESC", cn))
                    {
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        using (var rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                string nombre = rd["NombreCompleto"].ToString();
                                string doc = rd["numeroDocumento"].ToString();
                                string tel = rd["Telefono"].ToString();

                                txtDocumentoGarante.Text = doc;
                                txtNombreGarante.Text = nombre;
                                txtTelefonoGarante.Text = tel;
                                _idGaranteSeleccionado = Convert.ToInt32(rd["idCliente"]);

                                string fecha = rd["fechaAsignacion"] != DBNull.Value
                                    ? Convert.ToDateTime(rd["fechaAsignacion"]).ToString("dd/MM/yyyy")
                                    : string.Empty;
                                _dtGaranteAsignado.Rows.Add(nombre, doc, tel, fecha);
                            }
                        }
                    }
                    MostrarGaranteEnDatosGenerales();

                    // Información laboral
                    txtEmpresa.Clear();
                    txtCargoOcupacion.Clear();
                    txtTiempoLaborando.Clear();
                    txtSueldo.Clear();
                    txtTelefonoEmpresa.Clear();
                    txtDireccionEmpresa.Clear();
                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 1 empresa, cargoOcupacion, tiempoLaborando, sueldo, telefonoEmpresa, direccionEmpresa
                        FROM ClienteLaborales WHERE idCliente = @id", cn))
                    {
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        using (var rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                txtEmpresa.Text = rd["empresa"]?.ToString() ?? string.Empty;
                                txtCargoOcupacion.Text = rd["cargoOcupacion"]?.ToString() ?? string.Empty;
                                txtTiempoLaborando.Text = rd["tiempoLaborando"]?.ToString() ?? string.Empty;
                                txtSueldo.Text = rd["sueldo"] != DBNull.Value
                                    ? FormatoMonto(Convert.ToDecimal(rd["sueldo"]))
                                    : string.Empty;
                                txtTelefonoEmpresa.Text = rd["telefonoEmpresa"]?.ToString() ?? string.Empty;
                                txtDireccionEmpresa.Text = rd["direccionEmpresa"]?.ToString() ?? string.Empty;
                            }
                        }
                    }

                    // Familiares
                    _dtFamiliares.Clear();
                    using (var da = new SqlDataAdapter(
                        "SELECT idFamiliar, tipo, nombre, parentesco, telefono, direccion FROM ClienteFamiliares WHERE idCliente = @id", cn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@id", idCliente);
                        da.Fill(_dtFamiliares);
                    }

                    // Referencias
                    _dtReferencias.Clear();
                    using (var da = new SqlDataAdapter(
                        "SELECT idReferencia, nombre, telefono FROM ClienteReferencias WHERE idCliente = @id", cn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@id", idCliente);
                        da.Fill(_dtReferencias);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando el cliente: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  CAMBIO DE SECCIONES
        // =====================================================================
        private void MostrarSeccionCentro(string seccion)
        {
            pnlSeccionDatosGenerales.Visible = seccion == "DatosGenerales";
            pnlSeccionDireccion.Visible = seccion == "Direccion";
            pnlSeccionTelefonos.Visible = seccion == "Telefonos";
            pnlSeccionCrediticios.Visible = seccion == "Crediticios";
            pnlSeccionMasInfo.Visible = seccion == "MasInfo";
        }

        private void MostrarSubTabMasInfo(string subTab)
        {
            pnlSubGarante.Visible = subTab == "Garante";
            pnlSubFamiliares.Visible = subTab == "Familiares";
            pnlSubLaboral.Visible = subTab == "Laboral";
        }

        private void CambiarTabInferior(string tab)
        {
            _tabInferiorActual = tab;

            bool editable = tab != "Laboral";
            btnAgregarDetalle.Enabled = editable;
            btnQuitarDetalle.Enabled = editable;

            if (tab == "Familiares")
            {
                dgvDetalleSecundario.DataSource = _dtFamiliares;
                btnAgregarDetalle.Text = "+ Agregar Familiar";
            }
            else if (tab == "Referencias")
            {
                dgvDetalleSecundario.DataSource = _dtReferencias;
                btnAgregarDetalle.Text = "+ Agregar Referencia";
            }
            else
            {
                // La información laboral se edita en Más información > Información laboral
                MostrarSeccionCentro("MasInfo");
                ResaltarSubTab(btnSubMasInfo);
                ResaltarSubTabMasInfo(btnSubTabLaboral);
                MostrarSubTabMasInfo("Laboral");
            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}