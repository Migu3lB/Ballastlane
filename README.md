# Ballastlane Task Manager

A full-stack task management application built with .NET 9 and React + TypeScript.

## Architecture

Clean Architecture with four layers:

- **Domain** — Entities, enums, exceptions, repository interfaces
- **Application** — Services, DTOs, validators
- **Infrastructure** — SQLite repositories (raw ADO.NET), JWT, BCrypt
- **API** — ASP.NET Web API controllers, middleware, DI configuration

Frontend is a standalone React SPA that communicates with the API via REST.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | .NET 9, ASP.NET Web API |
| Database | SQLite (Microsoft.Data.Sqlite, raw ADO.NET) |
| Auth | JWT Bearer tokens, BCrypt password hashing |
| Frontend | React 18, TypeScript, Vite, CSS Modules |
| Testing | xUnit, NSubstitute, FluentAssertions |

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 18+](https://nodejs.org/)

## Getting Started

### Backend

```bash
dotnet restore
dotnet build
dotnet run --project src/Ballastlane.API
```

The API starts at `http://localhost:5151`. Swagger UI is available at `/swagger` in development mode.

### Frontend

```bash
cd src/Ballastlane.Web
npm install
npm run dev
```

The frontend starts at `http://localhost:5173` and proxies API requests to the backend.

### Running Tests

```bash
dotnet test
```

This runs all test suites:
- **Domain.Tests** — Entity creation and validation (24 tests)
- **Application.Tests** — Service logic with mocked repositories (25 tests)
- **Infrastructure.Tests** — Repository integration tests with in-memory SQLite (13 tests)
- **API.Tests** — End-to-end integration tests with WebApplicationFactory (10 tests)

## Demo Credentials

The database seeds a demo user on first run:

- **Email:** demo@ballastlane.com
- **Password:** Password123!

## API Endpoints

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/auth/register` | No | Register a new user |
| POST | `/api/auth/login` | No | Login and receive JWT |
| GET | `/api/tasks` | Yes | List authenticated user's tasks |
| GET | `/api/tasks/{id}` | Yes | Get a specific task |
| POST | `/api/tasks` | Yes | Create a new task |
| PUT | `/api/tasks/{id}` | Yes | Update an existing task |
| DELETE | `/api/tasks/{id}` | Yes | Delete a task |
| GET | `/api/health` | No | Health check |

## Project Structure

```
Ballastlane/
├── src/
│   ├── Ballastlane.Domain/           # Entities, interfaces, exceptions
│   ├── Ballastlane.Application/      # Services, DTOs, validators
│   ├── Ballastlane.Infrastructure/   # Repositories, JWT, BCrypt, DB
│   ├── Ballastlane.API/              # Controllers, middleware, config
│   └── Ballastlane.Web/              # React + TypeScript frontend
└── tests/
    ├── Ballastlane.Domain.Tests/
    ├── Ballastlane.Application.Tests/
    ├── Ballastlane.Infrastructure.Tests/
    └── Ballastlane.API.Tests/
```

## Key Design Decisions

- **No ORM** — Raw ADO.NET with parameterized queries demonstrates data access fundamentals
- **Factory methods with private setters** — Domain entities enforce their own invariants; invalid state is impossible
- **Two-layer validation** — Application validators catch malformed input early; domain enforces business rules as a last defense
- **UserId scoping at service layer** — Tasks are always filtered by the authenticated user, enforced in services rather than controllers for testability
- **CSS Modules** — Scoped styles per component with shared design tokens; no utility-class clutter in markup
