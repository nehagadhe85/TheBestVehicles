# Project Memory

## Purpose

Vehicle inventory management app. Keep this file current when project conventions or setup change.

## Architecture

- Backend targets .NET 10 and follows Clean Architecture.
- `backend/Vehicles.Domain`: domain entities and enums; no infrastructure dependencies.
- `backend/Vehicles.Application`: use-case services, API DTOs, validation, and repository interfaces.
- `backend/Vehicles.Infrastructure`: EF Core persistence and Npgsql implementation.
- `backend/Vehicles.Api`: ASP.NET Core controllers, Swagger UI, CORS, and DI composition root.
- Frontend is React + TypeScript + Vite under `frontend/`; API requests use `/api/vehicles` and Vite proxies to port `5163`.

## Database

- Provider: PostgreSQL via `Npgsql.EntityFrameworkCore.PostgreSQL` 10.x.
- Required database name: `TheBestVehicles` (case is intentional).
- Local connection string: configured under `ConnectionStrings:Vehicles` in `backend/Vehicles.Api/appsettings.json`.
- `docker-compose.yml` provisions the local database; Docker Compose must be installed to use it.
- Initial EF Core migration is in `backend/Vehicles.Infrastructure/Persistence/Migrations`.
- `VehicleDatabaseInitializer` applies pending migrations and seeds sample rows only when the table is empty.
- Add future migrations from the repository root with `dotnet ef migrations add <Name> --project backend/Vehicles.Infrastructure/Vehicles.Infrastructure.csproj --startup-project backend/Vehicles.Api/Vehicles.Api.csproj`.

## API and docs

- Swagger UI: `http://localhost:5163/swagger` when the API is running.
- Vehicle CRUD endpoints are in `backend/Vehicles.Api/Controllers/VehiclesController.cs`.
- OpenAPI schemas come from the request/response types in `Vehicles.Application`.

## Local commands

- Start PostgreSQL: `docker compose up -d postgres`
- Run backend: `dotnet run --project backend/Vehicles.Api`
- Build backend: `dotnet build TheBestVehicles.slnx`
- Install frontend dependencies: `npm install --prefix frontend`
- Build frontend: `npm run build --prefix frontend`
- Run frontend: `npm run dev --prefix frontend`