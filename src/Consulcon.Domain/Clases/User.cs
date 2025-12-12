using System;

namespace Consulcon.Domain.Clases
{
    public class User : AuditableEntity
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; }
        // public string PasswordHash { get; private set; } // Lo comentamos por ahora para simplificar
        
        // FK lógica hacia Tenant (Regla: Un usuario pertenece a un Tenant)
        public Guid TenantId { get; private set; }

        protected User() { }

        public User(string email, Guid tenantId)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email es obligatorio.");
            
            // Validación científica: No permitimos GUIDs vacíos (0000...)
            if (tenantId == Guid.Empty)
                throw new ArgumentException("El usuario debe pertenecer a un Tenant válido.");

            Id = Guid.NewGuid();
            Email = email;
            TenantId = tenantId;
        }
    }
}