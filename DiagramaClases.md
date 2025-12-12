# Diagrama de Modelo de Dominio - Consulcon

```mermaid
classDiagram
    %% Clase Base Abstracta
    class AuditableEntity {
        <<Abstract>>
        +DateTime CreatedAt
        +string CreatedBy
    }

    %% Entidades Principales
    class Tenant {
        +Guid Id
        +string Name
        +bool IsActive
        +Create(name)
    }

    class User {
        +Guid Id
        +string Email
        +Guid TenantId
    }

    class Role {
        +Guid Id
        +string Name
        +List~string~ Permissions
        +AddPermission(permission)
    }

    %% Auditoría (Independiente)
    class AuditLog {
        +Guid Id
        +string Action
        +string EntityName
        +string Changes
        +DateTime Timestamp
    }

    %% Relaciones de Herencia
    AuditableEntity <|-- Tenant
    AuditableEntity <|-- User
    AuditableEntity <|-- Role

    %% Relaciones de Dominio
    Tenant "1" *-- "many" User : Contiene
    User "many" --> "1" Tenant : Pertenece a