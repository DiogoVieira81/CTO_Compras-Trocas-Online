

using Backend.Models.DTOs;

namespace Backend.Services.Interfaces
{
    public interface INotificationService
    {
        Task<NotificationResponseDTO> CreateNotification(CreateNotificationDTO dto);
        Task<NotificationListDTO> GetUserNotifications(int userId, bool onlyUnread = false, int skip = 0, int take = 50);
        Task<int> GetUnreadCount(int userId);
        Task<bool> MarkAsRead(string notificationId, int userId);
        Task<int> MarkAllAsRead(int userId);
    }
}