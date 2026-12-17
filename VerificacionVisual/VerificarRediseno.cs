using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using GestionPrestamos;

internal static class VerificarRediseno
{
    private static readonly string Salida = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
        "VerificacionVisual", "Rediseno_20261216");
    private static readonly List<string> Problemas = new List<string>();
    private static readonly List<string> Pruebas = new List<string>();

    [STAThread]
    private static int Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Directory.CreateDirectory(Salida);
        MethodInfo aplicar = typeof(FrmClientes).Assembly.GetType("GestionPrestamos.UiTheme")
            .GetMethod("Aplicar", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        using (FrmClientes clientes = new FrmClientes())
        {
            Preparar(clientes, new Size(1344, 768));
            clientes.Show();
            clientes.WindowState = FormWindowState.Normal;
            clientes.Size = new Size(1344, 768);
            Control nav = clientes.Controls.Find("pnlNavSidebar", true).FirstOrDefault();
            if (nav != null) { nav.Visible = false; nav.Dock = DockStyle.None; nav.Size = Size.Empty; }
            aplicar.Invoke(null, new object[] { clientes });
            Actualizar(clientes);

            DataGridView grid = (DataGridView)clientes.Controls.Find("dgvClientes", true)[0];
            Pruebas.Add("Clientes cargados desde SQL Server: " + grid.Rows.Count);
            if (grid.Rows.Count == 0) Problemas.Add("La lista real de clientes está vacía.");

            Guna.UI2.WinForms.Guna2TextBox buscar = (Guna.UI2.WinForms.Guna2TextBox)clientes.Controls.Find("txtBuscarLista", true)[0];
            buscar.Text = "Pedro";
            Actualizar(clientes);
            Pruebas.Add("Buscador 'Pedro': " + grid.Rows.Count + " registro(s).");
            if (grid.Rows.Count != 1) Problemas.Add("El buscador de clientes no devolvió el registro esperado.");
            buscar.Clear();
            Actualizar(clientes);

            if (grid.Rows.Count > 0)
            {
                grid.CurrentCell = grid.Rows[0].Cells["NombreCompleto"];
                MethodInfo seleccionar = typeof(FrmClientes).GetMethod("DgvClientes_CellClick",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                seleccionar.Invoke(clientes, new object[] { grid,
                    new DataGridViewCellEventArgs(grid.Columns["NombreCompleto"].Index, 0) });
                Actualizar(clientes);
                Control modificar = clientes.Controls.Find("btnModificar", true)[0];
                Pruebas.Add("Selección real de cliente; Modificar habilitado: " + modificar.Enabled);
                if (!modificar.Enabled) Problemas.Add("No se habilitó Modificar al seleccionar un cliente.");
            }

            string[] tabs = { "btnSubDatosGenerales", "btnSubDireccion", "btnSubTelefonos", "btnSubCrediticios", "btnSubMasInfo" };
            foreach (string tab in tabs)
            {
                Control boton = clientes.Controls.Find(tab, true)[0];
                ((IButtonControl)boton).PerformClick();
                Actualizar(clientes);
                Capturar(clientes, "Clientes_" + tab.Replace("btnSub", ""));
            }

            Control nuevo = clientes.Controls.Find("btnNuevo", true)[0];
            ((IButtonControl)nuevo).PerformClick();
            Actualizar(clientes);
            Control resumen = clientes.Controls.Find("lblResDirProvincia", true)[0];
            Pruebas.Add("Botón Nuevo limpia dirección: " + (resumen.Text == "No hay una dirección registrada"));
            if (resumen.Text != "No hay una dirección registrada")
                Problemas.Add("El resumen vacío de dirección no muestra el mensaje solicitado.");
        }

        File.WriteAllLines(Path.Combine(Salida, "Resultado.txt"), Pruebas.Concat(new[] { "" })
            .Concat(Problemas.Select(p => "PROBLEMA: " + p)));
        Console.WriteLine("Capturas: " + Salida);
        foreach (string prueba in Pruebas) Console.WriteLine(prueba);
        Console.WriteLine("Problemas: " + Problemas.Count);
        foreach (string problema in Problemas) Console.WriteLine(problema);
        return Problemas.Count == 0 ? 0 : 1;
    }

    private static void Preparar(Form formulario, Size tamaño)
    {
        formulario.StartPosition = FormStartPosition.Manual;
        formulario.Location = new Point(0, 0);
        formulario.FormBorderStyle = FormBorderStyle.None;
        formulario.ShowInTaskbar = false;
        formulario.TopMost = true;
        formulario.Size = tamaño;
    }

    private static void Actualizar(Form formulario)
    {
        formulario.PerformLayout();
        formulario.BringToFront();
        formulario.Refresh();
        Application.DoEvents();
        System.Threading.Thread.Sleep(120);
        Application.DoEvents();
    }

    private static void Capturar(Form formulario, string nombre)
    {
        Actualizar(formulario);
        using (Bitmap bmp = new Bitmap(formulario.Width, formulario.Height))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.CopyFromScreen(formulario.Left, formulario.Top, 0, 0, formulario.Size);
            bmp.Save(Path.Combine(Salida, nombre + ".png"));
        }
        Auditar(formulario, formulario, nombre);
    }

    private static void Auditar(Form formulario, Control padre, string pantalla)
    {
        foreach (Control c in padre.Controls)
        {
            if (!c.Visible || c.Width <= 0 || c.Height <= 0) continue;
            ScrollableControl scroll = padre as ScrollableControl;
            bool permiteDesplazamiento = scroll != null && scroll.AutoScroll;
            if (!permiteDesplazamiento && !(padre is Form))
            {
                Rectangle area = padre.ClientRectangle;
                if (c.Left < -2 || c.Top < -2 || c.Right > area.Width + 2 || c.Bottom > area.Height + 2)
                {
                    string detalle = pantalla + ": " + c.Name + " fuera de " + padre.Name +
                        " " + c.Bounds + " / " + area;
                    if (!Problemas.Contains(detalle)) Problemas.Add(detalle);
                }
            }
            if (c.HasChildren) Auditar(formulario, c, pantalla);
        }
    }
}
