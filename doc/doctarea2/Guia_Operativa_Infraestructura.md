```markdown
# 📙 Guía Operativa - Tarea 2: Infraestructura (Docker & MySQL)

Este documento contiene los comandos para controlar la base de datos, ver datos en vivo y solucionar crisis.

## 🐳 Gestión de Docker (La Base de Datos)

### 1. Iniciar / Reiniciar la BD
* **Comando:** (Desde carpeta `docker/`)
  ```bash
  docker compose up -d
2. Verificar si está viva
Comando:

Bash

docker ps
Qué buscar: Status Up, Ports 0.0.0.0:3307->3306.

3. Ver Signos Vitales (RAM/CPU)
Muestra una tabla en tiempo real del consumo de recursos.

Comando:

Bash

docker stats
⚠️ CÓMO SALIR: Presiona Ctrl + C.

4. Ver Logs (Pensamientos de la BD)
Muestra lo que está haciendo MySQL en ese instante.

Comando:

Bash

docker logs -f consulcon-mysql
⚠️ CÓMO SALIR: Presiona Ctrl + C.

🕵️ Inspección de Datos (Modo Hacker)
1. Entrar a la Base de Datos (SQL)
Para ejecutar consultas manuales (SELECT, INSERT).

Comando:

Bash

docker exec -it consulcon-mysql mysql -u devuser -p
(Password: devpassword123)

2. Comandos dentro de MySQL
Una vez dentro (prompt mysql>), usa estos comandos:

USE ConsulconDB; -> Seleccionar la base de datos.

SHOW TABLES; -> Ver lista de tablas.

SELECT * FROM Tenants; -> Ver datos de empresas.

SELECT * FROM Users; -> Ver usuarios.

3. Salir de MySQL
Comando: Escribe exit y presiona Enter.

⚠️ Emergencia: Si te salen flechas -> porque dejaste un comando a medias, escribe \c (Enter) y luego exit (Enter).

🧪 EF Core y Migraciones
1. Ver el SQL que genera tu código
Para ver qué CREATE TABLE está creando C# por detrás.

Comando:

Bash

dotnet ef migrations script -p src/Consulcon.Infrastructure -s src/Consulcon.Infrastructure
🚑 Solución de Errores Críticos (Troubleshooting)
Error: "Ports are not available: 3306"
Causa: Tienes otro MySQL instalado en Windows bloqueando el puerto.

Solución: Cambiar el puerto en docker-compose.yml a 3307:3306.

Error: "Migration has already been applied" al intentar borrar
Causa: Quieres borrar una migración (remove) pero la BD ya la tiene registrada.

Solución (Opción Nuclear - Borrar BD):

Borrar la BD: dotnet ef database drop -p src/Consulcon.Infrastructure -s src/Consulcon.Infrastructure --force

Borrar la migración: dotnet ef migrations remove ...

Error: "dotnet-ef does not exist"
Causa: No tienes la herramienta instalada o se corrompió.

Solución:

Limpiar caché: dotnet nuget locals all --clear

Reinstalar versión exacta: dotnet tool install --global dotnet-ef --version 8.0.0

Error: "Empty compose file"
Causa: Creaste el archivo docker-compose.yml pero olvidaste guardar (Ctrl+S) antes de ejecutar up.

Solución: Guardar el archivo y volver a ejecutar docker compose up -d.