using Backend.Models.Enums;

namespace Backend.Models.DTOs
{
    public class NotificationDTO
    {
        public string NotificationId { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? RelatedAdId { get; set; }
        public int? RelatedTransactionId { get; set; }
        public int? RelatedReportId { get; set; }

        public int? RelatedUserId { get; set; }
    }
}