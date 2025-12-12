# Especificación Técnica del Modelo de Dominio

## 1. Introducción
El objetivo de este módulo es definir las entidades centrales para la gestión de acceso y multi-tenencia del sistema Consulcon. Estas clases representan el núcleo del negocio y cumplen con el principio de ignorancia de la persistencia (PI).

## 2. Definición de Entidades

### 2.1 Tenant (Inquilino)
- **Responsabilidad:** Representa a la organización cliente. Raíz de los datos.
- **Reglas de Invariante:** - No puede existir sin un nombre.
  - Se inicializa activo por defecto.

### 2.2 User (Usuario)
- **Responsabilidad:** Identidad de acceso al sistema.
- **Reglas de Invariante:**
  - **Integridad Referencial Fuerte:** Debe pertenecer obligatoriamente a un `TenantId`.
  - Validación de campos requeridos (Email) en el constructor.

### 2.3 Role (Rol)
- **Responsabilidad:** Define el nivel de autorización.
- **Estructura:** Contiene una lista de permisos (Strings) que definen las capacidades.

### 2.4 AuditLog (Auditoría)
- **Responsabilidad:** Registro inmutable de acciones.
- **Nota:** No hereda de `AuditableEntity` ya que es la entidad de registro per se.

## 3. Decisiones de Arquitectura
- **Herencia:** Uso de `AuditableEntity` para evitar duplicidad de código (DRY) en campos de trazabilidad (`CreatedAt`, `CreatedBy`).
- **Encapsulamiento:** Uso de `private setters` y constructores parametrizados para impedir estados inválidos (Anemic Domain Model vs Rich Domain Model).
- **Independencia:** Clases POCO sin dependencias de Entity Framework o SQL.