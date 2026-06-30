using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace TaskManager.WebApi.Tests;

public class TasksCrudTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private record TaskResponse(Guid Id, string Title, string? Description, int Status, DateTime? DueDateUtc);

    [Fact]
    public async Task Full_crud_lifecycle_for_an_authenticated_user()
    {
        var client = await factory.AuthenticatedClientAsync();

        // CREATE
        var create = await client.PostAsJsonAsync("/api/tasks",
            new { title = "Integration task", description = "created in test", status = 0, dueDateUtc = (DateTime?)null });
        create.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await create.Content.ReadFromJsonAsync<TaskResponse>();
        created!.Title.Should().Be("Integration task");

        // READ (list)
        var list = await client.GetFromJsonAsync<List<TaskResponse>>("/api/tasks");
        list.Should().ContainSingle(t => t.Id == created.Id);

        // READ (by id)
        var getById = await client.GetAsync($"/api/tasks/{created.Id}");
        getById.StatusCode.Should().Be(HttpStatusCode.OK);

        // UPDATE
        var update = await client.PutAsJsonAsync($"/api/tasks/{created.Id}",
            new { title = "Updated title", description = (string?)null, status = 2, dueDateUtc = (DateTime?)null });
        update.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await update.Content.ReadFromJsonAsync<TaskResponse>();
        updated!.Title.Should().Be("Updated title");
        updated.Status.Should().Be(2);

        // DELETE
        var delete = await client.DeleteAsync($"/api/tasks/{created.Id}");
        delete.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // CONFIRM GONE
        var afterDelete = await client.GetAsync($"/api/tasks/{created.Id}");
        afterDelete.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Creating_a_task_with_empty_title_returns_400()
    {
        var client = await factory.AuthenticatedClientAsync();
        var response = await client.PostAsJsonAsync("/api/tasks",
            new { title = "", description = "x", status = 0, dueDateUtc = (DateTime?)null });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task A_user_cannot_read_another_users_task()
    {
        var alice = await factory.AuthenticatedClientAsync();
        var create = await alice.PostAsJsonAsync("/api/tasks",
            new { title = "Alice task", description = (string?)null, status = 0, dueDateUtc = (DateTime?)null });
        var task = await create.Content.ReadFromJsonAsync<TaskResponse>();

        var bob = await factory.AuthenticatedClientAsync();
        var response = await bob.GetAsync($"/api/tasks/{task!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
