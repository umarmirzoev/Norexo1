using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentAttachmentsController : ControllerBase
    {
        private readonly ICommentAttachmentService _commentAttachmentService;

        public CommentAttachmentsController(ICommentAttachmentService commentAttachmentService)
        {
            _commentAttachmentService = commentAttachmentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommentAttachmentDto>>> GetAll()
        {
            var result = await _commentAttachmentService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CommentAttachmentDto>> GetById(Guid id)
        {
            try
            {
                var result = await _commentAttachmentService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("filter/comment")]
        public async Task<ActionResult<IEnumerable<CommentAttachmentDto>>> FilterByComment(Guid commentId)
        {
            var result = await _commentAttachmentService.GetByCommentAsync(commentId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CommentAttachmentDto>> Create(CreateCommentAttachmentDto createCommentAttachmentDto)
        {
            var result = await _commentAttachmentService.CreateAsync(createCommentAttachmentDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateCommentAttachmentDto updateCommentAttachmentDto)
        {
            try
            {
                await _commentAttachmentService.UpdateAsync(id, updateCommentAttachmentDto);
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
                await _commentAttachmentService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
