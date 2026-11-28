using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {

        public NotificationsController()
        {
        }

        // GET /api/notifications?userId={userId}&type={type}&isRead={isRead}
        [HttpGet]
        public IActionResult GetNotifications([FromQuery] Guid? userId, [FromQuery] string? type, [FromQuery] bool? isRead )
        {
            var triggeredByUserId = Guid.NewGuid();
            return Ok(new List<object>
            {
                new
                {
                    NotificationId = Guid.NewGuid(),
                    UserId = userId ?? Guid.NewGuid(),
                    Type = type ?? "like",
                    Message = "You have a new notification",
                    IsRead = isRead ?? false,
                    TriggeredByUserId = triggeredByUserId,
                    CreatedAt = DateTime.UtcNow,
                },
                new
                {
                    NotificationId = Guid.NewGuid(),
                    UserId = userId ?? Guid.NewGuid(),
                    Type = type ?? "retweet",
                    Message = "You have a new notification",
                    IsRead = isRead ?? true,
                    TriggeredByUserId = triggeredByUserId,
                    CreatedAt = DateTime.UtcNow,
                },
            });

        }

        [HttpGet("{id}")]

        public IActionResult GetNotificationById([FromRoute] Guid id)
        {
            return Ok(new
            {
                NotificationId = id,
                UserId = Guid.NewGuid(),
                Type = "like",
                Message = "You have a new notification",
                IsRead = false,
                
                CreatedAt = DateTime.UtcNow,
            });
        }

        [HttpPost]
        public IActionResult CreateNotification()
        {
            return Ok(new
            {
                NotificationId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                Type = "System",
                TriggeredByUserId = Guid.NewGuid(),
                Message = "System Notification: Unknown Error",
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
            });
        }

        // PATCH /api/notifications/{id}/read
        [HttpPatch("{id}/read")]
        public IActionResult MarkNotificationAsRead([FromRoute] Guid id)
        {
            return Ok(new
            {
                NotificationId = id,
                IsRead = true,
            });
        }

        // PATCH /api/notifications/read-all?userId={userId}
        [HttpPatch("read-all")]
        public IActionResult MarkAllNotificationsAsRead([FromQuery] Guid userId)
        {
            return Ok(new
            {
                UserId = userId,
                Message = "All notifications marked as read.",
            });
        }

        // DELETE /api/notifications/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteNotification([FromRoute] Guid id)
        {
            return Ok(new
            {
                NotificationId = id,
                Message = "Notification deleted successfully.",
            });
        }








    }
}
