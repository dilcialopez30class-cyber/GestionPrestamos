using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormConsultaCarteraMora : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        public FormConsultaCarteraMora()
        {
            InitializeComponent();
            this.Load += (s, e) => Cargar();
            btnBuscar.Click += (s, e) => Cargar();
        }

        private void Cargar()
        {
            try
            {
                using (var cn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(@"
SELECT 
    p.idPrestamo,
    p.numeroPrestamo AS Prestamo,
    (cl.nombre + ' ' + cl.apellido) AS Cliente,
    p.estado,
    p.capitalPendiente,
    ISNULL((SELECT SUM(pc.moraAcumulada - ISNULL(pc.moraPagada,0)) FROM PrestamosCuotas pc WHERE pc.idPrestamo = p.idPrestamo AND pc.estado <> 'Pagada'),0) AS MoraPendiente,
    ISNULL((SELECT COUNT(*) FROM PrestamosCuotas pc WHERE pc.idPrestamo = p.idPrestamo AND pc.fechaPago < CAST(GETDATE() AS DATE) AND pc.estado <> 'Pagada' AND pc.estado <> 'Cancelada'),0) AS CuotasVencidas
FROM Prestamo p
INNER JOIN Clientes cl ON cl.idCliente = p.idCliente
WHERE (@f = '' OR p.numeroPrestamo LIKE '%' + @f + '%' OR (cl.nombre + ' ' + cl.apellido) LIKE '%' + @f + '%')
  AND ISNULL(p.estado,'') = 'Activo'
ORDER BY p.fechaApertura DESC", cn))
                {
                    cmd.Parameters.AddWithValue("@f", (txtFiltro.Text ?? "").Trim());
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar cartera/mora: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
