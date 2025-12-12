# Consulcon - Backend Core

Este repositorio contiene la definición del Modelo de Dominio para el sistema Consulcon, implementado bajo principios de Clean Architecture y DDD (Domain-Driven Design).

## Contenido del Repositorio

- **src/**: Código fuente C# (.NET 8).
  - `User`, `Tenant`, `Role`, `AuditLog`.
- **doc/**: Documentación técnica y diagramas.
  - `EspecificacionTecnica.md`: Reglas de negocio y decisiones de diseño.
  - `DiagramaClases.md`: Representación UML de las entidades.

## Requisitos Previos

- .NET SDK 8.0 o superior.

## Cómo ejecutar (Windows/Linux/Mac)

El proyecto es multiplataforma. Para verificar la compilación:

1. Clonar el repositorio.
2. Navegar al directorio del dominio:
   ```bash
   cd src/Consulcon.Domain