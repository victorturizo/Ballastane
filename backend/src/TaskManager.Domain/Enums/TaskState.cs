namespace TaskManager.Domain.Enums;

/// <summary>
/// Lifecycle of a task. Named TaskState (not TaskStatus) to avoid colliding with
/// System.Threading.Tasks.TaskStatus and to keep intent explicit at call sites.
/// </summary>
public enum TaskState
{
    Todo = 0,
    InProgress = 1,
    Done = 2
}
