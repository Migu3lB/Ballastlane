using Ballastlane.Domain.Enums;
using Ballastlane.Domain.Exceptions;

namespace Ballastlane.Domain.Entities;

public class TaskItem
{
    public const int TitleMaxLength = 200;

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TaskItemStatus Status { get; private set; }
    public DateTime DueDate { get; private set; }
    public Guid UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private TaskItem() { }

    public static TaskItem Create(string title, string description, DateTime dueDate, Guid userId)
    {
        ValidateTitle(title);
        ValidateDueDate(dueDate);

        return new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Status = TaskItemStatus.Pending,
            DueDate = dueDate,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(string title, string description, TaskItemStatus status, DateTime dueDate)
    {
        ValidateTitle(title);
        ValidateDueDate(dueDate);

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Status = status;
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public static TaskItem FromDatabase(
        Guid id, string title, string description, TaskItemStatus status,
        DateTime dueDate, Guid userId, DateTime createdAt, DateTime updatedAt)
    {
        return new TaskItem
        {
            Id = id,
            Title = title,
            Description = description,
            Status = status,
            DueDate = dueDate,
            UserId = userId,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ValidationException("Title is required.");

        if (title.Trim().Length > TitleMaxLength)
            throw new ValidationException($"Title cannot exceed {TitleMaxLength} characters.");
    }

    private static void ValidateDueDate(DateTime dueDate)
    {
        if (dueDate <= DateTime.UtcNow)
            throw new ValidationException("Due date must be in the future.");
    }
}
