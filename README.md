# Project & Task Management API

A scalable backend system built for the **Backend .NET Developer Technical Assessment**.

Implements a simple Project & Task management service using **ASP.NET Core Web API**, **Clean Architecture**, **CQRS + MediatR**, **EF Core**, **JWT auth**, and **SQL Server**.

---

## Tech Stack

- **.NET 9** / ASP.NET Core Web API
- **Entity Framework Core 9** (SQL Server provider)
- **ASP.NET Core Identity** + **JWT Bearer** authentication
- **MediatR** (CQRS request pipeline)
- **FluentValidation** (request validation via MediatR pipeline)
- **Serilog** (structured request logging)
- **Swashbuckle / Swagger** with JWT support
- **Asp.Versioning** (API versioning - `/api/v1/...`)
- **Redis** (optional - distributed cache; falls back to in-memory)
- **xUnit + FluentAssertions + EF InMemory** (unit tests)
- **Docker / docker-compose**

---

## Architecture Overview (Clean Architecture)

```
src/
├── Core/
│   ├── ProjectTaskManagement.Domain          # Entities, enums, constants, exceptions
│   └── ProjectTaskManagement.Application     # CQRS handlers, DTOs, validators, abstractions
├── Infrastructure/
│   └── ProjectTaskManagement.Infrastructure  # EF Core, Identity, JWT, caching, seeding
└── Presentation/
    └── ProjectTaskManagement.API             # Controllers, middleware, Swagger, Program.cs
tests/
└── ProjectTaskManagement.UnitTests           # xUnit handler + validator tests
```

### Dependency direction

```
API ──► Application ──► Domain
 │            ▲
 └► Infrastructure ──► Application ──► Domain
```

- **Domain** — pure, dependency-free business types.
- **Application** — orchestration via MediatR commands/queries; depends only on `Microsoft.EntityFrameworkCore.Abstractions` for `DbSet<T>` on the persistence interface.
- **Infrastructure** — implements abstractions defined in Application (`IApplicationDbContext`, `IIdentityService`, `IJwtTokenService`, `ICurrentUserService`, `ICacheService`).
- **API** — composition root: wires Application + Infrastructure, exposes HTTP endpoints, handles cross-cutting concerns (exceptions, CORS, Swagger).

### Cross-cutting

- **Global exception middleware** maps domain/application exceptions to RFC-friendly HTTP responses with a `ApiResponse<T>` envelope.
- **MediatR pipeline behaviors**: `ValidationBehavior` (auto-runs FluentValidation), `LoggingBehavior`.
- **Generic response wrapper** (`ApiResponse<T>`) for all success/failure responses.
- **Role-based authorization** — `Admin` and `User` roles seeded; ready for `[Authorize(Roles = "Admin")]` usage.
- **API versioning** via URL segment.

---

## Endpoints

All endpoints are versioned under `/api/v1/`. JWT bearer required except `register` / `login`.

### Auth

| Verb | Route                       | Description           |
|------|-----------------------------|-----------------------|
| POST | `/api/v1/auth/register`     | Register new user     |
| POST | `/api/v1/auth/login`        | Login → JWT           |

### Projects

| Verb | Route                            | Description                |
|------|----------------------------------|----------------------------|
| GET  | `/api/v1/projects`               | List projects (paged)      |
| GET  | `/api/v1/projects/{id}`          | Get project by id          |
| POST | `/api/v1/projects`               | Create project             |
| PUT  | `/api/v1/projects/{id}`          | Update project             |
| DELETE | `/api/v1/projects/{id}`        | Delete project             |

### Tasks

| Verb   | Route                                          | Description                  |
|--------|------------------------------------------------|------------------------------|
| GET    | `/api/v1/tasks/by-project/{projectId}`         | List tasks of a project      |
| POST   | `/api/v1/tasks`                                | Create task                  |
| PATCH  | `/api/v1/tasks/{id}/status`                    | Update task status           |
| DELETE | `/api/v1/tasks/{id}`                           | Delete task                  |

---

## Models

