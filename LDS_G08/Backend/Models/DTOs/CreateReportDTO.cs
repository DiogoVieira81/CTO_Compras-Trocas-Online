using Backend.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs
{
    public class CreateReportDTO
    {
        public int AuthorId { get; set; }
        public int AdId { get; set; }
        public required ReportReason Reason { get; set; }

        [StringLength(300, MinimumLength = 5)]
        public string? Description { get; set; }

        public User? Author { get; set; }
        public Ad? Ad { get; set; }
        public DateTime? CreatedAt { get; set; }
        public ReportState? State { get; set; }
    }
}