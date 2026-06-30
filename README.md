# Task Manager — Full-Stack Technical Exercise

A small but production-shaped **task management** application:

- **Backend** — ASP.NET Core 8 Web API, **Clean Architecture**, JWT auth, EF Core (SQLite), unit + integration tests.
- **Frontend** — **Angular 19** (standalone components, signals, reactive forms, lazy routes), responsive UI.

A user registers / logs in, receives a JWT, and manages **their own** tasks (full CRUD). Every task is owned by a user; the API enforces that ownership on every read and write.

The informal user story that drove the work lives in **[USER_STORY.md](./USER_STORY.md)**.

---

## 1. Solution layout

```
Test-Ballastlane/
├── backend/                         # .NET 8 solution (TaskManager.sln)
│   ├── src/
│   │   ├── TaskManager.Domain/          # Entities, enums, domain exceptions (no dependencies)
│   │   ├── TaskManager.Application/     # Use cases, DTOs, validators, interfaces (business logic)
│   │   ├── TaskManager.Infrastructure/  # EF Core, repositories, JWT, BCrypt, seeding
│   │   └── TaskManager.WebApi/          # Controllers, middleware, DI composition root
│   └── tests/
│       ├── TaskManager.Application.Tests/   # Unit tests (services + validators, mocked deps)
│       └── TaskManager.WebApi.Tests/        # Integration tests (in-memory API host)
│
└── frontend/
    └── task-manager-web/            # Angular 19 app
```

The dependency rule points inward: `WebApi → Infrastructure → Application → Domain`. The **Application** layer defines interfaces (`ITaskRepository`, `IJwtTokenGenerator`, `ICurrentUser`, …) that **Infrastructure** implements, so business logic never depends on EF Core, ASP.NET, or any framework detail.

---

## 2. Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | **8.0** |
| Node.js | **20+** (built/tested on 22) |
| npm | 10+ |

No database server is required — the API uses a local **SQLite** file created automatically on first run.

---

## 3. Run the backend

```bash
cd backend
dotnet restore
dotnet run --project src/TaskManager.WebApi
```

- API base URL: **http://localhost:5080**
- Swagger UI: **http://localhost:5080/swagger**

On startup the app creates `taskmanager.db` (SQLite) and **seeds a demo user with three sample tasks**.

### Demo credentials

```
Email:    demo@taskmanager.dev
Password: Demo1234!
```

In Swagger, call `POST /api/auth/login` with those credentials, copy the returned `token`, click **Authorize**, paste the token, and the `/api/tasks` endpoints become available.

---

## 4. Run the frontend

```bash
cd frontend/task-manager-web
npm install
npm start          # ng serve
```

- App: **http://localhost:4200**

The dev environment (`src/environments/environment.ts`) points the app at `http://localhost:5080/api`. CORS is already configured on the API to allow `http://localhost:4200`.

Log in with the demo credentials above, or register a brand-new account from the UI.

---

## 5. API overview

| Method | Route | Auth | Purpose |
|--------|-------|------|---------|
| `POST` | `/api/auth/register` | — | Create a user, returns a JWT |
| `POST` | `/api/auth/login` | — | Authenticate, returns a JWT |
| `GET`  | `/api/auth/me` | ✅ | Authorized endpoint — echoes the current principal |
| `GET`  | `/api/auth/public` | — | Public endpoint (contrast with `/me`) |
| `GET`  | `/api/tasks` | ✅ | List the caller's tasks |
| `GET`  | `/api/tasks/{id}` | ✅ | Get one task (404 if missing, 403 if owned by someone else) |
| `POST` | `/api/tasks` | ✅ | Create a task |
| `PUT`  | `/api/tasks/{id}` | ✅ | Update a task |
| `DELETE` | `/api/tasks/{id}` | ✅ | Delete a task |

### Data model (2 tables, as required)

- **Users** — `Id` (PK), `Email` (unique), `DisplayName`, `PasswordHash`, timestamps.
- **Tasks** — `Id` (PK), `Title`, `Description`, `Status` (enum: ToDo / InProgress / Done), `DueDateUtc`, `OwnerId` (FK → Users), timestamps.

---

## 6. Run the tests

```bash
cd backend
dotnet test
```

This runs both test projects:

- **`TaskManager.Application.Tests`** — pure unit tests for `TaskService` (CRUD + ownership: missing → `NotFound`, wrong owner → `Forbidden`), `AuthService` (register/login, email normalization, enumeration-safe login), and the FluentValidation validators. Dependencies are mocked with **Moq**; assertions use **FluentAssertions**.
- **`TaskManager.WebApi.Tests`** — integration tests that boot the real HTTP pipeline with `WebApplicationFactory<Program>`, swapping SQLite for a per-test **in-memory EF database**. They cover: public vs. authorized endpoints (401 without a token), register → `/me`, weak-password rejection (400), the demo login, the full task CRUD lifecycle, and the cross-user **403** guard.

Frontend build check:

```bash
cd frontend/task-manager-web
npm run build
```

---

## 7. Design notes & decisions

- **Ownership returns 404 vs 403 deliberately.** A task that does not exist returns `404`; a task that exists but belongs to another user returns `403`. This distinction is unit-tested.
- **Enumeration-safe login.** "No such user" and "wrong password" return the **same** error, so the endpoint can't be used to discover which emails are registered.
- **Passwords** are hashed with **BCrypt** (work factor 12). Plain passwords are never stored or logged.
- **JWT claims.** The token carries `sub` (user id), `email`, and `name`. `MapInboundClaims = false` keeps `sub` intact instead of remapping it to a long URI claim type; `ICurrentUser` reads it back consistently.
- **Validation** lives in the Application layer (FluentValidation) and is surfaced as RFC-7807 `ProblemDetails` (HTTP 400) by a single exception-handling middleware.
- **Database creation.** For a friction-free demo the app uses `EnsureCreated()` + an idempotent seeder rather than EF migrations. **To switch to SQL Server**, change only the `ConnectionStrings:Default` value and swap `UseSqlite(...)` for `UseSqlServer(...)` in `Infrastructure/DependencyInjection.cs` — no other layer changes. In a real deployment this would become a proper migration history.
- **Frontend state** uses Angular **signals** as the single source of truth (auth state, task list), **reactive forms** with validation mirroring the server rules, **lazy-loaded** feature routes, an **HTTP interceptor** that attaches the bearer token and logs the user out on 401, and a **functional route guard** protecting `/tasks`.

---

## 8. Generative AI

See **[GENAI.md](./GENAI.md)** for the exercise's "Generative AI tools" section: the prompt used to generate a task-management REST API, a representative sample of the output, and how the output was validated, corrected, and hardened (edge cases + auth).
