using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizationSettingsController : ControllerBase
    {
        private readonly IOrganizationSettingService _organizationSettingService;

        public OrganizationSettingsController(IOrganizationSettingService organizationSettingService)
        {
            _organizationSettingService = organizationSettingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrganizationSettingDto>>> GetAll()
        {
            var result = await _organizationSettingService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrganizationSettingDto>> GetById(Guid id)
        {
            try
            {
                var result = await _organizationSettingService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("filter/organization")]
        public async Task<ActionResult<OrganizationSettingDto>> FilterByOrganization(Guid organizationId)
        {
            var result = await _organizationSettingService.GetByOrganizationAsync(organizationId);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<OrganizationSettingDto>> Create(CreateOrganizationSettingDto createOrganizationSettingDto)
        {
            var result = await _organizationSettingService.CreateAsync(createOrganizationSettingDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateOrganizationSettingDto updateOrganizationSettingDto)
        {
            try
            {
                await _organizationSettingService.UpdateAsync(id, updateOrganizationSettingDto);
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
                await _organizationSettingService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
