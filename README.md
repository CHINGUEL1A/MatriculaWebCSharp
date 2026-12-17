# MatriC# - Sistema web de registro de matrículas

Proyecto académico desarrollado en **C# + ASP.NET Core MVC (.NET 8)** con base de datos SQLite.

## Funciones
- Panel principal con indicadores.
- Registro, búsqueda, edición y eliminación de estudiantes.
- Registro y consulta de cursos.
- Registro y consulta de matrículas.
- Validación de DNI único.
- Validación para impedir matrículas duplicadas.
- Validación de vacantes disponibles.
- Base de datos SQLite creada automáticamente al iniciar.

## Requisitos
- Visual Studio 2022 (con la carga de trabajo **ASP.NET y desarrollo web**) o Visual Studio Code.
- .NET 8 SDK.

## Cómo ejecutar
1. Extrae el ZIP.
2. Abre `MatriculaWebCSharp.csproj` en Visual Studio o abre la carpeta en VS Code.
3. En una terminal, dentro de la carpeta del proyecto, ejecuta:

   ```bash
   dotnet restore
   dotnet run
   ```

4. Abre en el navegador la dirección local que aparece en la terminal (por ejemplo, `https://localhost:7000`).

La base de datos `matriculas.db` se genera automáticamente en la carpeta del proyecto. Se crean tres cursos de ejemplo la primera vez.

## Nota
Este es un proyecto base funcional para fines académicos. No incluye autenticación de usuarios ni despliegue en internet.
