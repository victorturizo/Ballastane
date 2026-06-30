using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace TaskManager.WebApi.Tests;

public class AuthEndpointsTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task Public_endpoint_is_reachable_without_a_token()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync("/api/auth/public");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Tasks_endpoint_requires_authentication()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync("/api/tasks");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_returns_a_token_and_me_succeeds()
    {
        var client = await factory.AuthenticatedClientAsync();
        var me = await client.GetAsync("/api/auth/me");
        me.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Register_with_weak_password_returns_400()
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { email = "weak@test.dev", displayName = "X", password = "weak" });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_with_seeded_demo_account_succeeds()
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "demo@taskmanager.dev", password = "Demo1234!" });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
