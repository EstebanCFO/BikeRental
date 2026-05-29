# BikeRental — Project Memory

## Stack
- Frontend: React + TypeScript + Vite + CSS Modules
- Backend: .NET Core — Clean Architecture
  - Capas: Domain → Application → Infrastructure → API
- Base de datos:
  - **Desarrollo local:** SQLite (archivo `bikerental.db` en `/BikeRental.API/`)
  - **Producción:** SQL Server con EF Core (Code First)
- Auth: JWT con tabla de usuarios propia (tabla `Users`)
- Testing: NUnit (.NET) + Vitest (React)

## Estructura de carpetas
```
/BikeRental.Domain          → Entidades, interfaces, enums
/BikeRental.Application     → Use cases, DTOs, interfaces de servicios
/BikeRental.Infrastructure  → EF Core, repositorios, migraciones
/BikeRental.API             → Controllers, Program.cs, appsettings.json
/BikeRental.Tests           → Tests NUnit (unit + integración)
/frontend
  /src
    /components             → Componentes React + .module.css + .test.tsx
    /pages                  → Páginas completas
    /hooks                  → Hooks de estado y lógica
    /services               → Llamadas a la API (rutas relativas /api/...)
    /types                  → Interfaces TypeScript de DTOs
    /test                   → setup.ts de Vitest
```

## Comandos clave
- Backend:         `dotnet run --project BikeRental.API`
- Frontend:        `npm run dev` (desde /frontend)
- Tests .NET:      `dotnet test`
- Tests React:     `npm run test` (desde /frontend)
- Typecheck React: `npm run typecheck` (desde /frontend)

### Migraciones EF (requieren aprobación humana antes de ejecutar)
```bash
# Crear migración
dotnet ef migrations add <Nombre> \
  --project BikeRental.Infrastructure \
  --startup-project BikeRental.API

# Aplicar a la BD
dotnet ef database update \
  --project BikeRental.Infrastructure \
  --startup-project BikeRental.API
```
> ⚠️ Requiere `dotnet-ef` instalado: `dotnet tool install --global dotnet-ef --version 8.0.0`

## Roles de usuario
- **Admin:** gestiona bicicletas, reservas y usuarios
- **Cliente:** se registra, busca bicicletas, reserva y ve su historial

## Configuración local activa
- `BikeRental.API/appsettings.json`:
  ```json
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=bikerental.db"
  }
  ```
- `frontend/vite.config.ts` tiene proxy configurado:
  ```
  /api → http://localhost:5194
  ```
- Los servicios del frontend usan rutas relativas (`/api/...`), nunca puertos hardcodeados

## Reglas de arquitectura
- La lógica de negocio vive en Application (use cases), nunca en Controllers
- Los Controllers solo orquestan: reciben, validan auth/rol y delegan
- Los repositorios viven en Infrastructure, las interfaces en Domain
- Cada endpoint requiere autenticación JWT salvo login y registro
- Siempre validar el rol del usuario en el use case, no solo en el Controller

## Bugs conocidos / deuda técnica
- `AuthController.cs` captura `InvalidOperationException` de forma genérica:
  errores de infraestructura (ej: BD no configurada) retornan 409 en lugar de 500.
  Pendiente: separar `DuplicateEmailException` de dominio del resto de excepciones.

## ❌ Prohibido
- No crear migraciones EF sin aprobación humana explícita
- No agregar paquetes NuGet ni npm sin aprobación explícita
- No loguear passwords, tokens JWT ni connection strings
- No hardcodear connection strings ni puertos de API en el frontend
- No guardar JWT en localStorage — usar sessionStorage o memoria
