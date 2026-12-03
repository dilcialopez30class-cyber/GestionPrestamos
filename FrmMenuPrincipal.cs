using Microsoft.Data.SqlClient;
using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FrmMenuPrincipal : Form
    {
        private static readonly CultureInfo CulturaRD = new CultureInfo("es-DO");

        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            CargarResumenDashboardDesdeBD();
        }

        private void CargarResumenDashboardDesdeBD()
        {
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    int totalClientes = ObtenerEscalarEntero(conexion,
                        "SELECT COUNT(*) FROM Clientes WHERE estado = 'Activo'");

                    int totalTipos = ObtenerEscalarEntero(conexion,
                        "SELECT COUNT(*) FROM TiposPrestamo WHERE estado = 1");

                    ActualizarEtiquetaSiExiste("lblTotalClientes", totalClientes.ToString("N0", CulturaRD));
                    ActualizarEtiquetaSiExiste("lblTotalTiposPrestamo", totalTipos.ToString("N0", CulturaRD));
                    ActualizarEtiquetaSiExiste("lblTotalCajas", "0");
                    ActualizarEtiquetaSiExiste("lblSaldoTotal", $"RD$ {0m.ToString("N2", CulturaRD)}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar resumen del dashboard: {ex.Message}");
            }
        }

        private int ObtenerEscalarEntero(SqlConnection conexion, string sql)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conexion))
            {
                object resultado = cmd.ExecuteScalar();
                return resultado != null && resultado != DBNull.Value ? Convert.ToInt32(resultado) : 0;
            }
        }

        private void ActualizarEtiquetaSiExiste(string nombreControl, string valor)
        {
            if (this.Controls.Find(nombreControl, true).FirstOrDefault() is Label lbl)
            {
                lbl.Text = valor;
            }
        }

        private void AbrirFormularioModal(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(this);
            }
            CargarResumenDashboardDesdeBD();
        }

        // --- MENÚ LATERAL: MÓDULOS GENERALES ---
        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormularioModal(new FrmClientes());
        }

        private void btnTiposPrestamo_Click(object sender, EventArgs e)
        {
            AbrirFormularioModal(new FrmTiposPrestamo());
        }

        private void btnAperturaPrestamo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Apertura de Préstamos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRecibos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Recibo de Ingresos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRenovacion_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Renovación de Préstamos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnConsultas_Click(object sender, EventArgs e)
        {
            AbrirFormularioModal(new FormConsultas());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        // --- ACCESOS RÁPIDOS: ACCIONES Y VISTAS PUNTUALES ---
        private void cardNuevoCliente_Click(object sender, EventArgs e)
        {
            AbrirFormularioModal(new FrmClientes());
        }

        private void cardCalcularApertura_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Acceso rápido: Simular y calcular apertura de préstamo.", "Acceso Rápido", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cardCobrarCuota_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Acceso rápido: Registrar cobro de cuota / recibo.", "Acceso Rápido", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cardPrestamosActivos_Click(object sender, EventArgs e)
        {
            AbrirFormularioModal(new FormConsultaPrestamos());
        }

        private void cardCarteraMora_Click(object sender, EventArgs e)
        {
            AbrirFormularioModal(new FormConsultasCliente());
        }

        private void cardRenovarActivo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Acceso rápido: Renovar préstamo activo.", "Acceso Rápido", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnConsultaCliente_Click(object sender, EventArgs e)
        {
            AbrirFormularioModal(new FormConsultasCliente());
        }

        private void btnConsultaPrestamos_Click(object sender, EventArgs e)
        {
            AbrirFormularioModal(new FormConsultaPrestamos());
        }

        private void btnConsultaTiposPrestamos_Click(object sender, EventArgs e)
        {
            AbrirFormularioModal(new FormConsultaTiposPrestamos());
        }
    }
}