**Project**: `Id`, `Name`, `Description`, `CreatedAt`, `UpdatedAt`, `OwnerId`, `Tasks`

**TaskItem**: `Id`, `Title`, `Description`, `Status` (`Todo` / `InProgress` / `Done` / `Cancelled`), `DueDate`, `Priority` (`Low` / `Medium` / `High` / `Critical`), `ProjectId`, `CreatedAt`, `UpdatedAt`

---

## Setup

### Prerequisites

- .NET 9 SDK (or newer SDK targeting `net9.0`)
- SQL Server (LocalDB on Windows, or a remote/Docker instance)
- `dotnet-ef` global tool: `dotnet tool install --global dotnet-ef`
- *(Optional)* Docker + Docker Compose
- *(Optional)* Redis if you want distributed caching

### Clone & restore

```bash
git clone <repo-url>
cd ProjectTaskManagement
dotnet restore
```

### Configure

Edit `src/Presentation/ProjectTaskManagement.API/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=...;Database=ProjectTaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True",
  "Redis": ""
},
"Jwt": {
  "Issuer": "ProjectTaskManagement.API",
  "Audience": "ProjectTaskManagement.Clients",
  "SecretKey": "REPLACE-WITH-A-32+CHAR-SECRET",
  "AccessTokenExpirationMinutes": 120
}
```

> For production, use User Secrets / environment variables for `Jwt:SecretKey` and the DB connection string. The current value is dev-only.

### Migrations

Migrations live in `src/Infrastructure/ProjectTaskManagement.Infrastructure/Persistence/Migrations/`. The initial migration `InitialCreate` is committed.

To apply migrations manually:

```bash
dotnet ef database update \
  --project src/Infrastructure/ProjectTaskManagement.Infrastructure \
  --startup-project src/Presentation/ProjectTaskManagement.API
```

When `RunMigrationsOnStartup = true` (default in `appsettings.json`), the app auto-migrates and seeds roles + an admin user on first run.

To add a new migration:

```bash
dotnet ef migrations add <Name> \
  --project src/Infrastructure/ProjectTaskManagement.Infrastructure \
  --startup-project src/Presentation/ProjectTaskManagement.API \
  --output-dir Persistence/Migrations
```

### Run

```bash
dotnet run --project src/Presentation/ProjectTaskManagement.API
```

Swagger UI → `https://localhost:7xxx/swagger` (port shown in console).

### Seeded admin (dev)

- Email: `admin@ptm.local`
- Password: `Admin#12345`
- Roles: `Admin`, `User`

---

## Docker

```bash
docker compose up --build
```

This brings up:
- SQL Server 2022 on port `1433`
- Redis on port `6379`
- API on port `8080`

The API uses environment variables for connection strings and JWT secret (see `docker-compose.yml`).

---

## Tests

```bash
dotnet test
```

Covers Application-layer command handlers and validators using EF Core InMemory + FluentAssertions.

---

## Postman Collection

A ready-to-import collection is in `postman/ProjectTaskManagement.postman_collection.json`. It includes:

1. Register → captures `accessToken`
2. Login → captures `accessToken`
3. Project CRUD
4. Task CRUD

Set the `baseUrl` variable to your API URL (e.g. `https://localhost:7001`).

---

## Notes on .NET Version

The task spec calls for **.NET 9**. The solution targets `net9.0`. It builds and tests cleanly on `.NET 10` SDK as well, because `net9.0` is an LTS target framework supported by newer SDKs.

---

## Submission checklist

- [x] Clean Architecture (Domain / Application / Infrastructure / API)
- [x] CQRS + MediatR
- [x] DTOs & FluentValidation
- [x] JWT auth + ASP.NET Core Identity
- [x] Global exception middleware
- [x] Generic response wrapper (`ApiResponse<T>`)
- [x] API versioning (URL-segmented)
- [x] Role-based authorization (Admin/User seeded)
- [x] EF Core migrations committed
- [x] Swagger w/ JWT
- [x] Dockerfile + docker-compose
- [x] Unit tests
- [x] Redis cache (optional, in-memory fallback)
- [x] Postman collection
