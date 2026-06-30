using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Infrastructure.Persistence.Seed;

/// <summary>
/// Creates the database (if missing) and seeds a demo account + sample tasks so the
/// app is usable immediately. Idempotent: safe to run on every startup.
/// </summary>
public static class DbSeeder
{
    public const string DemoEmail = "demo@taskmanager.dev";
    public const string DemoPassword = "Demo1234!";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await db.Database.EnsureCreatedAsync(ct);

        if (await db.Users.AnyAsync(ct))
            return;

        var demo = new User
        {
            Email = DemoEmail,
            DisplayName = "Demo User",
            PasswordHash = hasher.Hash(DemoPassword)
        };

        demo.Tasks.Add(new TaskItem
        {
            Title = "Set up the development environment",
            Description = "Install .NET 8 SDK and Node 20+, then run the seed.",
            Status = TaskState.Done,
            DueDateUtc = DateTime.UtcNow.AddDays(-1)
        });
        demo.Tasks.Add(new TaskItem
        {
            Title = "Review the Clean Architecture layering",
            Description = "Confirm Application has no dependency on Infrastructure.",
            Status = TaskState.InProgress,
            DueDateUtc = DateTime.UtcNow.AddDays(2)
        });
        demo.Tasks.Add(new TaskItem
        {
            Title = "Prepare the presentation",
            Description = "Walk through the user story and the architecture decisions.",
            Status = TaskState.Todo,
            DueDateUtc = DateTime.UtcNow.AddDays(5)
        });

        await db.Users.AddAsync(demo, ct);
        await db.SaveChangesAsync(ct);
    }
}
