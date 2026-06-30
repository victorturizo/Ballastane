namespace TaskManager.Application.Common.Interfaces;

/// <summary>Commits the changes tracked by the repositories in a single transaction.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
