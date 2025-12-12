# 📘 Guía Operativa - Tarea 1: Dominio (Clases y Lógica)

Este documento resume cómo visualizar, verificar y arreglar errores en la capa de Dominio (C# Puro).

## 👁️ Visualización y Verificación

### 1. Ver el Diagrama de Clases (UML)
Para ver visualmente cómo se relacionan tus clases sin leer código.
* **Herramienta:** Extensión "Markdown Preview Mermaid Support" en VS Code.
* **Acción:** Abrir el archivo `DiagramaClases.md`.
* **Comando:** `Ctrl + Shift + V` (Abrir vista previa).

### 2. Verificar Integridad del Código (Compilación)
Para saber si "rompiste" algo en la lógica C#.
* **Comando:**
  ```bash
  dotnet build
Salida esperada: Build succeeded. 0 Warning(s). 0 Error(s).

🛠️ Solución de Errores Comunes (Troubleshooting)
Error: "CS0246 The type or namespace name 'X' could not be found"
Síntoma: El código no encuentra una clase (ej. AuditableEntity) aunque el archivo existe.

Causa 1: El archivo no está guardado.

Solución: Mira la pestaña en VS Code. Si tiene un círculo blanco ⚫, presiona Ctrl + S.

Causa 2: Namespaces diferentes.

Solución: Verifica que ambos archivos tengan arriba namespace Consulcon.Domain.Clases.

Error: "Build FAILED" sin detalles
Síntoma: La terminal dice que falló pero no muestra por qué.

Solución: Ejecuta el comando build apuntando a la carpeta específica para forzar el reporte de errores:

Bash

dotnet build src/Consulcon.Domain