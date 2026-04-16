using Ballastlane.Application.DTOs.Tasks;

namespace Ballastlane.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskResponse>> GetAllAsync(Guid userId);
    Task<TaskResponse> GetByIdAsync(Guid id, Guid userId);
    Task<TaskResponse> CreateAsync(CreateTaskRequest request, Guid userId);
    Task<TaskResponse> UpdateAsync(Guid id, UpdateTaskRequest request, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
}
