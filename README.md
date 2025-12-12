# Consulcon - Backend Core & Infrastructure

Este repositorio contiene la implementación del **Modelo de Dominio** (DDD) y la **Infraestructura de Datos** (MySQL/Docker) para el sistema Consulcon.

## Estructura del Proyecto

* **src/Consulcon.Domain**: Definición de Entidades Puras (User, Tenant, Role) y Reglas de Negocio.
* **src/Consulcon.Infrastructure**: Implementación de Entity Framework Core, configuraciones Fluent API y Docker.
* **docker/**: Orquestación de contenedores.
* **doc/**: Documentación técnica detallada y Diagramas ERD/Clases.

## Requisitos Previos

* Docker Desktop (con integración WSL 2 activa).
* .NET SDK 8.0.
* Herramienta de EF Core (Instalar una vez):
    ```bash
    dotnet tool install --global dotnet-ef --version 8.0.0
    ```

## Guía de Ejecución Rápida

### 1. Levantar la Base de Datos (DevOps)
El entorno levanta una instancia de MySQL 8.0 configurada en UTF-8.

```bash
cd docker
docker compose up -d