namespace TaskManager.Application.Common.Interfaces;

/// <summary>Abstraction over the authenticated request principal.</summary>
public interface ICurrentUser
{
    Guid? Id { get; }
    bool IsAuthenticated { get; }
}
