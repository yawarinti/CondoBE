using Consulcon.Domain.Clases;
using Microsoft.EntityFrameworkCore;
using System.Reflection; // Necesario para buscar las configuraciones

namespace Consulcon.Infrastructure.Persistence
{
    public class ConsulconDbContext : DbContext
    {
        public ConsulconDbContext(DbContextOptions<ConsulconDbContext> options) 
            : base(options)
        {
        }

        // Tus tablas
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Aplica las configuraciones (UserConfiguration, TenantConfiguration, etc.)
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}