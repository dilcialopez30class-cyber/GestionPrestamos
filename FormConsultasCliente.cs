using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FormConsultasCliente : Form
    {
        public FormConsultasCliente()
        {
            InitializeComponent();
            this.Load += FormConsultasCliente_Load;
            dgvClientes.DataBindingComplete += (s, e) => ConfigurarColumnas();
        }

        private void ConfigurarColumnas()
        {
            // Reparto del ancho disponible: correo y dirección necesitan más
            // espacio que el identificador o el estado.
            var anchos = new System.Collections.Generic.Dictionary<string, int>
            {
                { "ID", 55 },
                { "Documento", 110 },
                { "Nombre", 100 },
                { "Apellido", 100 },
                { "Correo", 200 },
                { "Direccion", 180 },
                { "Estado", 80 }
            };

            foreach (DataGridViewColumn columna in dgvClientes.Columns)
            {
                int peso;
                if (anchos.TryGetValue(columna.Name, out peso))
                    columna.FillWeight = peso;
            }
        }

        private void FormConsultasCliente_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void CargarClientes(string filtroTexto = "", string estadoSeleccionado = "Todos", string filtroDocumento = "")
        {
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    string sql = @"
                        SELECT
                            idCliente AS ID,
                            numeroDocumento AS Documento,
                            nombre AS Nombre,
                            apellido AS Apellido,
                            correo AS Correo,
                            direccion AS Direccion,
                            CASE WHEN UPPER(LTRIM(RTRIM(CONVERT(nvarchar(30), estado))))
                                      IN ('1', 'ACTIVO', 'ACTIVE') THEN 'Activo' ELSE 'Inactivo' END AS Estado
                        FROM Clientes
                        WHERE 1 = 1";

                    if (!string.IsNullOrWhiteSpace(filtroTexto))
                    {
                        sql += @"
                          AND (
                              CAST(idCliente AS NVARCHAR(50)) LIKE @Filtro
                              OR nombre LIKE @Filtro
                              OR apellido LIKE @Filtro
                              OR numeroDocumento LIKE @Filtro
                              OR ISNULL(correo, '') LIKE @Filtro
                          )";
                    }

                    if (!string.IsNullOrWhiteSpace(filtroDocumento))
                    {
                        sql += " AND numeroDocumento LIKE @Documento";
                    }

                    if (estadoSeleccionado.Equals("Activo", StringComparison.OrdinalIgnoreCase))
                    {
                        sql += " AND UPPER(LTRIM(RTRIM(CONVERT(nvarchar(30), estado)))) IN ('1', 'ACTIVO', 'ACTIVE')";
                    }
                    else if (estadoSeleccionado.Equals("Inactivo", StringComparison.OrdinalIgnoreCase))
                    {
                        sql += " AND UPPER(LTRIM(RTRIM(CONVERT(nvarchar(30), estado)))) NOT IN ('1', 'ACTIVO', 'ACTIVE')";
                    }

                    sql += " ORDER BY idCliente DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {
                        if (!string.IsNullOrWhiteSpace(filtroTexto))
                        {
                            cmd.Parameters.Add("@Filtro", SqlDbType.NVarChar, 150).Value = $"%{filtroTexto.Trim()}%";
                        }

                        if (!string.IsNullOrWhiteSpace(filtroDocumento))
                        {
                            cmd.Parameters.Add("@Documento", SqlDbType.NVarChar, 80).Value = $"%{filtroDocumento.Trim()}%";
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable tabla = new DataTable();
                            adapter.Fill(tabla);

                            DataGridView dgv = BuscarControl<DataGridView>();
                            if (dgv != null)
                            {
                                dgv.DataSource = tabla;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar clientes: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private T BuscarControl<T>() where T : Control
        {
            return this.Controls.OfType<T>().FirstOrDefault()
                ?? EnumerarControles(this).OfType<T>().FirstOrDefault();
        }

        private System.Collections.Generic.IEnumerable<Control> EnumerarControles(Control padre)
        {
            foreach (Control ctrl in padre.Controls)
            {
                yield return ctrl;
                foreach (Control hijo in EnumerarControles(ctrl))
                {
                    yield return hijo;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ComboBox cboEstado = BuscarControl<ComboBox>();
            string estado = cboEstado?.SelectedItem?.ToString() ?? "Todos";

            CargarClientes(textNombre.Text, estado, textDocumento.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Guna.UI2.WinForms.Guna2TextBox txt in EnumerarControles(this).OfType<Guna.UI2.WinForms.Guna2TextBox>())
            {
                txt.Clear();
            }

            foreach (TextBox txt in EnumerarControles(this).OfType<TextBox>())
            {
                txt.Clear();
            }

            foreach (Guna.UI2.WinForms.Guna2ComboBox cbo in EnumerarControles(this).OfType<Guna.UI2.WinForms.Guna2ComboBox>())
            {
                if (cbo.Items.Count > 0)
                {
                    cbo.SelectedIndex = 0;
                }
            }

            foreach (ComboBox cbo in EnumerarControles(this).OfType<ComboBox>())
            {
                if (cbo.Items.Count > 0)
                {
                    cbo.SelectedIndex = 0;
                }
            }

            CargarClientes();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}