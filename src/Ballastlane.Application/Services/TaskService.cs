using Ballastlane.Application.DTOs.Tasks;
using Ballastlane.Application.Interfaces;
using Ballastlane.Application.Validators;
using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Exceptions;
using Ballastlane.Domain.Interfaces;

namespace Ballastlane.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly TaskValidator _validator;

    public TaskService(ITaskRepository taskRepository, TaskValidator validator)
    {
        _taskRepository = taskRepository;
        _validator = validator;
    }

    public async Task<IEnumerable<TaskResponse>> GetAllAsync(Guid userId)
    {
        var tasks = await _taskRepository.GetAllByUserIdAsync(userId);
        return tasks.Select(MapToResponse);
    }

    public async Task<TaskResponse> GetByIdAsync(Guid id, Guid userId)
    {
        var task = await _taskRepository.GetByIdAsync(id, userId)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        return MapToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request, Guid userId)
    {
        var validation = _validator.ValidateCreate(request);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var task = TaskItem.Create(request.Title, request.Description, request.DueDate, userId);
        var created = await _taskRepository.CreateAsync(task);

        return MapToResponse(created);
    }

    public async Task<TaskResponse> UpdateAsync(Guid id, UpdateTaskRequest request, Guid userId)
    {
        var validation = _validator.ValidateUpdate(request);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var task = await _taskRepository.GetByIdAsync(id, userId)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        task.Update(request.Title, request.Description, request.Status, request.DueDate);
        var updated = await _taskRepository.UpdateAsync(task);

        return MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var exists = await _taskRepository.GetByIdAsync(id, userId)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        return await _taskRepository.DeleteAsync(id, userId);
    }

    private static TaskResponse MapToResponse(TaskItem task) =>
        new(task.Id, task.Title, task.Description, task.Status,
            task.DueDate, task.CreatedAt, task.UpdatedAt);
}
