using Consulcon.Domain.Clases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Consulcon.Infrastructure.Persistence.Configurations
{
    public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            builder.ToTable("Tenants");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(100);

            // --- SEEDING ---
            builder.HasData(
                new { 
                    Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), 
                    Name = "Demo Tenant", 
                    IsActive = true, 
                    CreatedAt = DateTime.UtcNow, 
                    CreatedBy = "System" 
                }
            );
        }
    }
}