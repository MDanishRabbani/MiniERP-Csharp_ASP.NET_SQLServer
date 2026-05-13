# Mini ERP - ASP.NET Core Web API

Mini ERP is a layered ASP.NET Core Web API project for:
- Employee management
- Inventory management
- JWT-based authentication and authorization
- SQL Server persistence with Entity Framework Core

## Architecture

- `MiniErp.Domain`: Core entities (`Employee`, `InventoryItem`, `AppUser`)
- `MiniErp.Application`: Service/use-case layer, DTOs, and abstraction interfaces
- `MiniErp.Infrastructure`: EF Core, repositories, JWT token service
- `MiniErp.API`: REST API controllers and application bootstrap

## Tech Stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core (SQL Server)
- JWT Bearer Authentication

## Run

1. Update connection string in `MiniErp.API/appsettings.json`:
   - `ConnectionStrings:DefaultConnection`
2. Run API:

```bash
dotnet run --project MiniErp.API
```

3. Open OpenAPI document:
   - `https://localhost:<port>/openapi/v1.json`

## Auth Endpoints

- `POST /api/auth/register`
- `POST /api/auth/login`

Register with role `Admin` to access write endpoints.

## Main Endpoints

- Employees: `/api/employees`
- Inventory: `/api/inventory`

`GET` endpoints require any authenticated user.  
`POST/PUT/DELETE` require `Admin` role.
