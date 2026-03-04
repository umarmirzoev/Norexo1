using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetAll()
        {
            var result = await _commentService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CommentDto>> GetById(Guid id)
        {
            try
            {
                var result = await _commentService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("filter/task")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> FilterByTask(Guid taskItemId)
        {
            var result = await _commentService.GetByTaskAsync(taskItemId);
            return Ok(result);
        }

        [HttpGet("filter/user")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> FilterByUser(Guid userId)
        {
            var result = await _commentService.GetByUserAsync(userId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CommentDto>> Create(CreateCommentDto createCommentDto)
        {
            var result = await _commentService.CreateAsync(createCommentDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateCommentDto updateCommentDto)
        {
            try
            {
                await _commentService.UpdateAsync(id, updateCommentDto);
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
                await _commentService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
