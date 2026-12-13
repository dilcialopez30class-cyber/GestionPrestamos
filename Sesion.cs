using System;

namespace GestionPrestamos
{
    /// <summary>
    /// Estado de la sesión autenticada. Se llena en el login y se usa en todos
    /// los módulos para registrar la auditoría real (creación / modificación).
    /// </summary>
    public static class Sesion
    {
        public static int IdUsuarioActual { get; set; }
        public static string NombreUsuario { get; set; }
        public static string Rol { get; set; }

        public static bool HaySesion
        {
            get { return IdUsuarioActual > 0; }
        }

        public static void Iniciar(int idUsuario, string nombre, string rol)
        {
            IdUsuarioActual = idUsuario;
            NombreUsuario = nombre;
            Rol = rol;
        }

        public static void Cerrar()
        {
            IdUsuarioActual = 0;
            NombreUsuario = null;
            Rol = null;
        }
    }
}
