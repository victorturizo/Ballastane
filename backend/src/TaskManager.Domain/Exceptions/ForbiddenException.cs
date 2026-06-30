namespace TaskManager.Domain.Exceptions;

/// <summary>Raised when a user tries to act on a resource they do not own.</summary>
public sealed class ForbiddenException(string message) : DomainException(message);
