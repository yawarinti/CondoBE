using System;

namespace Consulcon.Domain.Clases
{
    // Nota: Esta NO hereda de AuditableEntity porque su función ES ser el registro de tiempo y usuario.
    public class AuditLog
    {
        public Guid Id { get; private set; }
        public Guid? UserId { get; private set; } // Puede ser nulo si es una acción del sistema
        public string Action { get; private set; } // Ej: "CreateUser", "DeleteTenant"
        public string EntityName { get; private set; } // Ej: "User", "Tenant"
        public string EntityId { get; private set; } // El ID del objeto afectado
        public string Changes { get; private set; } // JSON o texto con los cambios
        public DateTime Timestamp { get; private set; }

        protected AuditLog() { }

        public AuditLog(string action, string entityName, string entityId, string changes, Guid? userId)
        {
            if (string.IsNullOrWhiteSpace(action)) throw new ArgumentException("La acción es requerida.");
            
            Id = Guid.NewGuid();
            Timestamp = DateTime.UtcNow; // Se marca el tiempo al instanciar
            Action = action;
            EntityName = entityName;
            EntityId = entityId;
            Changes = changes;
            UserId = userId;
        }
    }
}