namespace Ballastlane.Application.DTOs.Users;

public record UserResponse(Guid Id, string Email, string FullName, DateTime CreatedAt);
