# Retail and Wholesale Backend

ASP.NET Core Web API for retail and wholesale operations. The backend uses PostgreSQL, Entity Framework Core, JWT authentication, AutoMapper, and a layered controller/service/repository structure.

## Requirements

- .NET SDK 10
- PostgreSQL
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Configuration

Update `appsettings.json` or use user secrets/environment variables for the database connection and JWT settings. Do not commit real passwords, JWT keys, or provider secrets.

The development configuration can expose an OTP in the API response with `Auth:ExposeDevelopmentOtp: true`. Keep this disabled outside local development and connect the reset flow to an email/SMS provider for production.

## Run

```powershell
cd "D:\Full Stack Developer\Backend"
dotnet restore
dotnet run
```

Swagger is available in Development at `/swagger`.

## Database migrations

```powershell
dotnet ef database update
```

The database must be running and the configured connection string must be valid before applying migrations.

## Authentication endpoints

- `POST /api/Auth/login`
- `POST /api/Auth/logout` (Bearer token required)
- `POST /api/Auth/change-password` (Bearer token required)
- `POST /api/Auth/forgot-password`
- `POST /api/Auth/reset-password`
- `POST /api/Auth/google/login`
- `POST /api/Auth/facebook/login`

Passwords and reset OTPs are stored as PBKDF2-derived hashes. External provider tokens are validated against the provider profile endpoint before a local JWT is issued.

## Architecture

- `Controllers` - HTTP/API adapters
- `Service` - application use cases and business rules
- `Repositories` - persistence abstractions and implementations
- `Domain` - domain entities and enums
- `Configurations` - EF Core context and AutoMapper profile
- `DTOs` - API request and response contracts
- `db/Migrations` - database schema history
