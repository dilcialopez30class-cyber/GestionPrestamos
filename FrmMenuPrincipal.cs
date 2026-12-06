using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FrmMenuPrincipal : Form
    {
        private readonly Color _colorNavActivo = Color.FromArgb(22, 128, 86);

        public FrmMenuPrincipal()
        {
            InitializeComponent();
            EnlazarFichasDesplegables();
        }

        public FrmMenuPrincipal(string usuario, string rol) : this()
        {
            if (lblUsuarioActual != null && !string.IsNullOrWhiteSpace(usuario))
                lblUsuarioActual.Text = usuario;

            if (lblRolActual != null && !string.IsNullOrWhiteSpace(rol))
                lblRolActual.Text = rol;
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            if (lblIndicadorModulo != null)
                lblIndicadorModulo.Text = "Aquí se mostrará la ventana que seleccione.";
        }

        private void EnlazarFichasDesplegables()
        {
            btnSecMantenimientos.Click += (s, e) =>
                AlternarFicha(flpMantenimientos, btnSecMantenimientos, "  ⚙   Mantenimientos");

            btnSecOperaciones.Click += (s, e) =>
                AlternarFicha(flpOperaciones, btnSecOperaciones, "  ⚙   Operaciones");

            btnConsultas.Click += (s, e) =>
                AlternarFicha(flpConsultas, btnConsultas, "  🔍   Consultas");

            btnReportes.Click += (s, e) =>
                AlternarFicha(flpReportes, btnReportes, "  📊   Reportes");

            btnTiposDoc.Click += (s, e) =>
            {
                MarcarBotonActivo(btnTiposDoc);
                MostrarModuloPendiente("Tipos de Documentos");
            };

            btnNacionalidades.Click += (s, e) =>
            {
                MarcarBotonActivo(btnNacionalidades);
                MostrarModuloPendiente("Nacionalidades");
            };

            btnTiposPlazo.Click += (s, e) =>
            {
                MarcarBotonActivo(btnTiposPlazo);
                MostrarModuloPendiente("Tipos de Plazo");
            };

            btnTiposAmort.Click += (s, e) =>
            {
                MarcarBotonActivo(btnTiposAmort);
                MostrarModuloPendiente("Tipos de Amortización");
            };

            btnConsultaGarantes.Click += (s, e) =>
            {
                MarcarBotonActivo(btnConsultaGarantes);
                MostrarModuloPendiente("Consulta Garantes");
            };

            btnConsultaUsuarios.Click += (s, e) =>
            {
                MarcarBotonActivo(btnConsultaUsuarios);
                MostrarModuloPendiente("Consulta Usuarios");
            };

            btnConsultaMora.Click += (s, e) =>
            {
                MarcarBotonActivo(btnConsultaMora);
                MostrarModuloPendiente("Consulta Cartera y Mora");
            };

            btnReporteIngresos.Click += (s, e) =>
            {
                MarcarBotonActivo(btnReporteIngresos);
                MostrarModuloPendiente("Reporte de Ingresos");
            };
        }

        private void AlternarFicha(FlowLayoutPanel contenedor, Guna.UI2.WinForms.Guna2Button encabezado, string tituloBase)
        {
            bool abrir = !contenedor.Visible;
            contenedor.Visible = abrir;

            int anchoTotal = encabezado.Width;
            string flecha = abrir ? "⌄" : "›";
            int espacios = Math.Max(4, (anchoTotal / 8) - tituloBase.Length);
            encabezado.Text = tituloBase + new string(' ', espacios) + flecha;
        }

        private void MarcarBotonActivo(Guna.UI2.WinForms.Guna2Button activo)
        {
            var navegables = new[]
            {
                btnClientes,
                btnTiposDoc,
                btnNacionalidades,
                btnTiposPlazo,
                btnTiposPrestamo,
                btnTiposAmort,
                btnUsuarios,
                btnAperturaPrestamo,
                btnRecibos,
                btnRenovacion,
               
                btnConsultaCliente,
                btnConsultaPrestamos,
                btnConsultaTiposPrestamos,
                btnConsultaGarantes,
                btnConsultaUsuarios,
                btnConsultaMora,
                btnReportePrestamos,
                btnReporteCartera,
                btnReporteIngresos
            };

            foreach (var btn in navegables)
            {
                bool esActivo = activo != null && btn == activo;
                btn.FillColor = esActivo ? _colorNavActivo : Color.Transparent;
                btn.ForeColor = esActivo ? Color.White : Color.FromArgb(236, 253, 245);
                btn.Font = new Font(btn.Font, esActivo ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void MostrarModuloPendiente(string nombreModulo)
        {
            if (lblIndicadorModulo != null)
                lblIndicadorModulo.Text = $"Módulo seleccionado: {nombreModulo}";

            MessageBox.Show($"El módulo de \"{nombreModulo}\" aún está en construcción o pendiente de conectar.",
                "Módulo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (lblIndicadorModulo != null)
                lblIndicadorModulo.Text = "Aquí se mostrará la ventana que seleccione.";
        }

        private void AbrirFormularioModal(Form formulario, string nombreModulo)
        {
            if (lblIndicadorModulo != null)
                lblIndicadorModulo.Text = $"Abriendo: {nombreModulo}";

            using (formulario)
            {
                formulario.ShowDialog(this);
            }

            if (lblIndicadorModulo != null)
                lblIndicadorModulo.Text = "Aquí se mostrará la ventana que seleccione.";
        }

        // --- MANTENIMIENTOS ---
        private void btnClientes_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnClientes);
            AbrirFormularioModal(new FrmClientes(), "Clientes");
        }

        private void btnTiposPrestamo_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnTiposPrestamo);
            AbrirFormularioModal(new FrmTiposPrestamo(), "Tipos de Préstamo");
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnUsuarios);
            AbrirFormularioModal(new FrmUsuarios(), "Usuarios");
        }

        // --- OPERACIONES ---
        private void btnAperturaPrestamo_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnAperturaPrestamo);
            MostrarModuloPendiente("Apertura de Préstamos");
        }

        private void btnRecibos_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnRecibos);
            MostrarModuloPendiente("Recibos de Ingresos");
        }

        private void btnRenovacion_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnRenovacion);
            MostrarModuloPendiente("Renovación de Préstamos");
        }

        // --- CONSULTAS ---
      
        

        private void btnConsultaCliente_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnConsultaCliente);
            AbrirFormularioModal(new FormConsultasCliente(), "Consulta Clientes");
        }

        private void btnConsultaPrestamos_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnConsultaPrestamos);
            AbrirFormularioModal(new FormConsultaPrestamos(), "Consulta Préstamos");
        }

        private void btnConsultaTiposPrestamos_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnConsultaTiposPrestamos);
            AbrirFormularioModal(new FormConsultaTiposPrestamos(), "Tipos de Préstamo");
        }

        // --- SALIR / CERRAR SESIÓN ---
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}