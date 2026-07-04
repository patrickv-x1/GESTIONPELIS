# Gestión de Películas - Proyecto ASP.NET Core MVC (Ejemplo)

Este proyecto es una plantilla mínima de una aplicación `Gestión de Películas` usando ASP.NET Core MVC (.NET 8), Entity Framework Core y SQL Server.

Contenido principal:
- `Models/Pelicula.cs` - Modelo con validaciones (DataAnnotations).
- `Data/ApplicationDbContext.cs` - DbContext con la DbSet `Peliculas`.
- `Controllers/PeliculasController.cs` - Controlador con CRUD completo, búsqueda, subida de imágenes y paginación (5 por página).
- `Views/Peliculas/*.cshtml` - Vistas `Index`, `Create`, `Edit`, `Details`, `Delete`.
- `wwwroot/images/peliculas` - Carpeta para almacenar imágenes (colocar `default.png` aquí).
- `Database/CreateDatabase.sql` - Script SQL opcional para crear la tabla si no se usan migraciones.

Cómo configurar y ejecutar (resumen):
1. Instala .NET 8 SDK y SQL Server (o LocalDB).
2. Abre una terminal en la carpeta `GestionPeliculasApp`.
3. Restaura paquetes: `dotnet restore`.
4. Para usar migraciones EF Core:
   - `dotnet tool install --global dotnet-ef` (si no tienes `dotnet-ef`).
   - `dotnet ef migrations add InitialCreate` (crea migración).
   - `dotnet ef database update` (crea la base de datos y tablas).
5. Ejecuta la aplicación: `dotnet run`.
6. Abre en el navegador `https://localhost:5001` o la URL que muestre la consola.

Notas:
- Coloca una imagen por defecto en `wwwroot/images/peliculas/default.png` para que la aplicación la muestre cuando no haya imagen subida.
- El connection string por defecto apunta a LocalDB en `appsettings.json`. Cámbialo si usas otra instancia.

Si quieres que genere las migraciones (clases) automáticamente en este repo, puedo intentar generarlas, pero se requiere ejecutar `dotnet ef` en tu entorno o que me indiques que use herramientas remotas.
