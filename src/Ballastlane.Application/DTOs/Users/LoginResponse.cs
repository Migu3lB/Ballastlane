namespace Ballastlane.Application.DTOs.Users;

public record LoginResponse(string Token, string Email, string FullName, DateTime ExpiresAt);
