using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPrestamos
{
    public partial class FormConsultaTiposPrestamos : Form
    {
        private readonly string _cs =
            System.Configuration.ConfigurationManager.ConnectionStrings["GestionPrestamos"]?.ConnectionString
            ?? "Server=localhost;Database=GestionPrestamos;Trusted_Connection=True;TrustServerCertificate=True;";

        public FormConsultaTiposPrestamos()
        {
            InitializeComponent();
            this.Load += FormConsultaTiposPrestamos_Load;
            btnBuscar.Click += (s, e) => CargarTipos();
            btnVolver.Click += (s, e) => LimpiarFiltros();
            btnSalir.Click += (s, e) => this.Close();
            dataGridView1.DataBindingComplete += (s, e) => ConfigurarColumnas();
        }

        private void FormConsultaTiposPrestamos_Load(object sender, EventArgs e)
        {
            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;
            CargarTipos();
        }

        private void CargarTipos()
        {
            try
            {
                string estado = cmbEstado.SelectedItem != null
                    ? cmbEstado.SelectedItem.ToString()
                    : "Todos";

                using (var cn = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP 500
    idTipoPrestamo,
    nombre,
    descripcion,
    CASE WHEN estado = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado
FROM TiposPrestamo
WHERE (@nombre = '' OR nombre LIKE '%' + @nombre + '%')
  AND (@estado = 'Todos'
       OR (@estado = 'Activo' AND estado = 1)
       OR (@estado = 'Inactivo' AND estado = 0))
ORDER BY nombre", cn))
                {
                    cmd.Parameters.AddWithValue("@nombre", (textNombre.Text ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@estado", estado);

                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar tipos de préstamos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFiltros()
        {
            textNombre.Text = string.Empty;
            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;
            CargarTipos();
        }

        private void ConfigurarColumnas()
        {
            var titulos = new Dictionary<string, string>
            {
                { "idTipoPrestamo", "ID" },
                { "nombre", "Tipo de préstamo" },
                { "descripcion", "Descripción" },
                { "Estado", "Estado" }
            };

            foreach (DataGridViewColumn columna in dataGridView1.Columns)
            {
                string titulo;
                if (titulos.TryGetValue(columna.Name, out titulo))
                    columna.HeaderText = titulo;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
