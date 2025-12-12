using Consulcon.Domain.Clases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Consulcon.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(200);
            builder.HasIndex(u => u.Email).IsUnique();

            builder.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(u => u.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- SEEDING ---
            builder.HasData(
                new { 
                    Id = Guid.NewGuid(), // El ID del usuario puede ser cualquiera
                    Email = "admin@consulcon.com", 
                    TenantId = Guid.Parse("99999999-9999-9999-9999-999999999999"), // Debe coincidir con el Tenant de arriba
                    CreatedAt = DateTime.UtcNow, 
                    CreatedBy = "System" 
                }
            );
        }
    }
}