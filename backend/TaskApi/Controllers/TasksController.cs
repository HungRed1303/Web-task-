using Microsoft.AspNetCore.Mvc;
using TaskApi.DTOs;
using TaskApi.Services;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// Lấy danh sách tất cả tasks hoặc lọc theo trạng thái
        /// </summary>
        /// <param name="status">Trạng thái: "Đang làm" hoặc "Hoàn thành"</param>
        /// <returns>Danh sách tasks</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TaskResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasks([FromQuery] string? status)
        {
            if (!string.IsNullOrEmpty(status))
            {
                var filteredTasks = await _taskService.GetTasksByStatusAsync(status);
                return Ok(filteredTasks);
            }

            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }

        /// <summary>
        /// Lấy thông tin chi tiết một task
        /// </summary>
        /// <param name="id">ID của task</param>
        /// <returns>Thông tin task</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskResponseDto>> GetTask(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound(new { message = $"Không tìm thấy task với ID {id}" });
            }
            return Ok(task);
        }

        /// <summary>
        /// Tạo task mới
        /// </summary>
        /// <param name="dto">Thông tin task cần tạo</param>
        /// <returns>Task vừa được tạo</returns>
        [HttpPost]
        [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TaskResponseDto>> CreateTask([FromBody] TaskCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdTask = await _taskService.CreateTaskAsync(dto);
            return CreatedAtAction(nameof(GetTask), new { id = createdTask.Id }, createdTask);
        }

        /// <summary>
        /// Cập nhật thông tin task
        /// </summary>
        /// <param name="id">ID của task cần cập nhật</param>
        /// <param name="dto">Thông tin mới của task</param>
        /// <returns>Task sau khi cập nhật</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskResponseDto>> UpdateTask(int id, [FromBody] TaskUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedTask = await _taskService.UpdateTaskAsync(id, dto);
            if (updatedTask == null)
            {
                return NotFound(new { message = $"Không tìm thấy task với ID {id}" });
            }
            return Ok(updatedTask);
        }

        /// <summary>
        /// Xóa task
        /// </summary>
        /// <param name="id">ID của task cần xóa</param>
        /// <returns>NoContent nếu thành công</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteTask(int id)
        {
            var result = await _taskService.DeleteTaskAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Không tìm thấy task với ID {id}" });
            }
            return NoContent();
        }
    }
}