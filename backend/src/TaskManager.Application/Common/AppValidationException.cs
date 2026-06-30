namespace TaskManager.Application.Common;

/// <summary>Thrown when an explicit business rule (not handled by FluentValidation) fails.</summary>
public sealed class AppValidationException(string message) : Exception(message);
