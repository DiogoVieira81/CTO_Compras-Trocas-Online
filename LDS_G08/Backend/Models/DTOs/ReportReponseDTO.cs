using Backend.Models.Enums;

namespace Backend.Models.DTOs
{
    public class ReportReponseDTO : Report
    {
        public required int ModeratorId { get; set; }
        public required string Response { get; set; }
    }
}