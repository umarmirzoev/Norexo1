using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskTagsController : ControllerBase
    {
        private readonly ITaskTagService _taskTagService;

        public TaskTagsController(ITaskTagService taskTagService)
        {
            _taskTagService = taskTagService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskTagDto>>> GetAll()
        {
            var result = await _taskTagService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("filter/task")]
        public async Task<ActionResult<IEnumerable<TaskTagDto>>> FilterByTask(Guid taskItemId)
        {
            var result = await _taskTagService.GetByTaskAsync(taskItemId);
            return Ok(result);
        }

        [HttpGet("filter/tag")]
        public async Task<ActionResult<IEnumerable<TaskTagDto>>> FilterByTag(Guid tagId)
        {
            var result = await _taskTagService.GetByTagAsync(tagId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TaskTagDto>> Create(CreateTaskTagDto createTaskTagDto)
        {
            var result = await _taskTagService.CreateAsync(createTaskTagDto);
            return CreatedAtAction(nameof(FilterByTask), new { taskItemId = result.TaskItemId }, result);
        }

        [HttpDelete("task/{taskItemId}/tag/{tagId}")]
        public async Task<IActionResult> Delete(Guid taskItemId, Guid tagId)
        {
            try
            {
                await _taskTagService.DeleteAsync(taskItemId, tagId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
