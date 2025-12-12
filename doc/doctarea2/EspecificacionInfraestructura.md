```markdown
# Especificación de Infraestructura y Persistencia

## 1. Arquitectura de Despliegue (Docker)

Para garantizar un entorno reproducible y aislado, se utiliza contenedores Docker.

* **Motor de Base de Datos:** MySQL 8.0 (Imagen Oficial).
* **Configuración de Caracteres:** `utf8mb4` / `utf8mb4_unicode_ci` (Soporte completo para Emojis y caracteres internacionales).
* **Mapeo de Puertos:**
    * Interno: `3306` (Estándar MySQL).
    * Externo (Host): `3307` (Modificado para evitar colisiones con servicios locales de Windows/XAMPP).
* **Persistencia de Datos:** Volumen nombrado `mysql-data` para evitar pérdida de datos al reiniciar el contenedor.

## 2. Estrategia de Persistencia (EF Core)

Se utiliza **Entity Framework Core 8.0** con el patrón **Code-First**.

### 2.1 Mapeo Objeto-Relacional (Fluent API)
No se utilizan *Data Annotations* en las entidades para mantener el dominio puro. Toda la configuración de base de datos reside en `src/Consulcon.Infrastructure/Persistence/Configurations`.

* **User:**
    * Índice Único en `Email` para optimizar búsquedas de login.
    * Relación `Restrict` al borrar un Tenant (Seguridad referencial).
* **Tenant:**
    * `Name`: VARCHAR(100), Obligatorio.
* **Role:**
    * `Permissions`: Se serializa como una cadena separada por comas (CSV) para evitar tablas de unión complejas en esta etapa.

## 3. Estrategia de Datos Semilla (Seeding)

Para cumplir con los criterios de aceptación de pruebas, la migración inicial inyecta automáticamente los siguientes datos fijos:

1.  **Tenant Demo:** Empresa de prueba para desarrollo.
2.  **Roles:** "Admin" y "User".
3.  **Usuario Administrador:** `admin@consulcon.com` vinculado al Tenant Demo.

## 4. Instrucciones de Ejecución

1.  **Levantar Infraestructura:**
    ```bash
    cd docker
    docker compose up -d
    ```
    *(Verificar que el puerto 3307 esté libre).*

2.  **Aplicar Esquema y Datos:**
    ```bash
    dotnet ef database update -p src/Consulcon.Infrastructure -s src/Consulcon.Infrastructure
    ```