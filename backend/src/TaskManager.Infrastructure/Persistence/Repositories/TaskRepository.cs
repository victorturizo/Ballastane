using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistence.Repositories;

public sealed class TaskRepository(AppDbContext db) : ITaskRepository
{
    public async Task<IReadOnlyList<TaskItem>> GetByOwnerAsync(Guid ownerId, CancellationToken ct = default)
        => await db.Tasks
            .AsNoTracking()
            .Where(t => t.OwnerId == ownerId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .ToListAsync(ct);

    public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task AddAsync(TaskItem task, CancellationToken ct = default)
        => await db.Tasks.AddAsync(task, ct);

    public void Update(TaskItem task) => db.Tasks.Update(task);

    public void Remove(TaskItem task) => db.Tasks.Remove(task);
}
