using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LabelsController : ControllerBase
    {
        private readonly ILabelService _labelService;

        public LabelsController(ILabelService labelService)
        {
            _labelService = labelService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LabelDto>>> GetAll()
        {
            var result = await _labelService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LabelDto>> GetById(Guid id)
        {
            try
            {
                var result = await _labelService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("search/name")]
        public async Task<ActionResult<IEnumerable<LabelDto>>> SearchByName(string name)
        {
            var result = await _labelService.SearchByNameAsync(name);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<LabelDto>> Create(CreateLabelDto createLabelDto)
        {
            var result = await _labelService.CreateAsync(createLabelDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateLabelDto updateLabelDto)
        {
            try
            {
                await _labelService.UpdateAsync(id, updateLabelDto);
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
                await _labelService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
