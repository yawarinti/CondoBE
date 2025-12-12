using System;
using System.Collections.Generic; // Necesario para List<>

namespace Consulcon.Domain.Clases
{
    public class Role : AuditableEntity
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        
        // Simulación de permisos (podría ser una lista de strings o otra entidad)
        // Para esta etapa POCO, una lista de strings está bien.
        public List<string> Permissions { get; private set; }

        protected Role() 
        {
            Permissions = new List<string>();
        }

        public Role(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre del rol es obligatorio.");

            Id = Guid.NewGuid();
            Name = name;
            Permissions = new List<string>();
        }

        public void AddPermission(string permission)
        {
            if (!string.IsNullOrWhiteSpace(permission) && !Permissions.Contains(permission))
            {
                Permissions.Add(permission);
            }
        }
    }
}