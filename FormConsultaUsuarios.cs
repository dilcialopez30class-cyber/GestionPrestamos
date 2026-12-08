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
            dgv.DataBindingComplete += (s, e) => ConfigurarColumnas();
        }

        private void ConfigurarColumnas()
        {
            var titulos = new System.Collections.Generic.Dictionary<string, string>
            {
                { "idUsuario", "ID" },
                { "nombres", "Nombres" },
                { "apellidos", "Apellidos" },
                { "usuario", "Usuario" },
                { "rol", "Rol" },
                { "estado", "Estado" },
                { "fechaCreacion", "Fecha creación" }
            };

            foreach (DataGridViewColumn columna in dgv.Columns)
            {
                string titulo;
                if (titulos.TryGetValue(columna.Name, out titulo))
                    columna.HeaderText = titulo;
            }
        }

        private void Cargar()
        {
            try
            {
                using (var cn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP 500
    idUsuario,
    nombres,
    apellidos,
    nombreUsuario AS usuario,
    rol,
    estado,
    fechaCreacion
FROM Usuarios
WHERE (@f = ''
   OR nombres LIKE '%' + @f + '%'
   OR apellidos LIKE '%' + @f + '%'
   OR nombreUsuario LIKE '%' + @f + '%')
ORDER BY nombres, apellidos", cn))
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
