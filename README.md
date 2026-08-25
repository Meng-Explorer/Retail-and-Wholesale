# Retail and Wholesale

Retail and wholesale management application with an ASP.NET Core Web API, PostgreSQL database, and Vue 3 frontend.

## Repository structure

```text
Backend/    ASP.NET Core API, domain, services, repositories, EF Core migrations
Frontend/   Vue 3 + Vite dashboard
```

## Requirements

- .NET SDK 10
- Node.js 20 or newer
- PostgreSQL
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Clone

```powershell
git clone https://github.com/Meng-Explorer/Retail-and-Wholesale.git
cd Retail-and-Wholesale
```

## Configure the backend

Copy the safe example configuration and replace the database and JWT placeholders locally:

```powershell
Copy-Item Backend\appsettings.example.json Backend\appsettings.Development.json
```

Do not commit real database passwords, JWT keys, OAuth secrets, or other credentials.

## Start the backend

Make sure PostgreSQL is running, then run:

```powershell
cd Backend
dotnet restore
dotnet ef database update
dotnet run
```

The API runs on the URL printed by ASP.NET Core. Swagger is available at `/swagger` in Development.

## Start the frontend

Open a second terminal from the repository root:

```powershell
cd Frontend
npm install
npm run dev
```

Vite proxies `/api` requests to the backend at `http://localhost:5210`. Update `Frontend/vite.config.js` if the backend uses a different port.

## Development login

The first login with the existing development credentials creates the local administrator account:

- Username: `admin`
- Password: `admin123`

Change this password immediately in any shared or non-development environment.

## Main features

- Dashboard for stock and operations
- Store, customer, and item management
- Stock transfers and sales orders
- Reports and customer ledger views
- Google and Facebook provider login integration
- Change password and logout
- Forgot-password OTP and password reset

Provider OAuth credentials and production email/SMS delivery must be configured before using those features outside local development.

## More documentation

- [Backend setup and architecture](Backend/README.md)
- [Frontend setup and routes](Frontend/README.md)
- [Backend architecture and authentication notes](Backend/Docs/README.md)
