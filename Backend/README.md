# Retail and Wholesale Backend

ASP.NET Core 10 Web API for retail and wholesale operations. It uses PostgreSQL, Entity Framework Core, JWT authentication, AutoMapper, and a layered Clean Architecture style.

## Requirements

- .NET SDK 10
- PostgreSQL 14 or newer
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Configuration

Create local configuration from the safe template:

```powershell
cd "D:\Full Stack Developer\Backend"
Copy-Item appsettings.example.json appsettings.Development.json
```

Set `ConnectionStrings:DefaultConnection` to your PostgreSQL database and replace the JWT key with a private value of at least 32 characters. Never commit database passwords, JWT keys, OAuth secrets, or provider access tokens. Local `appsettings*.json` files are ignored by Git.

`Auth:ExposeDevelopmentOtp` may be enabled for local testing. Set it to `false` outside local development and connect password recovery to an email or SMS provider for production.

## Run locally

```powershell
cd "D:\Full Stack Developer\Backend"
dotnet restore
dotnet ef database update
dotnet run
```

Swagger is available at `/swagger` while the application runs in Development. The API URL is printed by `dotnet run`.

## Database migrations

Migration files are stored in `Migrations/` and are applied to the configured PostgreSQL database with:

```powershell
dotnet ef database update
```

If EF reports a build failure, stop any running copy of the API first, then run `dotnet build` and retry. If the database is locked, close other migration or database sessions and retry.

## Authentication

Protected requests use this header:

```text
Authorization: Bearer <jwt-token>
```

| Method | Route                       | Purpose                                 |
| ------ | --------------------------- | --------------------------------------- |
| POST   | `/api/Auth/login`           | Local username/password login           |
| POST   | `/api/Auth/logout`          | End the authenticated client session    |
| POST   | `/api/Auth/change-password` | Change the current local password       |
| POST   | `/api/Auth/forgot-password` | Generate a six-digit, ten-minute OTP    |
| POST   | `/api/Auth/reset-password`  | Validate the OTP and set a new password |
| POST   | `/api/Auth/google/login`    | Validate a Google access token          |
| POST   | `/api/Auth/facebook/login`  | Validate a Facebook access token        |

Local passwords and reset OTPs are stored as PBKDF2-derived hashes. Provider access tokens are checked against the provider profile endpoint before a local JWT is issued. The development admin account is created on first successful login with `admin` / `admin123`; change it immediately outside local development.

## Response format

Successful requests use the project response wrapper:

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Success",
  "data": {}
}
```

## Architecture

- `Controllers` - HTTP endpoints, model binding, authorization, and response formatting
- `Service/Interface` - application use-case contracts
- `Service/Implementation` - business rules and orchestration
- `Repositories/Interface` - persistence contracts
- `Repositories/Implementation` - EF Core data access
- `Domain` - entities and enums
- `DTOs` - API request and response contracts
- `Configurations` - `ApplicationDbContext` and AutoMapper profile
- `Migrations` - PostgreSQL schema history
- `Middlewares` - centralized exception handling

Keep controllers thin. Put business rules in services and keep direct database access behind persistence abstractions.
