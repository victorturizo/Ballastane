using TaskManager.Domain.Enums;

namespace TaskManager.Application.Tasks.Dtos;

public record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    TaskState Status,
    DateTime? DueDateUtc,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
