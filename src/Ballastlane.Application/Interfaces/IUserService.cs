using Ballastlane.Application.DTOs.Users;

namespace Ballastlane.Application.Interfaces;

public interface IUserService
{
    Task<UserResponse> RegisterAsync(CreateUserRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
