using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using GestionPrestamos;

internal static class VerificarDiseno
{
    private static readonly string Salida = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VerificacionVisual", "Nueva");
    private static readonly List<string> Problemas = new List<string>();

    [STAThread]
    private static int Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Directory.CreateDirectory(Salida);
        Type[] tipos =
        {
            typeof(FrmNacionalidades), typeof(FrmTiposDocumento), typeof(FrmTiposPlazo),
            typeof(FrmTiposAmortizacion), typeof(FrmTiposPrestamo), typeof(FrmUsuarios),
            typeof(FrmAperturaPrestamo), typeof(FormAmortizacion), typeof(FormRecibosIngreso),
            typeof(FormRenovacionPrestamo), typeof(FormConsultasCliente), typeof(FormConsultaGarantes),
            typeof(FormConsultaTiposPrestamos), typeof(FormConsultaUsuarios), typeof(FormConsultaCuotas),
            typeof(FormConsultaPrestamos), typeof(FormConsultaCarteraMora), typeof(FormConsultaRecibos),
            typeof(FormConsultaRenovaciones), typeof(FrmBuscarCliente), typeof(FormBuscarPrestamoSimple),
            typeof(FrmClientes), typeof(FrmMenuPrincipal)
        };

        MethodInfo aplicar = typeof(FrmLogin).Assembly.GetType("GestionPrestamos.UiTheme")
            .GetMethod("Aplicar", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        foreach (Type tipo in tipos)
        {
            try
            {
                using (Form f = tipo == typeof(FrmBuscarCliente)
                    ? (Form)Activator.CreateInstance(tipo, new object[] { "" })
                    : (Form)Activator.CreateInstance(tipo))
                {
                    DesactivarLoad(f);
                    f.StartPosition = FormStartPosition.Manual;
                    f.Location = new Point(0, 0);
                    f.TopMost = true;
                    f.ShowInTaskbar = false;
                    f.Size = tipo == typeof(FrmClientes) || tipo == typeof(FrmMenuPrincipal)
                        ? new Size(1280, 720) : new Size(1100, 720);
                    f.Show();
                    aplicar.Invoke(null, new object[] { f });
                    CrearControles(f);
                    f.PerformLayout();
                    f.Refresh();
                    Application.DoEvents();

                    if (f is FrmMenuPrincipal)
                    {
                        f.GetType().GetMethod("MostrarInicio", BindingFlags.Instance | BindingFlags.NonPublic)
                            .Invoke(f, null);
                        f.PerformLayout();
                        f.Refresh();
                    }

                    if (f is FrmClientes)
                    {
                        Control nav = f.Controls.Find("pnlNavSidebar", true).FirstOrDefault();
                        if (nav != null) { nav.Visible = false; nav.Dock = DockStyle.None; nav.Size = Size.Empty; }
                        Capturar(f, "FrmClientes_DatosGenerales");
                        string[] tabs = { "btnSubDireccion", "btnSubTelefonos", "btnSubCrediticios", "btnSubMasInfo" };
                        foreach (string tab in tabs)
                        {
                            Control boton = f.Controls.Find(tab, true).FirstOrDefault();
                            if (boton != null) ((IButtonControl)boton).PerformClick();
                            f.PerformLayout();
                            Application.DoEvents();
                            Capturar(f, "FrmClientes_" + tab.Replace("btnSub", ""));
                        }
                        Control referencias = f.Controls.Find("btnTabReferencias", true).FirstOrDefault();
                        if (referencias != null) ((IButtonControl)referencias).PerformClick();
                        f.PerformLayout();
                        Application.DoEvents();
                        Capturar(f, "FrmClientes_Referencias");
                    }
                    else
                    {
                        Capturar(f, tipo.Name);
                        if (f is FrmMenuPrincipal)
                        {
                            var clientes = new FrmClientes();
                            DesactivarLoad(clientes);
                            f.GetType().GetMethod("AbrirFormularioHijo", BindingFlags.Instance | BindingFlags.NonPublic)
                                .Invoke(f, new object[] { clientes, "Clientes y Garante", null });
                            aplicar.Invoke(null, new object[] { clientes });
                            f.PerformLayout();
                            f.Refresh();
                            Application.DoEvents();
                            Capturar(f, "FrmMenuPrincipal_Clientes");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Problemas.Add(tipo.Name + " EXCEPCIÓN: " + ex);
            }
        }

        File.WriteAllLines(Path.Combine(Salida, "Resultado.txt"), Problemas);
        Console.WriteLine("Capturas: " + Salida);
        Console.WriteLine("Problemas: " + Problemas.Count);
        foreach (string p in Problemas) Console.WriteLine(p);
        return Problemas.Count == 0 ? 0 : 1;
    }

    private static void DesactivarLoad(Form formulario)
    {
        PropertyInfo eventos = typeof(System.ComponentModel.Component).GetProperty("Events", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo clave = typeof(Form).GetField("EventLoad", BindingFlags.Static | BindingFlags.NonPublic);
        if (eventos == null || clave == null) return;
        var lista = (System.ComponentModel.EventHandlerList)eventos.GetValue(formulario);
        object key = clave.GetValue(null);
        Delegate manejadores = lista[key];
        if (manejadores != null) lista.RemoveHandler(key, manejadores);
    }

    private static void CrearControles(Control padre)
    {
        foreach (Control c in padre.Controls.Cast<Control>().ToList())
        {
            try { c.CreateControl(); } catch { }
            if (c.HasChildren) CrearControles(c);
        }
    }

    private static void Capturar(Form f, string nombre)
    {
        f.PerformLayout();
        f.BringToFront();
        f.Refresh();
        Application.DoEvents();
        System.Threading.Thread.Sleep(35);
        using (Bitmap bmp = new Bitmap(f.Width, f.Height))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.CopyFromScreen(f.Left, f.Top, 0, 0, f.Size);
            bmp.Save(Path.Combine(Salida, nombre + ".png"));
        }
        Auditar(f, f, nombre);
    }

    private static void Auditar(Form formulario, Control padre, string pantalla)
    {
        foreach (Control c in padre.Controls)
        {
            if (!c.Visible || c.Width <= 0 || c.Height <= 0) continue;
            if (c is Form || c.Name.StartsWith("ui")) { }
            ScrollableControl scroll = padre as ScrollableControl;
            bool permiteDesplazamiento = scroll != null && scroll.AutoScroll;
            if (!permiteDesplazamiento && padre is Form == false)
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
