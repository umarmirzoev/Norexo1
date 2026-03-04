using Microsoft.AspNetCore.Mvc;
using NexusCore.Infrastructure.Interfaces;
using NexusCore.Infrastructure.DTOs;

namespace NexusCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> GetAll()
        {
            var result = await _notificationService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NotificationDto>> GetById(Guid id)
        {
            try
            {
                var result = await _notificationService.GetByIdAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("filter/user")]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> FilterByUser(Guid userId)
        {
            var result = await _notificationService.GetByUserAsync(userId);
            return Ok(result);
        }

        [HttpGet("filter/user/unread")]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> FilterByUserUnread(Guid userId)
        {
            var result = await _notificationService.GetUnreadByUserAsync(userId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<NotificationDto>> Create(CreateNotificationDto createNotificationDto)
        {
            var result = await _notificationService.CreateAsync(createNotificationDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateNotificationDto updateNotificationDto)
        {
            try
            {
                await _notificationService.UpdateAsync(id, updateNotificationDto);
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
                await _notificationService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
