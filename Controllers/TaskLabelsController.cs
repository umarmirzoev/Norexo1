using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskLabelsController : ControllerBase
    {
        private readonly ITaskLabelService _taskLabelService;

        public TaskLabelsController(ITaskLabelService taskLabelService)
        {
            _taskLabelService = taskLabelService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskLabelDto>>> GetAll()
        {
            var result = await _taskLabelService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("filter/task")]
        public async Task<ActionResult<IEnumerable<TaskLabelDto>>> FilterByTask(Guid taskItemId)
        {
            var result = await _taskLabelService.GetByTaskAsync(taskItemId);
            return Ok(result);
        }

        [HttpGet("filter/label")]
        public async Task<ActionResult<IEnumerable<TaskLabelDto>>> FilterByLabel(Guid labelId)
        {
            var result = await _taskLabelService.GetByLabelAsync(labelId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TaskLabelDto>> Create(CreateTaskLabelDto createTaskLabelDto)
        {
            var result = await _taskLabelService.CreateAsync(createTaskLabelDto);
            return CreatedAtAction(nameof(FilterByTask), new { taskItemId = result.TaskItemId }, result);
        }

        [HttpDelete("task/{taskItemId}/label/{labelId}")]
        public async Task<IActionResult> Delete(Guid taskItemId, Guid labelId)
        {
            try
            {
                await _taskLabelService.DeleteAsync(taskItemId, labelId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
