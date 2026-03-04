using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskItemsController : ControllerBase
    {
        private readonly ITaskItemService _taskItemService;

        public TaskItemsController(ITaskItemService taskItemService)
        {
            _taskItemService = taskItemService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetAll()
        {
            var result = await _taskItemService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItemDto>> GetById(Guid id)
        {
            try
            {
                var result = await _taskItemService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("search/name")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> SearchByName(string title)
        {
            var result = await _taskItemService.SearchByNameAsync(title);
            return Ok(result);
        }

        [HttpGet("filter/project")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> FilterByProject(Guid projectId)
        {
            var result = await _taskItemService.GetByProjectAsync(projectId);
            return Ok(result);
        }

        [HttpGet("filter/assigned")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> FilterByAssignedTo(Guid userId)
        {
            var result = await _taskItemService.GetByAssigneeAsync(userId);
            return Ok(result);
        }

        [HttpGet("filter/status")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> FilterByStatus(string status)
        {
            var result = await _taskItemService.GetByStatusAsync(status);
            return Ok(result);
        }

        [HttpGet("filter/completion")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> FilterByCompletion(bool isCompleted)
        {
            var result = await _taskItemService.GetByCompletionAsync(isCompleted);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TaskItemDto>> Create(CreateTaskItemDto createTaskItemDto)
        {
            var result = await _taskItemService.CreateAsync(createTaskItemDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateTaskItemDto updateTaskItemDto)
        {
            try
            {
                await _taskItemService.UpdateAsync(id, updateTaskItemDto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _taskItemService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
