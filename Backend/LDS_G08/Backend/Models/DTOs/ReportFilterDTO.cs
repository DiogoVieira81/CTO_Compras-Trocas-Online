using Backend.Models.Enums;

namespace Backend.Models.DTOs
{
    public class ReportFilterDTO
    {
        public int? ReportId { get; set; }
        public int? AdId { get; set; }
        public int? AuthorId { get; set; }
        public ReportState? State { get; set; }
        public ReportReason? Reason { get; set; }

    }
}