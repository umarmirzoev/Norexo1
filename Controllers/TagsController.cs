using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TagDto>>> GetAll()
        {
            var result = await _tagService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TagDto>> GetById(Guid id)
        {
            try
            {
                var result = await _tagService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("search/name")]
        public async Task<ActionResult<IEnumerable<TagDto>>> SearchByName(string name)
        {
            var result = await _tagService.SearchByNameAsync(name);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TagDto>> Create(CreateTagDto createTagDto)
        {
            var result = await _tagService.CreateAsync(createTagDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateTagDto updateTagDto)
        {
            try
            {
                await _tagService.UpdateAsync(id, updateTagDto);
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
                await _tagService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
