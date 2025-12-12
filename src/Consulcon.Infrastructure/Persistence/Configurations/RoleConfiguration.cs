using Consulcon.Domain.Clases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic; // Para List

namespace Consulcon.Infrastructure.Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Name).IsRequired().HasMaxLength(50);
            
            builder.Property(r => r.Permissions)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                );

            // --- SEEDING (DATOS SEMILLA) ---
            // Usamos objetos anónimos para saltarnos el constructor y poner IDs fijos
            builder.HasData(
                new { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Admin", Permissions = new List<string>(), CreatedAt = DateTime.UtcNow, CreatedBy = "System" },
                new { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "User", Permissions = new List<string>(), CreatedAt = DateTime.UtcNow, CreatedBy = "System" }
            );
        }
    }
}