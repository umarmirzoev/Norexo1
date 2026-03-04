using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizationsController : ControllerBase
    {
        private readonly IOrganizationService _organizationService;

        public OrganizationsController(IOrganizationService organizationService)
        {
            _organizationService = organizationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrganizationDto>>> GetAll()
        {
            var result = await _organizationService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrganizationDto>> GetById(Guid id)
        {
            try
            {
                var result = await _organizationService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("search/name")]
        public async Task<ActionResult<IEnumerable<OrganizationDto>>> SearchByName(string name)
        {
            var result = await _organizationService.SearchByNameAsync(name);
            return Ok(result);
        }

        [HttpGet("filter/owner")]
        public async Task<ActionResult<IEnumerable<OrganizationDto>>> FilterByOwner(Guid ownerId)
        {
            var result = await _organizationService.GetByOwnerAsync(ownerId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<OrganizationDto>> Create(CreateOrganizationDto createOrganizationDto)
        {
            var result = await _organizationService.CreateAsync(createOrganizationDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateOrganizationDto updateOrganizationDto)
        {
            try
            {
                await _organizationService.UpdateAsync(id, updateOrganizationDto);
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
                await _organizationService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
