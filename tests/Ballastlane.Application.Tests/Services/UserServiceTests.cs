using Ballastlane.Application.DTOs.Users;
using Ballastlane.Application.Interfaces;
using Ballastlane.Application.Services;
using Ballastlane.Application.Validators;
using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Exceptions;
using Ballastlane.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace Ballastlane.Application.Tests.Services;

public class UserServiceTests
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _tokenGenerator = Substitute.For<IJwtTokenGenerator>();
        _sut = new UserService(_userRepository, _passwordHasher, _tokenGenerator, new UserValidator());
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_ShouldCreateUser()
    {
        var request = new CreateUserRequest("test@email.com", "Password1!", "John Doe");
        _passwordHasher.Hash("Password1!").Returns("hashed");
        _userRepository.ExistsByEmailAsync("test@email.com").Returns(false);
        _userRepository.CreateAsync(Arg.Any<User>()).Returns(ci => ci.Arg<User>());

        var result = await _sut.RegisterAsync(request);

        result.Email.Should().Be("test@email.com");
        result.FullName.Should().Be("John Doe");
    }

    [Fact]
    public async Task RegisterAsync_WithDuplicateEmail_ShouldThrowDomainException()
    {
        var request = new CreateUserRequest("test@email.com", "Password1!", "John Doe");
        _userRepository.ExistsByEmailAsync("test@email.com").Returns(true);

        var act = () => _sut.RegisterAsync(request);

        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*already exists*");
    }

    [Fact]
    public async Task RegisterAsync_WithInvalidData_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest("", "", "");

        var act = () => _sut.RegisterAsync(request);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnToken()
    {
        var request = new LoginRequest("test@email.com", "Password1!");
        var user = User.FromDatabase(Guid.NewGuid(), "test@email.com", "hashed", "John Doe", DateTime.UtcNow);
        _userRepository.GetByEmailAsync("test@email.com").Returns(user);
        _passwordHasher.Verify("Password1!", "hashed").Returns(true);
        _tokenGenerator.GenerateToken(user).Returns("jwt-token");
        _tokenGenerator.GetExpiration().Returns(DateTime.UtcNow.AddHours(1));

        var result = await _sut.LoginAsync(request);

        result.Token.Should().Be("jwt-token");
        result.Email.Should().Be("test@email.com");
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ShouldThrowDomainException()
    {
        var request = new LoginRequest("test@email.com", "WrongPass1!");
        var user = User.FromDatabase(Guid.NewGuid(), "test@email.com", "hashed", "John Doe", DateTime.UtcNow);
        _userRepository.GetByEmailAsync("test@email.com").Returns(user);
        _passwordHasher.Verify("WrongPass1!", "hashed").Returns(false);

        var act = () => _sut.LoginAsync(request);

        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*Invalid email or password*");
    }

    [Fact]
    public async Task LoginAsync_WithNonExistentEmail_ShouldThrowDomainException()
    {
        var request = new LoginRequest("unknown@email.com", "Password1!");
        _userRepository.GetByEmailAsync("unknown@email.com").Returns((User?)null);

        var act = () => _sut.LoginAsync(request);

        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*Invalid email or password*");
    }
}
