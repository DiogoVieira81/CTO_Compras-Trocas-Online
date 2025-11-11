using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services.Interfaces;

namespace Backend.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IRedisService _redis;

        public NotificationService(IRedisService redis)
        {
            _redis = redis;
        }

        /// <summary>
        /// Create a new notification
        /// </summary>
        public async Task<NotificationResponseDTO> CreateNotification(CreateNotificationDTO dto)
        {
            var type = MapNotificationTypeToString(dto.Type);

            var refId = dto.RelatedAdId ?? dto.RelatedTransactionId ?? dto.RelatedReportId ?? dto.RelatedUserId;

            var notifId = await _redis.PushNotificationAsync(
                userId: dto.UserId,
                type: type,
                message: dto.Message,
                refId: refId,
                retention: TimeSpan.FromDays(30)
            );

            return new NotificationResponseDTO
            {
                NotificationId = notifId,
                UserId = dto.UserId,
                Title = dto.Title,
                Message = dto.Message,
                Type = dto.Type,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                RelatedAdId = dto.RelatedAdId,
                RelatedTransactionId = dto.RelatedTransactionId,
                RelatedReportId = dto.RelatedReportId,
                RelatedUserId = dto.RelatedUserId
            };
        }

        /// <summary>
        /// Get user notifications with optional filtering
        /// </summary>
        public async Task<NotificationListDTO> GetUserNotifications(
            int userId,
            bool onlyUnread = false,
            int skip = 0,
            int take = 50)
        {
            var redisNotifications = await _redis.GetNotificationHistoryAsync(
                userId: userId,
                skip: skip,
                take: take
            );

            if (onlyUnread)
            {
                redisNotifications = redisNotifications.Where(n => !n.Read).ToList();
            }

            var notifications = redisNotifications.Select(MapNotifDtoToNotificationDto).ToList();

            var unreadCount = redisNotifications.Count(n => !n.Read);

            return new NotificationListDTO
            {
                Notifications = notifications,
                UnreadCount = unreadCount,
                TotalCount = notifications.Count
            };
        }

        /// <summary>
        /// Get count of unread notifications
        /// </summary>
        public async Task<int> GetUnreadCount(int userId)
        {
            var notifications = await _redis.GetNotificationHistoryAsync(userId, take: 100);
            return notifications.Count(n => !n.Read);
        }

        /// <summary>
        /// Mark notification as read
        /// </summary>
        public async Task<bool> MarkAsRead(string notificationId, int userId)
        {
            var notifications = await _redis.GetNotificationHistoryAsync(userId, take: 100);
            var notification = notifications.FirstOrDefault(n => n.NotifId == notificationId);

            if (notification == null)
                return false;

            await _redis.MarkNotificationReadAsync(notificationId);
            return true;
        }

        /// <summary>
        /// Mark all notifications as read for a user
        /// </summary>
        public async Task<int> MarkAllAsRead(int userId)
        {
            var notifications = await _redis.GetNotificationHistoryAsync(userId, take: 100);
            var unreadNotifications = notifications.Where(n => !n.Read).ToList();

            foreach (var notification in unreadNotifications)
            {
                await _redis.MarkNotificationReadAsync(notification.NotifId);
            }

            return unreadNotifications.Count;
        }

        /// <summary>
        /// Map NotificationType enum to Redis string
        /// </summary>
        private string MapNotificationTypeToString(NotificationType type)
        {
            return type switch
            {
                NotificationType.NewMessage => "new_message",
                NotificationType.AdFavorited => "ad_favorited",
                NotificationType.FavoriteAdUpdated => "favorite_ad_updated",
                NotificationType.ReportResult => "report_result",
                NotificationType.OrderStatusChanged => "order_status_changed",
                NotificationType.NewRating => "new_rating",
                NotificationType.AdSold => "ad_sold",
                _ => "unknown"
            };
        }

        /// <summary>
        /// Map Redis string to NotificationType enum
        /// </summary>
        private NotificationType MapStringToNotificationType(string type)
        {
            return type switch
            {
                "new_message" => NotificationType.NewMessage,
                "ad_favorited" => NotificationType.AdFavorited,
                "favorite_ad_updated" => NotificationType.FavoriteAdUpdated,
                "report_result" => NotificationType.ReportResult,
                "order_status_changed" => NotificationType.OrderStatusChanged,
                "new_rating" => NotificationType.NewRating,
                "ad_sold" => NotificationType.AdSold,
                _ => NotificationType.NewMessage
            };
        }

        /// <summary>
        /// Get user-friendly title for notification type
        /// </summary>
        private string GetNotificationTitle(string type)
        {
            return type switch
            {
                "new_message" => "Nova Mensagem",
                "ad_favorited" => "Anúncio Favoritado",
                "favorite_ad_updated" => "Atualização em Favorito",
                "report_result" => "Resultado de Denúncia",
                "order_status_changed" => "Estado da Encomenda",
                "new_rating" => "Nova Avaliação",
                "ad_sold" => "Anúncio Vendido",
                _ => "Notificação"
            };
        }

        /// <summary>
        /// Map RedisService NotifDto to our NotificationDto
        /// </summary>
        private NotificationDTO MapNotifDtoToNotificationDto(NotifDto redisDto)
        {
            return new NotificationDTO
            {
                NotificationId = redisDto.NotifId,
                UserId = 0,
                Title = GetNotificationTitle(redisDto.Type),
                Message = redisDto.Message,
                Type = MapStringToNotificationType(redisDto.Type),
                IsRead = redisDto.Read,
                CreatedAt = DateTimeOffset.FromUnixTimeMilliseconds(redisDto.Timestamp).DateTime,
                RelatedAdId = redisDto.RefId,
                RelatedTransactionId = null,
                RelatedReportId = null,
                RelatedUserId = null,
            };
        }
    }
}