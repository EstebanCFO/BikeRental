# BikeRental — Project Memory

## Stack
- Frontend: React + TypeScript + Vite + CSS Modules
- Backend: .NET Core — Clean Architecture
  - Capas: Domain, Application, Infrastructure, API
- Base de datos: SQL Server con EF Core (Code First)
- Auth: JWT con tabla de usuarios propia (tabla Users en SQL Server)
- Testing: NUnit (.NET) + Vitest (React)

## Estructura de carpetas
/BikeRental.Domain          → Entidades, interfaces, enums
/BikeRental.Application     → Use cases, DTOs, interfaces de servicios
/BikeRental.Infrastructure  → EF Core, repositorios, JWT
/BikeRental.API             → Controllers, Middleware, Program.cs
/frontend
  /src
    /components
    /pages
    /hooks
    /services               → llamadas a la API
    /types

## Comandos clave
- Backend:    dotnet run --project BikeRental.API
- Frontend:   npm run dev
- Migraciones: dotnet ef migrations add <Nombre> && dotnet ef database update
- Tests .NET: dotnet test
- Tests React: npm run test
- Typecheck React: npm run typecheck

## Roles de usuario
- *Admin*: gestiona bicicletas, reservas, usuarios
- *Cliente*: se registra, busca bicicletas, reserva, ve su historial

## Reglas de arquitectura
- La lógica de negocio vive en Application (use cases), nunca en Controllers
- Los Controllers solo orquestan — delegan todo a Application
- Los repositorios viven en Infrastructure, las interfaces en Domain
- Cada endpoint requiere autenticación JWT salvo login y registro
- Siempre validar el rol del usuario en el use case, no solo en el controller

## ❌ Prohibido
- No crear migraciones EF sin aprobación humana explícita
- No agregar paquetes NuGet ni npm sin aprobación explícita
- No loguear passwords, tokens JWT ni connection strings
- No hardcodear connection strings — siempre usar appsettings.json
