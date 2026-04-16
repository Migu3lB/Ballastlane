using Ballastlane.Application.DTOs.Users;
using Ballastlane.Application.Interfaces;
using Ballastlane.Application.Validators;
using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Exceptions;
using Ballastlane.Domain.Interfaces;

namespace Ballastlane.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly UserValidator _validator;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        UserValidator validator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _validator = validator;
    }

    public async Task<UserResponse> RegisterAsync(CreateUserRequest request)
    {
        var validation = _validator.ValidateRegistration(request);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        if (await _userRepository.ExistsByEmailAsync(request.Email))
            throw new DomainException("A user with this email already exists.");

        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = User.Create(request.Email, passwordHash, request.FullName);
        var created = await _userRepository.CreateAsync(user);

        return new UserResponse(created.Id, created.Email, created.FullName, created.CreatedAt);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var validation = _validator.ValidateLogin(request);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var user = await _userRepository.GetByEmailAsync(request.Email.ToLowerInvariant())
            ?? throw new DomainException("Invalid email or password.");

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new DomainException("Invalid email or password.");

        var token = _tokenGenerator.GenerateToken(user);
        var expiresAt = _tokenGenerator.GetExpiration();

        return new LoginResponse(token, user.Email, user.FullName, expiresAt);
    }
}
