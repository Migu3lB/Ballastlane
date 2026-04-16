using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Exceptions;
using FluentAssertions;

namespace Ballastlane.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldReturnUser()
    {
        var user = User.Create("Test@Email.com", "hashed_password", "John Doe");

        user.Id.Should().NotBeEmpty();
        user.Email.Should().Be("test@email.com");
        user.FullName.Should().Be("John Doe");
        user.PasswordHash.Should().Be("hashed_password");
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void Create_ShouldNormalizeEmailToLowerCase()
    {
        var user = User.Create("UPPER@EMAIL.COM", "hash", "Name");

        user.Email.Should().Be("upper@email.com");
    }

    [Fact]
    public void Create_ShouldTrimEmailAndFullName()
    {
        var user = User.Create("  test@email.com  ", "hash", "  John Doe  ");

        user.Email.Should().Be("test@email.com");
        user.FullName.Should().Be("John Doe");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidEmail_ShouldThrowValidationException(string? email)
    {
        var act = () => User.Create(email!, "hash", "Name");

        act.Should().Throw<ValidationException>()
            .WithMessage("*Email is required*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidFullName_ShouldThrowValidationException(string? fullName)
    {
        var act = () => User.Create("test@email.com", "hash", fullName!);

        act.Should().Throw<ValidationException>()
            .WithMessage("*Full name is required*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidPasswordHash_ShouldThrowValidationException(string? hash)
    {
        var act = () => User.Create("test@email.com", hash!, "Name");

        act.Should().Throw<ValidationException>()
            .WithMessage("*Password hash is required*");
    }

    [Fact]
    public void FromDatabase_ShouldReconstitueAllFields()
    {
        var id = Guid.NewGuid();
        var createdAt = DateTime.UtcNow.AddDays(-10);

        var user = User.FromDatabase(id, "test@email.com", "hash", "Name", createdAt);

        user.Id.Should().Be(id);
        user.Email.Should().Be("test@email.com");
        user.CreatedAt.Should().Be(createdAt);
    }
}
