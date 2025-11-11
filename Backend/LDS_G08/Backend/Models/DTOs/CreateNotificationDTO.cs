using Backend.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs
{
    public class CreateNotificationDTO
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public required string Title { get; set; }

        [Required]
        [MaxLength(500)]
        public required string Message { get; set; }

        [Required]
        public required NotificationType Type { get; set; }

        public int? RelatedAdId { get; set; }

        public int? RelatedTransactionId { get; set; }

        public int? RelatedReportId { get; set; }

        public int? RelatedUserId { get; set; }
    }
}