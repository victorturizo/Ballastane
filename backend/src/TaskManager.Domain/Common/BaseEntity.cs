namespace TaskManager.Domain.Common;

/// <summary>
/// Base type for persisted aggregates. Keeps audit fields in one place so every
/// entity is consistent and the infrastructure layer can update them centrally.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
