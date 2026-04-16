using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Enums;
using Ballastlane.Domain.Exceptions;
using FluentAssertions;

namespace Ballastlane.Domain.Tests.Entities;

public class TaskItemTests
{
    private readonly DateTime _futureDate = DateTime.UtcNow.AddDays(7);
    private readonly Guid _userId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldReturnTaskItem()
    {
        var task = TaskItem.Create("Test Task", "Description", _futureDate, _userId);

        task.Id.Should().NotBeEmpty();
        task.Title.Should().Be("Test Task");
        task.Description.Should().Be("Description");
        task.Status.Should().Be(TaskItemStatus.Pending);
        task.DueDate.Should().Be(_futureDate);
        task.UserId.Should().Be(_userId);
        task.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidTitle_ShouldThrowValidationException(string? title)
    {
        var act = () => TaskItem.Create(title!, "Description", _futureDate, _userId);

        act.Should().Throw<ValidationException>()
            .WithMessage("*Title is required*");
    }

    [Fact]
    public void Create_WithTitleExceedingMaxLength_ShouldThrowValidationException()
    {
        var longTitle = new string('A', TaskItem.TitleMaxLength + 1);

        var act = () => TaskItem.Create(longTitle, "Description", _futureDate, _userId);

        act.Should().Throw<ValidationException>()
            .WithMessage("*cannot exceed*");
    }

    [Fact]
    public void Create_WithPastDueDate_ShouldThrowValidationException()
    {
        var pastDate = DateTime.UtcNow.AddDays(-1);

        var act = () => TaskItem.Create("Test", "Description", pastDate, _userId);

        act.Should().Throw<ValidationException>()
            .WithMessage("*Due date must be in the future*");
    }

    [Fact]
    public void Create_WithNullDescription_ShouldDefaultToEmpty()
    {
        var task = TaskItem.Create("Test", null!, _futureDate, _userId);

        task.Description.Should().BeEmpty();
    }

    [Fact]
    public void Create_ShouldTrimTitleAndDescription()
    {
        var task = TaskItem.Create("  Test  ", "  Desc  ", _futureDate, _userId);

        task.Title.Should().Be("Test");
        task.Description.Should().Be("Desc");
    }

    [Fact]
    public void Update_WithValidData_ShouldModifyFields()
    {
        var task = TaskItem.Create("Original", "Desc", _futureDate, _userId);
        var newDate = DateTime.UtcNow.AddDays(14);

        task.Update("Updated", "New Desc", TaskItemStatus.InProgress, newDate);

        task.Title.Should().Be("Updated");
        task.Description.Should().Be("New Desc");
        task.Status.Should().Be(TaskItemStatus.InProgress);
        task.DueDate.Should().Be(newDate);
    }

    [Fact]
    public void Update_ShouldRefreshUpdatedAt()
    {
        var task = TaskItem.Create("Test", "Desc", _futureDate, _userId);
        var originalUpdatedAt = task.UpdatedAt;

        System.Threading.Thread.Sleep(10);
        task.Update("Updated", "Desc", TaskItemStatus.Completed, _futureDate);

        task.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Fact]
    public void FromDatabase_ShouldReconstitueWithoutValidation()
    {
        var pastDate = DateTime.UtcNow.AddDays(-30);
        var id = Guid.NewGuid();

        var task = TaskItem.FromDatabase(
            id, "Title", "Desc", TaskItemStatus.Completed,
            pastDate, _userId, DateTime.UtcNow, DateTime.UtcNow);

        task.Id.Should().Be(id);
        task.DueDate.Should().Be(pastDate);
        task.Status.Should().Be(TaskItemStatus.Completed);
    }
}
