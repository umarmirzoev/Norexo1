using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActivityLogsController : ControllerBase
    {
        private readonly IActivityLogService _activityLogService;

        public ActivityLogsController(IActivityLogService activityLogService)
        {
            _activityLogService = activityLogService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActivityLogDto>>> GetAll()
        {
            var result = await _activityLogService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ActivityLogDto>> GetById(Guid id)
        {
            try
            {
                var result = await _activityLogService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("filter/user")]
        public async Task<ActionResult<IEnumerable<ActivityLogDto>>> FilterByUser(Guid userId)
        {
            var result = await _activityLogService.GetByUserAsync(userId);
            return Ok(result);
        }

        [HttpGet("filter/entity")]
        public async Task<ActionResult<IEnumerable<ActivityLogDto>>> FilterByEntity(string entityName)
        {
            var result = await _activityLogService.GetByEntityAsync(entityName);
            return Ok(result);
        }

        [HttpGet("filter/action")]
        public async Task<ActionResult<IEnumerable<ActivityLogDto>>> FilterByAction(string action)
        {
            var result = await _activityLogService.GetByActionAsync(action);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ActivityLogDto>> Create(CreateActivityLogDto createActivityLogDto)
        {
            var result = await _activityLogService.CreateAsync(createActivityLogDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _activityLogService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
