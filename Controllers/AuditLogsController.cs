using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditLogDto>>> GetAll()
        {
            var result = await _auditLogService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuditLogDto>> GetById(Guid id)
        {
            try
            {
                var result = await _auditLogService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("filter/user")]
        public async Task<ActionResult<IEnumerable<AuditLogDto>>> FilterByUser(Guid userId)
        {
            var result = await _auditLogService.GetByUserAsync(userId);
            return Ok(result);
        }

        [HttpGet("filter/entity")]
        public async Task<ActionResult<IEnumerable<AuditLogDto>>> FilterByEntity(string entity)
        {
            var result = await _auditLogService.GetByEntityAsync(entity);
            return Ok(result);
        }

        [HttpGet("filter/action")]
        public async Task<ActionResult<IEnumerable<AuditLogDto>>> FilterByAction(string action)
        {
            var result = await _auditLogService.GetByActionAsync(action);
            return Ok(result);
        }

        [HttpGet("filter/entityid")]
        public async Task<ActionResult<IEnumerable<AuditLogDto>>> FilterByEntityId(Guid entityId)
        {
            var result = await _auditLogService.GetByEntityIdAsync(entityId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<AuditLogDto>> Create(CreateAuditLogDto createAuditLogDto)
        {
            var result = await _auditLogService.CreateAsync(createAuditLogDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _auditLogService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
