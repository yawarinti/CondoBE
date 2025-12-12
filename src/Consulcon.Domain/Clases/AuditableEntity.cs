using System;

namespace Consulcon.Domain.Clases
{
    public abstract class AuditableEntity
    {
        public DateTime CreatedAt { get; protected set; }
        public string CreatedBy { get; protected set; }

        protected AuditableEntity()
        {
            CreatedAt = DateTime.UtcNow;
            CreatedBy = "System"; 
        }
    }
}