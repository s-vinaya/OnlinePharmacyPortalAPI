using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using ReactPharmacyPortal.Models;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Interfaces.Services;

namespace ReactPharmacyPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public NotificationsController(INotificationService notificationService, IMapper mapper)
        {
            _notificationService = notificationService;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<ActionResult<IEnumerable<NotificationDTO>>> GetNotifications()
        {
            var notifications = await _notificationService.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<NotificationDTO>>(notifications));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<NotificationDTO>> GetNotification(int id)
        {
            var notification = await _notificationService.GetByIdAsync(id);
            if (notification == null) return NotFound();
            return Ok(_mapper.Map<NotificationDTO>(notification));
        }

        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<IEnumerable<NotificationDTO>>> GetNotificationsByUser(int userId)
        {
            var notifications = await _notificationService.GetByUserIdAsync(userId);
            return Ok(_mapper.Map<IEnumerable<NotificationDTO>>(notifications));
        }

        [HttpGet("user/{userId}/unread")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<IEnumerable<NotificationDTO>>> GetUnreadNotificationsByUser(int userId)
        {
            var notifications = await _notificationService.GetUnreadByUserIdAsync(userId);
            return Ok(_mapper.Map<IEnumerable<NotificationDTO>>(notifications));
        }

        [HttpPut("user/{userId}/mark-all-read")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<IActionResult> MarkAllAsReadForUser(int userId)
        {
            var notifications = await _notificationService.GetUnreadByUserIdAsync(userId);
            foreach (var notification in notifications)
            {
                await _notificationService.MarkAsReadAsync(notification.NotificationId);
            }
            return NoContent();
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<ActionResult<NotificationDTO>> CreateNotification(CreateNotificationDto notificationDto)
        {
            var createdNotification = await _notificationService.CreateAsync(notificationDto);
            return CreatedAtAction(nameof(GetNotification), new { id = createdNotification.NotificationId }, createdNotification);
        }

        [HttpPut("{id}/read")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _notificationService.MarkAsReadAsync(id);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            await _notificationService.DeleteAsync(id);
            return NoContent();
        }
    }
}