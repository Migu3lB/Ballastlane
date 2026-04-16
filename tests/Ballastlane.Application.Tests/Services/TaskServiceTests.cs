using Ballastlane.Application.DTOs.Tasks;
using Ballastlane.Application.Services;
using Ballastlane.Application.Validators;
using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Enums;
using Ballastlane.Domain.Exceptions;
using Ballastlane.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace Ballastlane.Application.Tests.Services;

public class TaskServiceTests
{
    private readonly ITaskRepository _taskRepository;
    private readonly TaskService _sut;
    private readonly Guid _userId = Guid.NewGuid();
    private readonly DateTime _futureDate = DateTime.UtcNow.AddDays(7);

    public TaskServiceTests()
    {
        _taskRepository = Substitute.For<ITaskRepository>();
        _sut = new TaskService(_taskRepository, new TaskValidator());
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedResponses()
    {
        var tasks = new[]
        {
            TaskItem.FromDatabase(Guid.NewGuid(), "Task 1", "Desc", TaskItemStatus.Pending,
                _futureDate, _userId, DateTime.UtcNow, DateTime.UtcNow)
        };
        _taskRepository.GetAllByUserIdAsync(_userId).Returns(tasks);

        var result = await _sut.GetAllAsync(_userId);

        result.Should().HaveCount(1);
        result.First().Title.Should().Be("Task 1");
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ShouldThrowNotFoundException()
    {
        var id = Guid.NewGuid();
        _taskRepository.GetByIdAsync(id, _userId).Returns((TaskItem?)null);

        var act = () => _sut.GetByIdAsync(id, _userId);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCallRepository()
    {
        var request = new CreateTaskRequest("New Task", "Desc", _futureDate);
        _taskRepository.CreateAsync(Arg.Any<TaskItem>())
            .Returns(ci => ci.Arg<TaskItem>());

        var result = await _sut.CreateAsync(request, _userId);

        result.Title.Should().Be("New Task");
        await _taskRepository.Received(1).CreateAsync(Arg.Any<TaskItem>());
    }

    [Fact]
    public async Task CreateAsync_WithInvalidData_ShouldThrowValidationException()
    {
        var request = new CreateTaskRequest("", "Desc", _futureDate);

        var act = () => _sut.CreateAsync(request, _userId);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task UpdateAsync_WhenNotFound_ShouldThrowNotFoundException()
    {
        var id = Guid.NewGuid();
        _taskRepository.GetByIdAsync(id, _userId).Returns((TaskItem?)null);
        var request = new UpdateTaskRequest("Title", "Desc", TaskItemStatus.InProgress, _futureDate);

        var act = () => _sut.UpdateAsync(id, request, _userId);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldUpdateAndReturn()
    {
        var id = Guid.NewGuid();
        var existing = TaskItem.FromDatabase(id, "Old", "Desc", TaskItemStatus.Pending,
            _futureDate, _userId, DateTime.UtcNow, DateTime.UtcNow);
        _taskRepository.GetByIdAsync(id, _userId).Returns(existing);
        _taskRepository.UpdateAsync(Arg.Any<TaskItem>()).Returns(ci => ci.Arg<TaskItem>());

        var request = new UpdateTaskRequest("Updated", "New Desc", TaskItemStatus.InProgress, _futureDate);
        var result = await _sut.UpdateAsync(id, request, _userId);

        result.Title.Should().Be("Updated");
        result.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public async Task DeleteAsync_WhenNotFound_ShouldThrowNotFoundException()
    {
        var id = Guid.NewGuid();
        _taskRepository.GetByIdAsync(id, _userId).Returns((TaskItem?)null);

        var act = () => _sut.DeleteAsync(id, _userId);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
