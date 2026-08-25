# Backend Documentation

## Architecture

The backend is organized into practical application layers:

- `Controllers` - HTTP endpoints, request binding, authorization, and API responses.
- `Service/Interface` - application use-case contracts.
- `Service/Implementation` - business rules and use-case implementations.
- `Repositories/Interface` - persistence contracts.
- `Repositories/Implementation` - Entity Framework Core persistence operations.
- `Domain/Models` - database-backed domain entities.
- `DTOs` - request and response contracts exposed by the API.
- `Configurations` - `ApplicationDbContext`, database mappings, and AutoMapper profiles.
- `db/Migrations` - PostgreSQL schema history.
- `Middlewares` - cross-cutting HTTP exception handling.

Controllers should remain thin. New business rules belong in a service, and database access should go through a repository or a dedicated persistence abstraction.

## Authentication flow

1. `POST /api/Auth/login` validates a local user and returns a JWT.
2. `POST /api/Auth/google/login` or `POST /api/Auth/facebook/login` validates the external provider profile and persists the external account.
3. Authenticated requests send `Authorization: Bearer <token>`.
4. `POST /api/Auth/change-password` changes the current local password.
5. `POST /api/Auth/forgot-password` creates a six-digit OTP with a ten-minute expiry.
6. `POST /api/Auth/reset-password` validates the OTP and stores the new password hash.
7. `POST /api/Auth/logout` acknowledges logout; the frontend removes the JWT from local storage.

Passwords and OTPs are stored as PBKDF2-derived hashes. Never store plaintext passwords or OTPs in the database.

## Database setup

Ensure PostgreSQL is running and configure the connection string through local configuration or environment variables. Do not commit real credentials.

```powershell
cd "D:\Full Stack Developer\Backend"
dotnet restore
dotnet build
dotnet ef database update
dotnet run
```

Development Swagger is available at `/swagger`.

## Configuration

Copy `appsettings.example.json` to a local configuration file and replace the placeholders. Keep `Auth:ExposeDevelopmentOtp` enabled only for local testing. Production should deliver OTPs through a configured email or SMS provider.
