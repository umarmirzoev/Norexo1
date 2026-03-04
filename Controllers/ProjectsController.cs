using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetAll()
        {
            var result = await _projectService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetById(Guid id)
        {
            try
            {
                var result = await _projectService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("search/name")]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> SearchByName(string name)
        {
            var result = await _projectService.SearchByNameAsync(name);
            return Ok(result);
        }

        [HttpGet("filter/organization")]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> FilterByOrganization(Guid organizationId)
        {
            var result = await _projectService.GetByOrganizationAsync(organizationId);
            return Ok(result);
        }

        [HttpGet("filter/status")]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> FilterByStatus(bool isCompleted)
        {
            var result = await _projectService.GetByCompletionAsync(isCompleted);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ProjectDto>> Create(CreateProjectDto createProjectDto)
        {
            var result = await _projectService.CreateAsync(createProjectDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateProjectDto updateProjectDto)
        {
            try
            {
                await _projectService.UpdateAsync(id, updateProjectDto);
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
                await _projectService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
