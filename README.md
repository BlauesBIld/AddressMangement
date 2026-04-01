# Address Management Tech Challenge

Full-stack address management application with:

- ASP.NET Core 8 backend
- Angular 21 frontend
- PostgreSQL database

## Overview

The application supports:

- viewing address entries for anyone
- filtering, sorting, and pagination
- creating, editing, and deleting address entries for users
- managing cities and countries for admins
- simple role-based login

The current domain model separates:

- `Person`
- `AddressEntry`
- `City`
- `Country`

## Tech Stack

### Backend

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- PostgreSQL via `Npgsql`
- FluentValidation
- Swagger / OpenAPI

### Frontend

- Angular 21
- TypeScript
- RxJS
- Angular Router
- Angular Reactive Forms

### Testing

- xUnit
- Moq
- FluentAssertions
- Vitest

## Prerequisites

Install the following locally:

- .NET 8 SDK
- Node.js + npm
- PostgreSQL

## Project Structure

- `TechChallengeBackEnd/` contains the ASP.NET Core API
- `TechChallengeFrontEnd/` contains the Angular frontend

## Database Configuration

The default backend connection string is defined in [appsettings.json/appsettings.Development.json]:

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=addressbook;Username=postgres;Password=postgres"
```

If your local PostgreSQL setup is different, adjust that connection string before running the app.

## Database Migration

From the backend project folder:

```powershell
cd TechChallengeBackEnd\TechChallengeBackEnd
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

This creates and updates the local PostgreSQL schema depending on the command used.
In the case that the database already exists with data, it is need to drop the database:

```powershell
dotnet ef database drop
```

These comands will automatically use AppDbContext.cs, if that should not be the case, it needs to be specified in the command or configuration of the IDE.

## Start The Backend

The frontend currently expects the backend on:

- `https://localhost:44357`

Recommended start command from the repository root:

```powershell
dotnet run --project TechChallengeBackEnd\TechChallengeBackEnd\TechChallengeBackEnd.csproj --launch-profile "IIS Express"
```

This uses the ports defined in [launchSettings.json]:

- `https://localhost:44357`
- `http://localhost:8953`

If you use a different backend profile, update the frontend API URLs accordingly.

## Start The Frontend

From the frontend folder:

```powershell
cd TechChallengeFrontEnd
npm install
npm start
```

Then open:

- `http://localhost:4200`

## Frontend / Backend Integration Notes

The frontend currently targets:

- `https://localhost:44357/api/address-entries`
- `https://localhost:44357/api/auth`

These base URLs are currently hardcoded in:

- [address.ts]
- [auth.ts]

The backend is configured to allow CORS for:

- `http://localhost:4200`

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

## Local Run Order

Recommended local startup order:

1. Start PostgreSQL.
2. Change into `TechChallengeBackEnd\TechChallengeBackEnd`.
3. Run `dotnet ef database update`.
4. Start the backend on `https://localhost:44357`.
5. Start the frontend with `npm start`.
6. Open `http://localhost:4200`.

## Useful Commands

### Backend

Build:

```powershell
dotnet build TechChallengeBackEnd\TechChallengeBackEnd\TechChallengeBackEnd.csproj
```

Run tests:

```powershell
dotnet test TechChallengeBackEnd\Tests\Tests.csproj
```

If tests fail with a file-lock error, stop any running backend instance and retry.

### Frontend

Build:

```powershell
cd TechChallengeFrontEnd
npm run build
```

Run tests:

```powershell
cd TechChallengeFrontEnd
npm test -- --watch=false
```

## Functional Notes

### Address Directory

The address directory supports:

- filtering by first name, last name, street, city, and country
- pagination
- sorting
- selecting entries per page
- selecting visible columns

The visible columns feature is backend-driven. The selected columns are sent to the API and influence the projected response payload instead of only hiding columns in the UI after all data is fetched.

### Address Form

The address form supports:

- creating entries
- editing entries
- backend-aligned validation
- searchable city selection using a dropdown

The city field is not manually editable. The user selects a city from backend-provided search results.

## Assumptions / Challenge Notes

- authentication is simplified for challenge purposes and is not production-ready
- users are not stored in the database
- local PostgreSQL is required
- seed data for countries, cities, people, and address entries is included through EF Core model seeding
- API base URLs are currently hardcoded for local development