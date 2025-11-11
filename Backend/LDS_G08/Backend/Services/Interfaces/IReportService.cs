using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using System.Collections;

namespace Backend.Services.Interfaces
{
    public interface IReportService
    {
        Task<Report> CreateReport(CreateReportDTO CreateReport);
        Task<Report> UpdateReport(int ReportId, UpdateReportDTO UpdateReportDTO);
        Task<Report> DeleteReport(int Id);
        Task<Report> ReadReport(int Id);
        Task<List<Report>> GetReports(ReportFilterDTO filter);
        Task<ReportReponseDTO> Dismiss(int ReportId, int ModeratorId, string Response);
        Task<ReportReponseDTO> Approve(int ReportId, int ModeratorId, string Response);
        Task<bool> IsAdmin(int userId);
    }
}