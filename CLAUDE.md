# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

ASP.NET Core Web API (.NET 9) backing the "ProyectosExternos" (BYD) system. Single-project solution, early stage (one controller/service pair implemented; the rest is template scaffolding).

## Commands

```bash
dotnet restore                 # restore packages
dotnet build                   # build
dotnet run                     # run using default launch profile
dotnet watch run                # run with hot reload
```

Launch profiles (`Properties/launchSettings.json`):
- `http` → `http://localhost:5009`
- `https` → `https://localhost:7135` / `http://localhost:5009`
- Swagger UI is only wired up when `ASPNETCORE_ENVIRONMENT=Development` (the default for these profiles), served at `/swagger`.

There is no test project in the solution yet.

## Configuration

- Connection string lives under `ConnectionStrings:DefaultConnection` in `appsettings.json`, consumed in `Program.cs` via `UseSqlServer(...)`.
- The project has a `UserSecretsId` configured, so local overrides should go through `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "..." --project ProyectosExternosApi.csproj` rather than editing `appsettings.json` directly.
- No EF Core migrations tooling is referenced (no `Microsoft.EntityFrameworkCore.Design` package, no `Migrations/` folder). The database schema is managed externally — `AppDbContext.OnModelCreating` only maps entities onto tables that must already exist; do not add `dotnet ef migrations` workflows without also adding the Design package.

## Architecture

Request flow is a straight, unidirectional layering:

```
Controller → Service (interface + impl, DI-scoped) → AppDbContext (EF Core) → SQL Server
```

- **Controllers** (`Controllers/`) are thin: they take a service interface via constructor injection and return `Ok(...)`. No business logic or EF Core usage in controllers.
- **Services** (`Services/`) do the querying and map entities to DTOs inline (no AutoMapper/Mapster). Each service has a paired interface (`IEstadoReporteService` / `EstadoReporteService`) registered as `Scoped` in `Program.cs`.
- **Entities** (`Entities/`) are plain classes mapped via Fluent API in `Data/AppDbContext.cs::OnModelCreating` — there are no data annotations on entities. Tables live in the `byd` SQL Server schema, named `tbl_<PascalCaseName>` (e.g. `tbl_EstadosReporte`), with snake_case columns prefixed by a short abbreviation of the entity (e.g. `EstadoReporte` → `Ere*` in C#, `ere_*` in SQL: `ere_id`, `ere_nombre`, `ere_fecha_creacion`, `ere_fecha_modificacion`). Follow this same abbreviation-prefix convention when adding new entities/tables.
- **DTOs** (`Dtos/`) are the only shapes returned from controllers; never return entities directly from a service.
- **Middlewares** (`Middlewares/`): `ExceptionHandlingMiddleware` is registered first in the pipeline (before Swagger/HTTPS redirection/auth) and catches all unhandled exceptions, logging them and returning a generic `500` JSON body — individual endpoints should not need their own try/catch for unexpected failures.
- `WeatherForecastController`/`WeatherForecast.cs` are leftover project-template scaffolding (note it routes at `[controller]`, not `api/[controller]` like the real controller) — treat as unused boilerplate, not a pattern to follow.
- No authentication/authorization scheme is currently registered (`UseAuthorization()` is called but no scheme is configured).
