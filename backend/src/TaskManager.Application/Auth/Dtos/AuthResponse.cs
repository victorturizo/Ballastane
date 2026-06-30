namespace TaskManager.Application.Auth.Dtos;

public record AuthResponse(
    Guid UserId,
    string Email,
    string DisplayName,
    string Token,
    DateTime ExpiresAtUtc);
