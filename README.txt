# Mantenimientos_AD02

## Sistema web de gestión de mantenimientos vehiculares

Aplicación web desarrollada con ASP.NET Core MVC para registrar, consultar, actualizar y eliminar mantenimientos de vehículos.

## Tecnologías utilizadas

- C#
- ASP.NET Core MVC (.NET 10)
- SQL Server LocalDB
- ADO.NET
- Microsoft.Data.SqlClient
- Bootstrap
- HTML y CSS

## Arquitectura

El proyecto utiliza una arquitectura de tres capas:

- **Presentación:** Controllers y Views.
- **Negocio:** Services, encargados de validar y gestionar las reglas del sistema.
- **Datos:** Repositories, encargados de interactuar con SQL Server mediante ADO.NET.

## Funcionalidades

- Registrar mantenimientos de vehículos.
- Consultar los mantenimientos registrados.
- Editar información de mantenimientos.
- Eliminar mantenimientos con confirmación.
- Cambiar el estado de un mantenimiento.
- Cargar vehículos y tipos de mantenimiento desde SQL Server mediante listas desplegables.
- Validar los datos ingresados.
- Mostrar mensajes de confirmación y error.

## Base de datos

Nombre: `Mantenimiento_AD02`

Tablas:

- `Vehiculos`
- `TipoMantenimiento`
- `Mantenimientos`

El script de creación de la base de datos y sus datos iniciales se encuentra en `BaseDatosMtto.sql`.

## Requisitos para ejecutar el proyecto

- Visual Studio 2026.
- .NET 10 SDK.
- SQL Server LocalDB.
- SQL Server Object Explorer o SQL Server Management Studio.

## Instalación y ejecución

1. Descargar o clonar este repositorio.
2. Abrir la solución `Mantenimientos_AD02.sln` en Visual Studio.
3. Ejecutar el script `BaseDatosMtto.sql` en SQL Server.
4. Verificar la cadena de conexión en `appsettings.json`:

   `Server=(localdb)\\MSSQLLocalDB;Database=Mantenimiento_AD02;Trusted_Connection=True;TrustServerCertificate=True;`

5. Restaurar los paquetes NuGet.
6. Compilar la solución.
7. Ejecutar el proyecto con `Ctrl + F5`.
8. La aplicación abrirá directamente la gestión de mantenimientos.

## Autor
