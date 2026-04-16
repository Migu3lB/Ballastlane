using Ballastlane.Domain.Enums;

namespace Ballastlane.Application.DTOs.Tasks;

public record UpdateTaskRequest(string Title, string Description, TaskItemStatus Status, DateTime DueDate);
