# Gestión de Préstamos

Aplicación de escritorio desarrollada con Windows Forms, .NET Framework 4.7.2 y SQL Server.

## Requisitos

- Visual Studio con la carga de trabajo de desarrollo de escritorio de .NET.
- SQL Server Express con autenticación de Windows habilitada.

## Configuración de la base de datos

1. Abre una terminal en la carpeta del proyecto.
2. Ejecuta el siguiente comando **una sola vez**, en un servidor donde todavía no exista la base `GestionPrestamos`:

   ```powershell
   sqlcmd -S .\SQLEXPRESS -E -C -b -i .\script.sql
   ```

   El script crea las tablas, relaciones y datos iniciales de prueba.

3. Comprueba en `App.config` que el servidor coincida con tu instancia. Para SQL Server Express local se utiliza:

   ```text
   Server=.\SQLEXPRESS;Database=GestionPrestamos;Integrated Security=True;TrustServerCertificate=True;
   ```

   Si tu instancia tiene otro nombre, cambia únicamente el valor de `Server`.

## Abrir y compilar

1. Abre `GestionPrestamos.slnx` con Visual Studio.
2. Haz clic derecho sobre la solución y selecciona **Restaurar paquetes NuGet**.
3. Selecciona **Compilar > Recompilar solución**.

La carpeta `packages` y los resultados de compilación se generan localmente; no deben subirse a GitHub.
