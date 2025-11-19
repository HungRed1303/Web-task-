using TaskApi.DTOs;

namespace TaskApi.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync();
        Task<TaskResponseDto?> GetTaskByIdAsync(int id);
        Task<TaskResponseDto> CreateTaskAsync(TaskCreateDto dto);
        Task<TaskResponseDto?> UpdateTaskAsync(int id, TaskUpdateDto dto);
        Task<bool> DeleteTaskAsync(int id);
        Task<IEnumerable<TaskResponseDto>> GetTasksByStatusAsync(string status);
    }
}