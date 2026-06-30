namespace TaskManager.Domain.Exceptions;

public sealed class NotFoundException(string resource, object key)
    : DomainException($"{resource} with id '{key}' was not found.");
