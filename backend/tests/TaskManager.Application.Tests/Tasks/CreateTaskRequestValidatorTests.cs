using FluentAssertions;
using TaskManager.Application.Tasks.Dtos;
using TaskManager.Application.Tasks.Validators;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Tests.Tasks;

public class CreateTaskRequestValidatorTests
{
    private readonly CreateTaskRequestValidator _validator = new();

    [Fact]
    public void Fails_when_title_is_empty()
    {
        var result = _validator.Validate(new CreateTaskRequest("", null, TaskState.Todo, null));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateTaskRequest.Title));
    }

    [Fact]
    public void Fails_when_due_date_is_in_the_past()
    {
        var result = _validator.Validate(
            new CreateTaskRequest("Title", null, TaskState.Todo, DateTime.UtcNow.AddDays(-2)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Passes_for_a_valid_request()
    {
        var result = _validator.Validate(
            new CreateTaskRequest("Title", "desc", TaskState.InProgress, DateTime.UtcNow.AddDays(1)));
        result.IsValid.Should().BeTrue();
    }
}
