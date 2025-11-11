using Backend.Models.DTOs;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        /// <summary>
        /// Create a new notification
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateNotificationDTO dto)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            try
            {
                var notification = await _notificationService.CreateNotification(dto);
                return CreatedAtAction(nameof(GetUserNotifications),
                    new { userId = notification.UserId },
                    notification);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar notificação", error = ex.Message });
            }
        }

        /// <summary>
        /// Get user notifications
        /// </summary>
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<NotificationListDTO>> GetUserNotifications(
            int userId,
            [FromQuery] bool onlyUnread = false,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 50)
        {
            var userIdLogged = GetCurrentUserId();

            if (userIdLogged == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userIdLogged != userId) return Unauthorized(new { message = "Unauthorized access: You are not logged as this user." });

            try
            {
                var result = await _notificationService.GetUserNotifications(userId, onlyUnread, skip, take);

                if (!result.HasNotifications)
                {
                    return Ok(new
                    {
                        message = "Ainda não tem notificações",
                        data = result
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao obter notificações", error = ex.Message });
            }
        }

        /// <summary>
        /// Get unread notifications count
        /// </summary>
        [HttpGet("user/{userId}/unread-count")]
        public async Task<ActionResult> GetUnreadCount(int userId)
        {
            var userIdLogged = GetCurrentUserId();

            if (userIdLogged == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userIdLogged != userId) return Unauthorized(new { message = "Unauthorized access: You are not logged as this user." });

            try
            {
                var count = await _notificationService.GetUnreadCount(userId);
                return Ok(new { count });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao contar notificações", error = ex.Message });
            }
        }

        /// <summary>
        /// Mark notification as read
        /// </summary>
        [HttpPut("{notificationId}/mark-read")]
        public async Task<ActionResult> MarkAsRead(string notificationId, [FromQuery] int userId)
        {
            var userIdLogged = GetCurrentUserId();

            if (userIdLogged == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userIdLogged != userId) return Unauthorized(new { message = "Unauthorized access: You are not logged as this user." });

            try
            {
                var success = await _notificationService.MarkAsRead(notificationId, userId);

                if (!success)
                {
                    return NotFound(new { message = "Notificação não encontrada" });
                }

                return Ok(new { message = "Notificação marcada como lida" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao marcar notificação", error = ex.Message });
            }
        }

        /// <summary>
        /// Mark all notifications as read
        /// </summary>
        [HttpPut("user/{userId}/mark-all-read")]
        public async Task<ActionResult> MarkAllAsRead(int userId)
        {
            var userIdLogged = GetCurrentUserId();

            if (userIdLogged == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userIdLogged != userId) return Unauthorized(new { message = "Unauthorized access: You are not logged as this user." });

            try
            {
                var count = await _notificationService.MarkAllAsRead(userId);
                return Ok(new { message = $"{count} notificações marcadas como lidas" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao marcar todas como lidas", error = ex.Message });
            }
        }

        /// <summary>
        /// Extracts the authenticated user’s ID from the current claims principal.
        /// </summary>
        /// <returns>The user ID if authenticated, otherwise null.</returns>
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return null;

            return userId;
        }
    }
}