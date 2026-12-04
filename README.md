# The Best Vehicles

Vehicle inventory starter with a React frontend and an ASP.NET Core API organized using Clean Architecture.

## Stack

- .NET 10 Web API with Swagger UI
- Domain, Application, Infrastructure, and API projects
- Entity Framework Core 10 with PostgreSQL
- React, TypeScript, and Vite

## Run locally

Prerequisites: .NET 10 SDK, Node.js, npm, and Docker Compose.

1. Start PostgreSQL: `docker compose up -d postgres`
2. Start the API: `dotnet run --project backend/Vehicles.Api`
3. Open Swagger UI at `http://localhost:5163/swagger`
4. Start the frontend in another terminal: `npm run dev --prefix frontend`
5. Open the frontend at `http://localhost:5173`

The local PostgreSQL database is named `TheBestVehicles`. The API creates its schema and inserts sample vehicles on first start. Configure the `ConnectionStrings:Vehicles` setting in `backend/Vehicles.Api/appsettings.json` or override it with the standard `ConnectionStrings__Vehicles` environment variable.

To apply schema changes manually, run `dotnet ef database update --project backend/Vehicles.Infrastructure/Vehicles.Infrastructure.csproj --startup-project backend/Vehicles.Api/Vehicles.Api.csproj`.

## API routes

- `GET /api/vehicles` lists inventory.
- `GET /api/vehicles/{id}` returns one vehicle.
- `POST /api/vehicles` adds a vehicle.
- `PUT /api/vehicles/{id}` updates a vehicle.
- `DELETE /api/vehicles/{id}` removes a vehicle.

Swagger UI documents request fields, response schemas, and status codes.

## Backend boundaries

- `Vehicles.Domain` owns the vehicle entity and status.
- `Vehicles.Application` owns contracts, validation, and inventory use cases.
- `Vehicles.Infrastructure` implements persistence with EF Core and Npgsql.
- `Vehicles.Api` owns HTTP routes, Swagger, CORS, and dependency registration.

The initial EF Core migration is in `backend/Vehicles.Infrastructure/Persistence/Migrations`. Add a new migration whenever the entity model changes, then apply it with `dotnet ef database update`.