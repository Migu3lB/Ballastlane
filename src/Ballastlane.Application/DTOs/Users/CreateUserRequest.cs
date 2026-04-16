namespace Ballastlane.Application.DTOs.Users;

public record CreateUserRequest(string Email, string Password, string FullName);
