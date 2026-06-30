using FluentAssertions;
using Moq;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.Tasks.Dtos;
using TaskManager.Application.Tasks.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Application.Tests.Tasks;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly TaskService _sut;
    private readonly Guid _owner = Guid.NewGuid();

    public TaskServiceTests() => _sut = new TaskService(_repo.Object, _uow.Object);

    [Fact]
    public async Task CreateAsync_persists_task_and_returns_dto()
    {
        var request = new CreateTaskRequest("  Write tests  ", " desc ", TaskState.Todo, null);

        var result = await _sut.CreateAsync(request, _owner);

        result.Title.Should().Be("Write tests");          // trimmed
        result.Description.Should().Be("desc");            // trimmed
        _repo.Verify(r => r.AddAsync(
            It.Is<TaskItem>(t => t.OwnerId == _owner && t.Title == "Write tests"),
            It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_throws_NotFound_when_missing()
    {
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync((TaskItem?)null);

        var act = () => _sut.GetByIdAsync(Guid.NewGuid(), _owner);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetByIdAsync_throws_Forbidden_when_owned_by_someone_else()
    {
        var task = new TaskItem { Title = "x", OwnerId = Guid.NewGuid() };
        _repo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>()))
             .ReturnsAsync(task);

        var act = () => _sut.GetByIdAsync(task.Id, _owner);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task UpdateAsync_modifies_fields_and_sets_UpdatedAt()
    {
        var task = new TaskItem { Title = "old", OwnerId = _owner, Status = TaskState.Todo };
        _repo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>()))
             .ReturnsAsync(task);

        var result = await _sut.UpdateAsync(task.Id,
            new UpdateTaskRequest("new", null, TaskState.Done, null), _owner);

        result.Title.Should().Be("new");
        result.Status.Should().Be(TaskState.Done);
        task.UpdatedAtUtc.Should().NotBeNull();
        _repo.Verify(r => r.Update(task), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_removes_owned_task()
    {
        var task = new TaskItem { Title = "x", OwnerId = _owner };
        _repo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>()))
             .ReturnsAsync(task);

        await _sut.DeleteAsync(task.Id, _owner);

        _repo.Verify(r => r.Remove(task), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
