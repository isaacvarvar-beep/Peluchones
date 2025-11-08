// Dentro de la carpeta Data o Context, en el archivo RegistroUsuariosContext.cs

using Microsoft.EntityFrameworkCore;
using Peluchones.Models; // Asegúrate de que este namespace apunte a donde creaste Cliente.cs

namespace Peluchones.Data // Asegúrate de que el namespace coincida con tu proyecto
{
    // Debe heredar de DbContext para usar Entity Framework Core
    public class RegistroUsuariosContext : DbContext
    {
        // Esta propiedad DbSet representa la tabla 'clientes' de tu base de datos.
        // La usarás para consultar, insertar, actualizar o eliminar datos.
        public DbSet<Cliente> Clientes { get; set; }

        // El constructor es necesario para la inyección de dependencias en ASP.NET Core
        public RegistroUsuariosContext(DbContextOptions<RegistroUsuariosContext> options)
            : base(options)
        {
        }
    }
}