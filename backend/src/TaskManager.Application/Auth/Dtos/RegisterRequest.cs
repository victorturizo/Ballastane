namespace TaskManager.Application.Auth.Dtos;

public record RegisterRequest(string Email, string DisplayName, string Password);
