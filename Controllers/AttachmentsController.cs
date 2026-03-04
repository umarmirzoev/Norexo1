using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentsController : ControllerBase
    {
        private readonly IAttachmentService _attachmentService;

        public AttachmentsController(IAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttachmentDto>>> GetAll()
        {
            var result = await _attachmentService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AttachmentDto>> GetById(Guid id)
        {
            try
            {
                var result = await _attachmentService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("filter/task")]
        public async Task<ActionResult<IEnumerable<AttachmentDto>>> FilterByTask(Guid taskItemId)
        {
            var result = await _attachmentService.GetByTaskAsync(taskItemId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<AttachmentDto>> Create(CreateAttachmentDto createAttachmentDto)
        {
            var result = await _attachmentService.CreateAsync(createAttachmentDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateAttachmentDto updateAttachmentDto)
        {
            try
            {
                await _attachmentService.UpdateAsync(id, updateAttachmentDto);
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
                await _attachmentService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
