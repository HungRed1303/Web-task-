using AutoMapper;
using TaskApi.DTOs;
using TaskApi.Models;
using TaskApi.Repositories;

namespace TaskApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync()
        {
            var tasks = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
        }

        public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            return task == null ? null : _mapper.Map<TaskResponseDto>(task);
        }

        public async Task<TaskResponseDto> CreateTaskAsync(TaskCreateDto dto)
        {
            var task = _mapper.Map<TaskItem>(dto);
            var createdTask = await _repository.CreateAsync(task);
            return _mapper.Map<TaskResponseDto>(createdTask);
        }

        public async Task<TaskResponseDto?> UpdateTaskAsync(int id, TaskUpdateDto dto)
        {
            var existingTask = await _repository.GetByIdAsync(id);
            if (existingTask == null) return null;

            _mapper.Map(dto, existingTask);
            var updatedTask = await _repository.UpdateAsync(id, existingTask);
            return updatedTask == null ? null : _mapper.Map<TaskResponseDto>(updatedTask);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TaskResponseDto>> GetTasksByStatusAsync(string status)
        {
            var tasks = await _repository.GetByStatusAsync(status);
            return _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
        }
    }
}