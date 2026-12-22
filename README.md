# Warsha: ITI Menoufia Summer Training Graduation Project (2024, One Month)

This is the one-month 2024 ITI summer training project at Menoufia, not the nine-month ITI professional training program.

ITI graduation project: an ASP.NET Core MVC web app for managing training courses and the enrollments on them, with role-based accounts and external logins.

## Features

- Course CRUD: list, create, details, edit and delete
- Enrollment management, with separate view models for creating and editing enrollments
- ASP.NET Core Identity accounts and roles, plus admin screens for users and roles
- External sign-in with Google, Facebook and Microsoft accounts
- JSON API controllers for enrollments and users alongside the MVC pages

## Stack

- ASP.NET Core MVC
- Entity Framework Core with SQL Server (the SQLite provider is also referenced)
- ASP.NET Core Identity with EF Core stores, the default Identity UI and scaffolded Identity pages
- Google, Facebook and Microsoft account authentication

## Project layout

- `Warsha-MVC/Controllers` - MVC controllers, plus `Controllers/API` for JSON endpoints
- `Warsha-MVC/Models` - `Course`, `Enrollment`, `ApplicationUser`
- `Warsha-MVC/Data` - `ApplicationDbContext` and the EF Core migrations (Identity schema, seeded roles and admin user)
- `Warsha-MVC/Services` - enrollment and user services
- `Warsha-MVC/ViewModels` - form and list view models for courses, enrollments, users and roles
- `Warsha-MVC/Views` - Razor views for courses, enrollments, users and roles

## Run it

1. Install the .NET SDK 11 and a SQL Server instance.
2. Set the `DefaultConnection` connection string in configuration (user secrets or `appsettings.Development.json`).
3. Apply the migrations:

   ```bash
   dotnet ef database update --project Warsha-MVC
   ```

4. Start the app:

   ```bash
   dotnet run --project Warsha-MVC
   ```

The default route opens the Courses page. External logins need their client IDs and secrets under `Authentication` in configuration.

## Run it with Docker

Nothing needs to be installed except Docker. From a fresh clone:

```bash
docker compose up --build
```

Then open <http://localhost:8080>.

Compose starts two containers: the site and a SQL Server 2022 database. The site waits for the database and applies the EF Core migrations on first start, so the schema and the seeded roles are created for you. The database lives in the `mssql-data` volume and survives restarts; `docker compose down -v` throws it away and the next start begins from an empty database.

The site seeds one admin account so the demo is usable straight away: `admin@warsha.local`, password `Warsha!Admin1`. **Change that password before anyone else can reach the site**, or drop `SeedAdmin__Email` and `SeedAdmin__Password` from `docker-compose.yml` to turn the seed off. The SA password is a throwaway default too; override either before starting:

```bash
MSSQL_SA_PASSWORD='YourOwn!Passw0rd' SEED_ADMIN_PASSWORD='Another!Passw0rd' docker compose up --build
```

## Configuration

Nothing secret is committed. `Warsha-MVC/appsettings.json` holds safe placeholder values so a clone starts without editing anything, and the real values come from the environment (Docker) or user secrets (local development):

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=Warsha;User Id=sa;Password=...;TrustServerCertificate=True"
dotnet user-secrets set "Authentication:Google:ClientId" "..."   # and ClientSecret
```

| Setting | What it does |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | SQL Server connection string. The committed default points at `localhost,1433`, the compose database published on the host. |
| `Database__MigrateOnStartup` | `true` applies the EF Core migrations when the app starts. Compose sets it; a local `dotnet run` expects `dotnet ef database update` first. |
| `SeedAdmin__Email` / `SeedAdmin__Password` | Creates that account in the Admin role on startup. Off unless both are set. |
| `Authentication__Google__ClientId` / `__ClientSecret` | Google sign-in. The button only appears when both are set. |
| `Authentication__Facebook__AppId` / `__AppSecret` | Facebook sign-in, same rule. |
| `Authentication__Microsoft__ClientId` / `__ClientSecret` | Microsoft sign-in, same rule. |

Running without Docker: start a SQL Server, run `dotnet ef database update --project Warsha-MVC`, then `dotnet run --project Warsha-MVC`.
