using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public partial class FrmClientes : Form
    {
        private DataTable tablaClientes = new DataTable();

        public FrmClientes()
        {
            InitializeComponent();
            FrmClientes_Load(this, EventArgs.Empty);
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            ConfigurarCombos();
            CrearTablaPrueba();
            ActualizarEstadoVisual();
            ActualizarPieDePagina();
        }

        private void ConfigurarCombos()
        {
            Guna.UI2.WinForms.Guna2ComboBox cmbTipo = this.Controls.Find("cmbTipoDocumento", true).FirstOrDefault() as Guna.UI2.WinForms.Guna2ComboBox;
            if (cmbTipo != null)
            {
                if (cmbTipo.Items.Count == 0)
                    cmbTipo.Items.AddRange(new object[] { "Seleccione...", "Cédula", "Pasaporte", "RNC" });
                cmbTipo.SelectedIndex = 0;
            }

            Guna.UI2.WinForms.Guna2ComboBox cmbNac = this.Controls.Find("cmbNacionalidad", true).FirstOrDefault() as Guna.UI2.WinForms.Guna2ComboBox;
            if (cmbNac != null)
            {
                if (cmbNac.Items.Count == 0)
                    cmbNac.Items.AddRange(new object[] { "Seleccione...", "Dominicana", "Estadounidense", "Otra" });
                cmbNac.SelectedIndex = 0;
            }
        }

        private void CrearTablaPrueba()
        {
            Guna.UI2.WinForms.Guna2DataGridView dgv = this.Controls.Find("dgvClientes", true).FirstOrDefault() as Guna.UI2.WinForms.Guna2DataGridView
                ?? this.Controls.Find("guna2DataGridView1", true).FirstOrDefault() as Guna.UI2.WinForms.Guna2DataGridView;

            if (dgv == null) return;

            tablaClientes = new DataTable();
            tablaClientes.Columns.Add("#", typeof(int));
            tablaClientes.Columns.Add("Documento", typeof(string));
            tablaClientes.Columns.Add("Nombres", typeof(string));
            tablaClientes.Columns.Add("Apellidos", typeof(string));
            tablaClientes.Columns.Add("Teléfono", typeof(string));
            tablaClientes.Columns.Add("Estado", typeof(string));

            tablaClientes.Rows.Add(1, "001-1234567-8", "María Rodríguez", "González Pérez", "809-555-1234", "Activo");
            tablaClientes.Rows.Add(2, "031-1234567-2", "José Martínez", "López García", "809-555-5678", "Activo");
            tablaClientes.Rows.Add(3, "402-1234567-5", "Ana Pérez", "Rodríguez Díaz", "809-555-8765", "Activo");

            dgv.AutoGenerateColumns = false;
            if (dgv.Columns.Count >= 6)
            {
                dgv.Columns[0].DataPropertyName = "#";
                dgv.Columns[1].DataPropertyName = "Documento";
                dgv.Columns[2].DataPropertyName = "Nombres";
                dgv.Columns[3].DataPropertyName = "Apellidos";
                dgv.Columns[4].DataPropertyName = "Teléfono";
                dgv.Columns[5].DataPropertyName = "Estado";
            }

            dgv.DataSource = tablaClientes;
        }

        private void ActualizarEstadoVisual()
        {
            Guna.UI2.WinForms.Guna2ToggleSwitch toggle = this.Controls.Find("tglEstado", true).FirstOrDefault() as Guna.UI2.WinForms.Guna2ToggleSwitch
                ?? this.Controls.Find("guna2ToggleSwitch1", true).FirstOrDefault() as Guna.UI2.WinForms.Guna2ToggleSwitch;

            Label lblEst = this.Controls.Find("lblEstado", true).FirstOrDefault() as Label;

            if (toggle != null && lblEst != null)
            {
                bool activo = toggle.Checked;
                lblEst.Text = activo ? "Activo" : "Inactivo";
                lblEst.ForeColor = activo ? Color.FromArgb(15, 118, 82) : Color.FromArgb(100, 116, 139);
            }
        }

        private void ActualizarPieDePagina()
        {
            Label lblTotal = this.Controls.Find("lblTotalClientes", true).FirstOrDefault() as Label;
            if (lblTotal != null)
                lblTotal.Text = $"Total de clientes: {tablaClientes.Rows.Count}";

            Label lblFecha = this.Controls.Find("lblFechaHora", true).FirstOrDefault() as Label;
            if (lblFecha != null)
                lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
        }

        private void FiltrarClientes(string texto)
        {
            if (tablaClientes.Columns.Count == 0) return;

            string filtro = texto.Trim().Replace("'", "''");
            DataView dv = tablaClientes.DefaultView;

            if (string.IsNullOrWhiteSpace(filtro))
                dv.RowFilter = string.Empty;
            else
                dv.RowFilter = $"Documento LIKE '%{filtro}%' OR Nombres LIKE '%{filtro}%' OR Apellidos LIKE '%{filtro}%' OR Teléfono LIKE '%{filtro}%'";
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void tglEstado_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEstadoVisual();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            FiltrarClientes(((Guna.UI2.WinForms.Guna2TextBox)sender).Text);
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}