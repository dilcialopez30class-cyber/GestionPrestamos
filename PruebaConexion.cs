using System;
using System.Windows.Forms;

namespace GestionPrestamos
{
    public class PruebaConexion
    {
        public static void Ejecutar()
        {
            try
            {
                using (var conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    MessageBox.Show(
                        "¡Conexión exitosa con GestionPrestamos!",
                        "Conexión correcta"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error de conexión: " + ex.Message,
                    "Error"
                );
            }
        }
    }
}