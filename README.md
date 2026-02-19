# CSCI 6809 Project (a) - Library Management (ASP.NET Core MVC + EF Core + SQLite)

## Project Overview
This project extends the MVC Library Management application by integrating SQLite through Entity Framework Core and removing hard-coded data.

The application supports full CRUD operations for:
- Books
- Authors
- Customers
- Library Branches

Database data is persisted in SQLite, and migrations are applied automatically at startup.

## Tech Stack
- .NET SDK: `10.0.101` (see `global.json`)
- ASP.NET Core MVC (`net10.0`)
- Entity Framework Core
- SQLite
- Visual Studio Code

## Implemented Requirements
- Replaced hard-coded/mock data with database-backed data access.
- Added EF Core + SQLite integration.
- Defined data models for all required entities:
  - `Book`
  - `Author`
  - `Customer`
  - `LibraryBranch`
- Added controllers, views, and view-models for all four entities.
- Implemented CRUD operations from UI for all four entities.
- Added migrations in `Migrations/`.
- Added database seeding (`Data/DbSeeder.cs`) and auto migration on startup.
- Ensured each table has 20+ seeded records.

## Project Structure
- `Controllers/` - MVC controllers for each entity
- `Models/` - EF Core entity models
- `ViewModels/` - view-model classes
- `Views/` - Razor views for CRUD pages
- `Data/AppDbContext.cs` - EF Core DbContext
- `Data/DbSeeder.cs` - migration + seed logic
- `Migrations/` - EF Core migration files
- `library.db` - SQLite database file

## How To Run (Command Line)
Run these commands from the project folder:

```bash
dotnet restore LibraryManagement.csproj
dotnet build LibraryManagement.csproj
dotnet run --project LibraryManagement.csproj
```

Then open:
- `http://localhost:5164`

Ports come from `Properties/launchSettings.json`.

## Database Setup Notes
- Connection string is in `appsettings.json`:
  - `Data Source=library.db`
- Migrations are applied in startup via:
  - `await context.Database.MigrateAsync();`
- Seed data is applied via:
  - `DbSeeder.SeedAsync(...)`

## Recreate Database
If you want to regenerate the local database:

1. Delete `library.db` (and any `*.db-shm`, `*.db-wal` files if present).
2. Run:

```bash
dotnet run --project LibraryManagement.csproj
```

The app will recreate schema via migrations and seed data automatically.

## Troubleshooting
- If `dotnet build` says multiple project/solution files exist, specify the project explicitly:
  - `dotnet build LibraryManagement.csproj`
- If you see `NU1900` warnings, it is usually NuGet source connectivity; warnings do not necessarily block build/run when packages are already restored.

