# TechChallengeBackEnd

ASP.NET Core 8 Web API for the address management challenge.

## Overview

This backend provides:

- CRUD endpoints for address entries
- searchable and paginated address listing
- management endpoints for cities and countries
- simple role-based login for `admin`, `user`, and `guest`
- PostgreSQL persistence via Entity Framework Core

The domain model currently uses separate entities for:

- `Person`
- `AddressEntry`
- `City`
- `Country`

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- PostgreSQL
- FluentValidation
- Swagger / OpenAPI

## Prerequisites

Install the following locally:

- .NET 8 SDK
- PostgreSQL

## Configuration

The default connection string is stored in [appsettings.json/appsettings.Development.json]:

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=addressbook;Username=postgres;Password=postgres"
```

Adjust this if your local PostgreSQL setup is different.

## Database Migration

From the backend project folder:

```powershell
cd TechChallengeBackEnd
```

Common migration commands:

Create a migration:

```powershell
dotnet ef migrations add <MigrationName>
```

Apply migrations:

```powershell
dotnet ef database update
```

Drop the database:

```powershell
dotnet ef database drop
```

These commands will use the backend project's `AppDbContext`.

## Start The Backend

The frontend currently expects the backend on:

- `https://localhost:44357`

Recommended start command:

```powershell
dotnet run --launch-profile "IIS Express"
```

This uses:

- `https://localhost:44357`
- `http://localhost:8953`

Alternative profiles from [launchSettings.json]:

- `http` profile: `http://localhost:5052`
- `https` profile: `https://localhost:7274`

If you use one of those instead, the frontend API base URLs must be adjusted accordingly.

## API Notes

- CORS is configured for `http://localhost:4200`
- Swagger is available in development under `/swagger`
- address list queries support paging, filtering, sorting, and selectable response columns

## Demo Login Users

Authentication is intentionally simplified for the challenge and uses demo in-memory users.

Available users:

- `admin / admin123`
- `user / user123`
- `guest / guest123`

Permissions:

- `admin`: can manage addresses, cities, and countries
- `user`: can manage addresses
- `guest`: read-only access

## Validation

Validation is implemented with FluentValidation for:

- creating address entries
- updating address entries
- validating paged list query parameters

Example: house numbers must contain at least one digit.

## Testing

Backend tests are located in [Tests].

Run them with:

```powershell
dotnet test ..\TechChallengeBackEnd\Tests\Tests.csproj
```

If the test run reports that the API assembly is locked, stop any currently running backend process first and retry.

## Assumptions / Challenge Notes

- authentication is demo-only and not production-ready
- passwords and tokens are not persisted in a user database
- local PostgreSQL is required
- seed data for countries, cities, people, and address entries is included through EF Core model seeding
