using TaskManager.Domain.Common;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskState Status { get; set; } = TaskState.Todo;
    public DateTime? DueDateUtc { get; set; }

    // Task is owned by a user (foreign key relationship).
    public Guid OwnerId { get; set; }
    public User? Owner { get; set; }
}
