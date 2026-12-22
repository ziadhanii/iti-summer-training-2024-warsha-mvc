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
