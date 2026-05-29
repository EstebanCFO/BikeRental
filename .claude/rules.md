# Reglas globales — todos los agentes las respetan

## Migraciones EF Core
- Ningún agente puede ejecutar `dotnet ef migrations add` sin
  aprobación explícita del humano en la conversación.
- Si un feature requiere migración, el agente la propone y espera
  confirmación antes de crearla.
- El comando correcto (con flags de proyecto) es:
  ```bash
  dotnet ef migrations add <Nombre> \
    --project BikeRental.Infrastructure \
    --startup-project BikeRental.API
  dotnet ef database update \
    --project BikeRental.Infrastructure \
    --startup-project BikeRental.API
  ```
- Requiere la herramienta global: `dotnet tool install --global dotnet-ef --version 8.0.0`

## Paquetes externos
- Ningún agente puede ejecutar `dotnet add package` ni `npm install <paquete>`
  sin aprobación explícita del humano.
- Si un feature requiere un paquete nuevo, el agente lo propone con
  justificación y espera confirmación.

## Base de datos
- **Desarrollo local:** SQLite — `Data Source=bikerental.db` en `appsettings.json`.
  No requiere instalación ni servicio externo.
- **Producción:** SQL Server — connection string en variables de entorno, nunca hardcodeada.
- Al cambiar de SQLite a SQL Server: reemplazar `UseSqlite` por `UseSqlServer` en `Program.cs`.

## Seguridad
- Nunca loguear: passwords, tokens JWT, connection strings, datos de tarjeta.
- Connection strings siempre en `appsettings.json` / variables de entorno, nunca en código.
- JWT nunca en localStorage del browser — usar sessionStorage o memoria.

## Arquitectura
- Lógica de negocio en Application. Nunca en Controllers ni en Frontend.
- Validación de rol siempre en el use case, no solo en el atributo del controller.
- Las excepciones de dominio (ej: email duplicado) deben ser tipos propios,
  no `InvalidOperationException` genérica — evita que errores de infraestructura
  sean capturados como errores de negocio.

## Frontend — integración con API
- Los servicios del frontend usan rutas relativas: `/api/...`
- Nunca hardcodear puertos del backend en el código frontend.
- El proxy de Vite (`vite.config.ts`) redirige `/api` al backend local:
  ```ts
  server: {
    proxy: { '/api': { target: 'http://localhost:<PUERTO_API>', changeOrigin: true } }
  }
  ```
- Actualizar el puerto del proxy si el backend cambia de puerto.

## Checkpoints humanos obligatorios
1. Después del Story Writer → humano aprueba la user story
2. Después del Spec Writer → humano aprueba el brief técnico
3. Después del Validator → humano revisa el reporte y abre el PR
