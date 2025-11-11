using Backend.Models.Enums;

namespace Backend.Models.DTOs
{
    public class UpdateReportDTO
    {
        public required ReportState State { get; set; }
    }
}