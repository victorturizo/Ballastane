using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TaskManager.WebApi.Tests;

internal static class ApiClientExtensions
{
    internal record AuthResult(Guid UserId, string Email, string DisplayName, string Token, DateTime ExpiresAtUtc);

    /// <summary>Registers a fresh user and returns an HttpClient authenticated as them.</summary>
    internal static async Task<HttpClient> AuthenticatedClientAsync(this CustomWebApplicationFactory factory)
    {
        var client = factory.CreateClient();
        var email = $"user_{Guid.NewGuid():N}@test.dev";

        var register = await client.PostAsJsonAsync("/api/auth/register",
            new { email, displayName = "Test User", password = "Password1" });
        register.EnsureSuccessStatusCode();

        var auth = await register.Content.ReadFromJsonAsync<AuthResult>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);
        return client;
    }
}
