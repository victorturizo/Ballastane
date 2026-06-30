using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.Tasks.Dtos;
using TaskManager.Application.Tasks.Mapping;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Application.Tasks.Services;

public sealed class TaskService(ITaskRepository tasks, IUnitOfWork uow) : ITaskService
{
    public async Task<IReadOnlyList<TaskDto>> GetMineAsync(Guid ownerId, CancellationToken ct = default)
    {
        var items = await tasks.GetByOwnerAsync(ownerId, ct);
        return items.Select(t => t.ToDto()).ToList();
    }

    public async Task<TaskDto> GetByIdAsync(Guid id, Guid ownerId, CancellationToken ct = default)
    {
        var entity = await GetOwnedOrThrowAsync(id, ownerId, ct);
        return entity.ToDto();
    }

    public async Task<TaskDto> CreateAsync(CreateTaskRequest request, Guid ownerId, CancellationToken ct = default)
    {
        var entity = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = request.Status,
            DueDateUtc = request.DueDateUtc,
            OwnerId = ownerId
        };

        await tasks.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<TaskDto> UpdateAsync(Guid id, UpdateTaskRequest request, Guid ownerId, CancellationToken ct = default)
    {
        var entity = await GetOwnedOrThrowAsync(id, ownerId, ct);

        entity.Title = request.Title.Trim();
        entity.Description = request.Description?.Trim();
        entity.Status = request.Status;
        entity.DueDateUtc = request.DueDateUtc;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        tasks.Update(entity);
        await uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task DeleteAsync(Guid id, Guid ownerId, CancellationToken ct = default)
    {
        var entity = await GetOwnedOrThrowAsync(id, ownerId, ct);
        tasks.Remove(entity);
        await uow.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Centralised ownership check: a missing task and a task owned by someone else
    /// are treated distinctly (404 vs 403) so the API surfaces accurate semantics.
    /// </summary>
    private async Task<TaskItem> GetOwnedOrThrowAsync(Guid id, Guid ownerId, CancellationToken ct)
    {
        var entity = await tasks.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        if (entity.OwnerId != ownerId)
            throw new ForbiddenException("You do not have access to this task.");

        return entity;
    }
}
