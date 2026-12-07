using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormConsultaUsuarios : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        public FormConsultaUsuarios()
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
SELECT TOP 500
    idUsuario,
    nombre,
    apellido,
    usuario,
    rol,
    estado,
    fechaCreacion
FROM Usuarios
WHERE (@f = ''
   OR nombre LIKE '%' + @f + '%'
   OR apellido LIKE '%' + @f + '%'
   OR usuario LIKE '%' + @f + '%')
ORDER BY nombre, apellido", cn))
                {
                    cmd.Parameters.AddWithValue("@f", (txtFiltro.Text ?? "").Trim());
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
