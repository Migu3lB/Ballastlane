using Ballastlane.Application.DTOs.Tasks;
using Ballastlane.Domain.Entities;

namespace Ballastlane.Application.Validators;

public class TaskValidator
{
    public ValidationResult ValidateCreate(CreateTaskRequest request)
    {
        var errors = new List<string>();

        ValidateTitle(request.Title, errors);
        ValidateDueDate(request.DueDate, errors);

        return new ValidationResult(errors);
    }

    public ValidationResult ValidateUpdate(UpdateTaskRequest request)
    {
        var errors = new List<string>();

        ValidateTitle(request.Title, errors);
        ValidateDueDate(request.DueDate, errors);

        if (!Enum.IsDefined(request.Status))
            errors.Add("Invalid task status.");

        return new ValidationResult(errors);
    }

    private static void ValidateTitle(string title, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(title))
            errors.Add("Title is required.");
        else if (title.Trim().Length > TaskItem.TitleMaxLength)
            errors.Add($"Title cannot exceed {TaskItem.TitleMaxLength} characters.");
    }

    private static void ValidateDueDate(DateTime dueDate, List<string> errors)
    {
        if (dueDate <= DateTime.UtcNow)
            errors.Add("Due date must be in the future.");
    }
}
