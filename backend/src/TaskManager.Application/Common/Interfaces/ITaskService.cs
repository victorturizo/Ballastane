using TaskManager.Application.Tasks.Dtos;

namespace TaskManager.Application.Common.Interfaces;

public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> GetMineAsync(Guid ownerId, CancellationToken ct = default);
    Task<TaskDto> GetByIdAsync(Guid id, Guid ownerId, CancellationToken ct = default);
    Task<TaskDto> CreateAsync(CreateTaskRequest request, Guid ownerId, CancellationToken ct = default);
    Task<TaskDto> UpdateAsync(Guid id, UpdateTaskRequest request, Guid ownerId, CancellationToken ct = default);
    Task DeleteAsync(Guid id, Guid ownerId, CancellationToken ct = default);
}
