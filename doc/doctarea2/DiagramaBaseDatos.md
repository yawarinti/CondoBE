# Diagrama Entidad-Relación (ERD) - Infraestructura MySQL

```mermaid
erDiagram
    Tenants ||--|{ Users : "1 a Muchos"
    
    Tenants {
        binary(16) Id PK
        varchar(100) Name "NOT NULL"
        bool IsActive
        datetime CreatedAt
        varchar(255) CreatedBy
    }

    Users {
        binary(16) Id PK
        varchar(200) Email "Unique Index"
        binary(16) TenantId FK
        datetime CreatedAt
        varchar(255) CreatedBy
    }

    Roles {
        binary(16) Id PK
        varchar(50) Name
        longtext Permissions "JSON/CSV Storage"
        datetime CreatedAt
    }

    AuditLogs {
        binary(16) Id PK
        varchar(255) Action
        varchar(255) EntityName
        longtext Changes
        datetime Timestamp
    }