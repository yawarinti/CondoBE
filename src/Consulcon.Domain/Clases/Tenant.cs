using System;

namespace Consulcon.Domain.Clases
{
    public class Tenant : AuditableEntity
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public bool IsActive { get; private set; }

        // Constructor protegido para EF Core
        protected Tenant() { }

        // Constructor Público: Valida reglas de negocio
        public Tenant(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre del Tenant es obligatorio.");

            Id = Guid.NewGuid();
            Name = name;
            IsActive = true;
        }
    }
}