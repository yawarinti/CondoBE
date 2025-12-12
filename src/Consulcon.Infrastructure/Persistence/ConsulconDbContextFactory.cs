using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Consulcon.Infrastructure.Persistence
{
    public class ConsulconDbContextFactory : IDesignTimeDbContextFactory<ConsulconDbContext>
    {
        public ConsulconDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ConsulconDbContext>();

            // Configuración con el puerto 3307 (para evitar conflicto con tu Windows)
            var connectionString = "Server=localhost;Port=3307;Database=ConsulconDB;User=devuser;Password=devpassword123;";

            // Le decimos a EF Core que use MySQL 8.0
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

            return new ConsulconDbContext(optionsBuilder.Options);
        }
    }
}