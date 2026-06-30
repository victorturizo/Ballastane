using TaskManager.Application.Tasks.Dtos;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Tasks.Mapping;

/// <summary>
/// Manual mapping. Chosen over AutoMapper deliberately: zero reflection, trivially
/// unit-testable, and explicit about exactly which fields cross the boundary.
/// </summary>
public static class TaskMappings
{
    public static TaskDto ToDto(this TaskItem entity) => new(
        entity.Id,
        entity.Title,
        entity.Description,
        entity.Status,
        entity.DueDateUtc,
        entity.CreatedAtUtc,
        entity.UpdatedAtUtc);
}
