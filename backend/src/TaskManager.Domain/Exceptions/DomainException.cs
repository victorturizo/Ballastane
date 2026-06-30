namespace TaskManager.Domain.Exceptions;

/// <summary>Base class for predictable, business-rule violations.</summary>
public abstract class DomainException(string message) : Exception(message);
