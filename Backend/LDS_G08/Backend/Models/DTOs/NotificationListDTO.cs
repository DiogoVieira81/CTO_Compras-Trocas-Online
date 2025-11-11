namespace Backend.Models.DTOs
{
    public class NotificationListDTO
    {
        public List<NotificationDTO> Notifications { get; set; } = new();
        public int UnreadCount { get; set; }
        public int TotalCount { get; set; }
        public bool HasNotifications => TotalCount > 0;
    }
}