using System;
using System.Windows.Forms;

namespace GestionPrestamos
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            UiTheme.Iniciar();
            Application.Run(new FrmLogin());
        }
    }
}