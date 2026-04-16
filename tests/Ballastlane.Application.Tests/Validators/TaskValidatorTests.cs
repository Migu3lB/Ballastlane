using Ballastlane.Application.DTOs.Tasks;
using Ballastlane.Application.Validators;
using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Enums;
using FluentAssertions;

namespace Ballastlane.Application.Tests.Validators;

public class TaskValidatorTests
{
    private readonly TaskValidator _validator = new();
    private readonly DateTime _futureDate = DateTime.UtcNow.AddDays(7);

    [Fact]
    public void ValidateCreate_WithValidData_ShouldBeValid()
    {
        var request = new CreateTaskRequest("Title", "Description", _futureDate);

        var result = _validator.ValidateCreate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ValidateCreate_WithEmptyTitle_ShouldReturnError()
    {
        var request = new CreateTaskRequest("", "Description", _futureDate);

        var result = _validator.ValidateCreate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Title is required.");
    }

    [Fact]
    public void ValidateCreate_WithTitleExceedingMax_ShouldReturnError()
    {
        var longTitle = new string('A', TaskItem.TitleMaxLength + 1);
        var request = new CreateTaskRequest(longTitle, "Description", _futureDate);

        var result = _validator.ValidateCreate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("cannot exceed"));
    }

    [Fact]
    public void ValidateCreate_WithPastDueDate_ShouldReturnError()
    {
        var request = new CreateTaskRequest("Title", "Description", DateTime.UtcNow.AddDays(-1));

        var result = _validator.ValidateCreate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Due date must be in the future.");
    }

    [Fact]
    public void ValidateUpdate_WithInvalidStatus_ShouldReturnError()
    {
        var request = new UpdateTaskRequest("Title", "Desc", (TaskItemStatus)99, _futureDate);

        var result = _validator.ValidateUpdate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Invalid task status.");
    }
}
