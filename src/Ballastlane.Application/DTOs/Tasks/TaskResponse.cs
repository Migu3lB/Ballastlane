using Ballastlane.Domain.Enums;

namespace Ballastlane.Application.DTOs.Tasks;

public record TaskResponse(
    Guid Id,
    string Title,
    string Description,
    TaskItemStatus Status,
    DateTime DueDate,
    DateTime CreatedAt,
    DateTime UpdatedAt);
