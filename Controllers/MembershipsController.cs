using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembershipsController : ControllerBase
    {
        private readonly IMembershipService _membershipService;

        public MembershipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MembershipDto>>> GetAll()
        {
            var result = await _membershipService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MembershipDto>> GetById(Guid id)
        {
            try
            {
                var result = await _membershipService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("filter/user")]
        public async Task<ActionResult<IEnumerable<MembershipDto>>> FilterByUser(Guid userId)
        {
            var result = await _membershipService.GetByUserAsync(userId);
            return Ok(result);
        }

        [HttpGet("filter/organization")]
        public async Task<ActionResult<IEnumerable<MembershipDto>>> FilterByOrganization(Guid organizationId)
        {
            var result = await _membershipService.GetByOrganizationAsync(organizationId);
            return Ok(result);
        }

        [HttpGet("filter/role")]
        public async Task<ActionResult<IEnumerable<MembershipDto>>> FilterByRole(string role)
        {
            var result = await _membershipService.GetByRoleAsync(role);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<MembershipDto>> Create(CreateMembershipDto createMembershipDto)
        {
            var result = await _membershipService.CreateAsync(createMembershipDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateMembershipDto updateMembershipDto)
        {
            try
            {
                await _membershipService.UpdateAsync(id, updateMembershipDto);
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
                await _membershipService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
