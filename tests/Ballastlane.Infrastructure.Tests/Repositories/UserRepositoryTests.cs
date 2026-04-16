using Ballastlane.Domain.Entities;
using Ballastlane.Infrastructure.Repositories;
using FluentAssertions;

namespace Ballastlane.Infrastructure.Tests.Repositories;

public class UserRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly UserRepository _sut;

    public UserRepositoryTests(DatabaseFixture fixture)
    {
        _sut = new UserRepository(fixture.ConnectionFactory);
    }

    [Fact]
    public async Task CreateAsync_ShouldPersistUser()
    {
        var user = User.Create($"create-{Guid.NewGuid()}@email.com", "hashed_pass", "John Doe");

        var created = await _sut.CreateAsync(user);

        created.Id.Should().Be(user.Id);
        created.FullName.Should().Be("John Doe");
    }

    [Fact]
    public async Task GetByEmailAsync_ShouldReturnUser()
    {
        var email = $"find-{Guid.NewGuid()}@email.com";
        var user = User.Create(email, "hashed_pass", "Jane Doe");
        await _sut.CreateAsync(user);

        var found = await _sut.GetByEmailAsync(email);

        found.Should().NotBeNull();
        found!.FullName.Should().Be("Jane Doe");
    }

    [Fact]
    public async Task GetByEmailAsync_WithNonExistentEmail_ShouldReturnNull()
    {
        var found = await _sut.GetByEmailAsync("nonexistent@email.com");

        found.Should().BeNull();
    }

    [Fact]
    public async Task ExistsByEmailAsync_ShouldReturnTrueForExistingUser()
    {
        var email = $"exists-{Guid.NewGuid()}@email.com";
        var user = User.Create(email, "hashed_pass", "Existing User");
        await _sut.CreateAsync(user);

        var exists = await _sut.ExistsByEmailAsync(email);

        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsByEmailAsync_ShouldReturnFalseForNonExistingUser()
    {
        var exists = await _sut.ExistsByEmailAsync($"nope-{Guid.NewGuid()}@email.com");

        exists.Should().BeFalse();
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnUser()
    {
        var user = User.Create($"byid-{Guid.NewGuid()}@email.com", "hash", "By Id User");
        await _sut.CreateAsync(user);

        var found = await _sut.GetByIdAsync(user.Id);

        found.Should().NotBeNull();
        found!.Id.Should().Be(user.Id);
    }
}
