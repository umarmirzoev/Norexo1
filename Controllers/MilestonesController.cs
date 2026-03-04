using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MilestonesController : ControllerBase
    {
        private readonly IMilestoneService _milestoneService;

        public MilestonesController(IMilestoneService milestoneService)
        {
            _milestoneService = milestoneService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MilestoneDto>>> GetAll()
        {
            var result = await _milestoneService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MilestoneDto>> GetById(Guid id)
        {
            try
            {
                var result = await _milestoneService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("search/name")]
        public async Task<ActionResult<IEnumerable<MilestoneDto>>> SearchByName(string name)
        {
            var result = await _milestoneService.SearchByNameAsync(name);
            return Ok(result);
        }

        [HttpGet("filter/project")]
        public async Task<ActionResult<IEnumerable<MilestoneDto>>> FilterByProject(Guid projectId)
        {
            var result = await _milestoneService.GetByProjectAsync(projectId);
            return Ok(result);
        }

        [HttpGet("filter/completion")]
        public async Task<ActionResult<IEnumerable<MilestoneDto>>> FilterByCompletion(bool isCompleted)
        {
            var result = await _milestoneService.GetByCompletionAsync(isCompleted);
            return Ok(result);
        }

        [HttpGet("filter/duedate")]
        public async Task<ActionResult<IEnumerable<MilestoneDto>>> FilterByDueDate(DateTime dueDate)
        {
            var result = await _milestoneService.GetByDueDateAsync(dueDate);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<MilestoneDto>> Create(CreateMilestoneDto createMilestoneDto)
        {
            var result = await _milestoneService.CreateAsync(createMilestoneDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateMilestoneDto updateMilestoneDto)
        {
            try
            {
                await _milestoneService.UpdateAsync(id, updateMilestoneDto);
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
                await _milestoneService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
