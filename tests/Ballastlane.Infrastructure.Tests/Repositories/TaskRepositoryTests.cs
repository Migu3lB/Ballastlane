using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Enums;
using Ballastlane.Infrastructure.Repositories;
using FluentAssertions;

namespace Ballastlane.Infrastructure.Tests.Repositories;

public class TaskRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly TaskRepository _sut;
    private readonly UserRepository _userRepository;
    private readonly Guid _userId;

    public TaskRepositoryTests(DatabaseFixture fixture)
    {
        _sut = new TaskRepository(fixture.ConnectionFactory);
        _userRepository = new UserRepository(fixture.ConnectionFactory);
        _userId = Guid.NewGuid();

        var user = User.FromDatabase(_userId, $"test-{_userId}@email.com", "hash", "Test User", DateTime.UtcNow);
        _userRepository.CreateAsync(user).GetAwaiter().GetResult();
    }

    [Fact]
    public async Task CreateAsync_ShouldPersistTask()
    {
        var task = TaskItem.Create("Test Task", "Description", DateTime.UtcNow.AddDays(7), _userId);

        var created = await _sut.CreateAsync(task);

        created.Id.Should().Be(task.Id);
        created.Title.Should().Be("Test Task");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnTask()
    {
        var task = TaskItem.Create("Find Me", "Desc", DateTime.UtcNow.AddDays(7), _userId);
        await _sut.CreateAsync(task);

        var found = await _sut.GetByIdAsync(task.Id, _userId);

        found.Should().NotBeNull();
        found!.Title.Should().Be("Find Me");
    }

    [Fact]
    public async Task GetByIdAsync_WithWrongUserId_ShouldReturnNull()
    {
        var task = TaskItem.Create("Private Task", "Desc", DateTime.UtcNow.AddDays(7), _userId);
        await _sut.CreateAsync(task);

        var found = await _sut.GetByIdAsync(task.Id, Guid.NewGuid());

        found.Should().BeNull();
    }

    [Fact]
    public async Task GetAllByUserIdAsync_ShouldReturnOnlyUserTasks()
    {
        var otherUserId = Guid.NewGuid();
        var otherUser = User.FromDatabase(otherUserId, $"other-{otherUserId}@email.com", "hash", "Other", DateTime.UtcNow);
        await _userRepository.CreateAsync(otherUser);

        await _sut.CreateAsync(TaskItem.Create("My Task", "Desc", DateTime.UtcNow.AddDays(7), _userId));
        await _sut.CreateAsync(TaskItem.Create("Other Task", "Desc", DateTime.UtcNow.AddDays(7), otherUserId));

        var tasks = await _sut.GetAllByUserIdAsync(_userId);

        tasks.Should().OnlyContain(t => t.UserId == _userId);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyTask()
    {
        var task = TaskItem.Create("Original", "Desc", DateTime.UtcNow.AddDays(7), _userId);
        await _sut.CreateAsync(task);

        task.Update("Updated", "New Desc", TaskItemStatus.Completed, DateTime.UtcNow.AddDays(14));
        await _sut.UpdateAsync(task);

        var found = await _sut.GetByIdAsync(task.Id, _userId);
        found!.Title.Should().Be("Updated");
        found.Status.Should().Be(TaskItemStatus.Completed);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveTask()
    {
        var task = TaskItem.Create("Delete Me", "Desc", DateTime.UtcNow.AddDays(7), _userId);
        await _sut.CreateAsync(task);

        var deleted = await _sut.DeleteAsync(task.Id, _userId);

        deleted.Should().BeTrue();
        var found = await _sut.GetByIdAsync(task.Id, _userId);
        found.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistentId_ShouldReturnFalse()
    {
        var deleted = await _sut.DeleteAsync(Guid.NewGuid(), _userId);

        deleted.Should().BeFalse();
    }
}
