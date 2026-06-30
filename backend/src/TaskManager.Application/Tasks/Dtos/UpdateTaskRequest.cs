using TaskManager.Domain.Enums;

namespace TaskManager.Application.Tasks.Dtos;

public record UpdateTaskRequest(
    string Title,
    string? Description,
    TaskState Status,
    DateTime? DueDateUtc);
