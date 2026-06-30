# Generative AI Tools

This document answers the exercise's **"Generative AI tools"** section. It contains (1) the prompt used to generate a task-management REST API, (2) a representative sample of the generated output, and (3) how the output was reviewed, corrected, and hardened.

The same workflow described here was used to accelerate this very solution: generate a first draft, then **review every line critically**, correct the gaps, and add the tests and edge-case handling that a model rarely produces unprompted.

---

## 1. The prompt

> You are a senior .NET engineer. Generate a RESTful API in **C# / ASP.NET Core 8** for managing **tasks**.
>
> **Domain.** A `Task` has: `Title` (required, ≤ 200 chars), `Description` (optional), `Status` (enum: `ToDo`, `InProgress`, `Done`), `DueDate` (optional), and is **associated with a user** (`OwnerId`). A `User` has an email, a display name, and a password.
>
> **Requirements.**
> 1. Follow **Clean Architecture** (Domain / Application / Infrastructure / API layers); business logic must not depend on EF Core or ASP.NET.
> 2. CRUD endpoints for tasks: list, get-by-id, create, update, delete. A user may only see and modify **their own** tasks.
> 3. Auth endpoints: register and login, returning a **JWT**. Protect the task endpoints with `[Authorize]`; include one public endpoint for contrast.
> 4. Persistence with **EF Core**; passwords hashed (not stored in plain text).
> 5. **Input validation** with clear 400 responses; map domain errors to correct status codes (404 when missing, 403 when the task belongs to another user).
> 6. Provide **xUnit** tests for the business logic.
>
> Return the entity classes, the task service, the controllers, and the EF configuration. Use records for DTOs and constructor injection throughout. Keep comments minimal but explain non-obvious decisions.

**Why the prompt is shaped this way.** It pins the framework and version (models drift toward older patterns otherwise), states the architecture and the dependency rule explicitly, and — critically — spells out the **status-code semantics** (404 vs 403) and the **ownership** rule, because those are exactly the things a model omits when asked for "a CRUD API."

---

## 2. Representative sample of the generated output

The model produced the entity, a DTO, a service, and a controller along these lines (condensed):

```csharp
public enum TaskStatus { ToDo, InProgress, Done }   // ⚠ see correction #1

public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public TaskStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public Guid OwnerId { get; set; }
}

public record CreateTaskRequest(string Title, string? Description, TaskStatus Status, DateTime? DueDate);

public class TaskService
{
    private readonly ITaskRepository _repo;
    public TaskService(ITaskRepository repo) => _repo = repo;

    public async Task<TaskItem> GetByIdAsync(Guid id, Guid ownerId)
    {
        var task = await _repo.GetByIdAsync(id);
        if (task is null) throw new NotFoundException();
        if (task.OwnerId != ownerId) throw new ForbiddenException();
        return task;
    }

    public async Task<TaskItem> CreateAsync(CreateTaskRequest req, Guid ownerId)
    {
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = req.Title,
            Description = req.Description,
            Status = req.Status,
            DueDate = req.DueDate,
            OwnerId = ownerId
        };
        await _repo.AddAsync(task);
        return task;
    }
    // Update / Delete followed the same ownership pattern...
}

[ApiController]
[Authorize]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly TaskService _service;
    public TasksController(TaskService service) => _service = service;

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
        => Ok(await _service.GetByIdAsync(id, GetUserId()));

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskRequest req)
        => Ok(await _service.CreateAsync(req, GetUserId()));   // ⚠ see correction #3
}
```

The model got the **shape** right: layered structure, ownership check inside the service, DTOs as records, constructor injection. That is a useful 70% — but it is **not** production-ready, and it is not what shipped in this repo.

---

## 3. Validation, correction, and edge-case handling

Each generated artifact was reviewed and corrected. The notable issues:

**Correction #1 — Naming collision (`TaskStatus`).**
The generated enum was named `TaskStatus`, which collides with `System.Threading.Tasks.TaskStatus` and forces ugly fully-qualified names or `using` aliases throughout. **Fix:** renamed the domain enum to **`TaskState`** (`Todo = 0, InProgress = 1, Done = 2`) with explicit numeric values so the wire format is stable.

**Correction #2 — No input validation.**
The model trusted `req.Title` directly; an empty or 5,000-character title would reach the database. **Fix:** added **FluentValidation** validators (`Title` required + max length, password complexity on register) executed in the controller, returning RFC-7807 `ProblemDetails` with HTTP **400**. The service also trims input and sets `UpdatedAtUtc`.

**Correction #3 — Wrong success status code.**
`Create` returned `200 OK`. A resource-creating endpoint should return **201 Created** with a `Location` header. **Fix:** `CreatedAtAction(nameof(GetById), new { id }, dto)`.

**Correction #4 — Errors weren't mapped to status codes.**
The service threw `NotFoundException` / `ForbiddenException`, but nothing translated them to HTTP responses, so every error would surface as a `500`. **Fix:** a single **exception-handling middleware** maps `NotFound → 404`, `Forbidden → 403`, validation → `400`, and everything else → `500`, all as `ProblemDetails`.

**Correction #5 — Auth was only sketched.**
`GetUserId()` was a stub and JWT generation/validation was missing. **Fix:** implemented `JwtTokenGenerator` (HS256, `sub`/`email`/`name`/`jti` claims), configured `JwtBearer` with `MapInboundClaims = false` and `NameClaimType = "sub"`, and read the id back through an `ICurrentUser` abstraction. Passwords are hashed with **BCrypt** (work factor 12), never stored in plain text.

**Correction #6 — Login enabled user enumeration.**
The drafted login returned distinct "user not found" vs "wrong password" errors. **Fix:** both paths now return the **same** generic "invalid credentials" message, and emails are normalized to lowercase on register and login.

**Correction #7 — The service depended on a concrete `TaskService`/`ITaskRepository` without a unit-of-work boundary, and the controller referenced the concrete service.** **Fix:** introduced interfaces (`ITaskService`, `IUnitOfWork`) so the API depends on abstractions, and `SaveChangesAsync` is an explicit unit-of-work call.

### Edge cases now covered by tests

- Get / update / delete a **non-existent** task → `404`.
- Access a task owned by **another user** → `403` (not `404`, so behavior is explicit and tested).
- **Empty / whitespace** title → `400`.
- **Weak password** on register → `400` (theory test over several weak inputs).
- Calling any task endpoint **without a token** → `401`.
- **Duplicate email** registration → `400`.
- Login with **wrong password** and **unknown email** → identical `400` (enumeration-safe).

---

## 4. Takeaway

Generative AI was genuinely useful for the **scaffolding**: it produced a correct architectural skeleton and the repetitive CRUD/DTO boilerplate far faster than typing it by hand. But the parts that matter most for a senior-level deliverable — **correct HTTP semantics, security hardening, validation, ownership rules, and the tests that prove them** — required deliberate human review and rewriting. The model is an accelerator, not the author; the engineering judgment is in knowing exactly what it left out.
