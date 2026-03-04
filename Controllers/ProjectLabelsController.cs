using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectLabelsController : ControllerBase
    {
        private readonly IProjectLabelService _projectLabelService;

        public ProjectLabelsController(IProjectLabelService projectLabelService)
        {
            _projectLabelService = projectLabelService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectLabelDto>>> GetAll()
        {
            var result = await _projectLabelService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("filter/project")]
        public async Task<ActionResult<IEnumerable<ProjectLabelDto>>> FilterByProject(Guid projectId)
        {
            var result = await _projectLabelService.GetByProjectAsync(projectId);
            return Ok(result);
        }

        [HttpGet("filter/label")]
        public async Task<ActionResult<IEnumerable<ProjectLabelDto>>> FilterByLabel(Guid labelId)
        {
            var result = await _projectLabelService.GetByLabelAsync(labelId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ProjectLabelDto>> Create(CreateProjectLabelDto createProjectLabelDto)
        {
            var result = await _projectLabelService.CreateAsync(createProjectLabelDto);
            return CreatedAtAction(nameof(FilterByProject), new { projectId = result.ProjectId }, result);
        }

        [HttpDelete("project/{projectId}/label/{labelId}")]
        public async Task<IActionResult> Delete(Guid projectId, Guid labelId)
        {
            try
            {
                await _projectLabelService.DeleteAsync(projectId, labelId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
