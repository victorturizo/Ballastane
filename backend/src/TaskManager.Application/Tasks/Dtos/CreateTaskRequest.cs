using TaskManager.Domain.Enums;

namespace TaskManager.Application.Tasks.Dtos;

public record CreateTaskRequest(
    string Title,
    string? Description,
    TaskState Status,
    DateTime? DueDateUtc);
