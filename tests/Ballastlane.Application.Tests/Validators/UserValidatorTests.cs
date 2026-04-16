using Ballastlane.Application.DTOs.Users;
using Ballastlane.Application.Validators;
using FluentAssertions;

namespace Ballastlane.Application.Tests.Validators;

public class UserValidatorTests
{
    private readonly UserValidator _validator = new();

    [Fact]
    public void ValidateRegistration_WithValidData_ShouldBeValid()
    {
        var request = new CreateUserRequest("test@email.com", "Password1!", "John Doe");

        var result = _validator.ValidateRegistration(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ValidateRegistration_WithInvalidEmail_ShouldReturnError()
    {
        var request = new CreateUserRequest("not-an-email", "Password1!", "John Doe");

        var result = _validator.ValidateRegistration(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Invalid email format.");
    }

    [Fact]
    public void ValidateRegistration_WithShortPassword_ShouldReturnError()
    {
        var request = new CreateUserRequest("test@email.com", "Pa1!", "John Doe");

        var result = _validator.ValidateRegistration(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("at least 8 characters"));
    }

    [Fact]
    public void ValidateRegistration_WithPasswordMissingUppercase_ShouldReturnError()
    {
        var request = new CreateUserRequest("test@email.com", "password1!", "John Doe");

        var result = _validator.ValidateRegistration(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("uppercase"));
    }

    [Fact]
    public void ValidateRegistration_WithPasswordMissingDigit_ShouldReturnError()
    {
        var request = new CreateUserRequest("test@email.com", "Password!", "John Doe");

        var result = _validator.ValidateRegistration(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("digit"));
    }

    [Fact]
    public void ValidateRegistration_WithPasswordMissingSpecialChar_ShouldReturnError()
    {
        var request = new CreateUserRequest("test@email.com", "Password1", "John Doe");

        var result = _validator.ValidateRegistration(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("special character"));
    }

    [Fact]
    public void ValidateLogin_WithEmptyFields_ShouldReturnErrors()
    {
        var request = new LoginRequest("", "");

        var result = _validator.ValidateLogin(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(2);
    }
}
