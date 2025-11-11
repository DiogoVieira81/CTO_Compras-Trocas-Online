using Azure;
using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Diagnostics;

namespace Backend.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;
        public ReportService(ApplicationDbContext context)
        {
            this._context = context;
        }

        /// <summary>
        /// helper method to check if the report exists
        /// </summary>
        /// <param name="ReportId">the report id</param>
        /// <returns>true if it exists, otherwise false</returns>
        private async Task<bool> ReportExists(int ReportId)
        {
            return await _context.Reports
                .AnyAsync(r => r.ReportId == ReportId);
        }

        /// <summary>
        /// helper method to check if the user exists
        /// </summary>
        /// <param name="UserId">the user id</param>
        /// <returns>true if it exists, false otherwise</returns>
        private async Task<bool> UserExists(int UserId)
        {
            return await _context.Users
                .AnyAsync(u => u.UserId == UserId);
        }

        /// <summary>
        /// helper method to check if the ad exists
        /// </summary>
        /// <param name="AdId">the ad's id</param>
        /// <returns>true if exists, otherwise false</returns>
        private async Task<bool> AdExists(int AdId)
        {
            return await _context.Ads
                .AnyAsync(a => a.AdId == AdId);
        }

        /// <summary>
        /// helper method to check if the user already reported the ad
        /// </summary>
        /// <param name="AuthorId">the author's id</param>
        /// <param name="AdId">the ad's id</param>
        /// <returns>true if the ad has already been reported by the user, false otherwise</returns>
        private async Task<bool> UserAlreadyReportedAd(int AuthorId, int AdId)
        {
            return await _context.Reports
                .AnyAsync(r => r.AuthorId == AuthorId && r.AdId == AdId);
        }

        /// <summary>
        /// helper method to retrieve a user given their id
        /// </summary>
        /// <param name="userId">the user's id</param>
        /// <returns>an instance of the user if exists, null otherwise</returns>
        private async Task<User?> GetUser(int UserId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == UserId);
        }

        /// <summary>
        /// helper method the get a report given it's id
        /// </summary>
        /// <param name="reportId">the report's id</param>
        /// <returns>the report corresponding to the id</returns>
        private async Task<Report?> GetReport(int reportId)
        {
            return await _context.Reports
                .Include(r => r.Author)
                .Include(r => r.Ad)
                .FirstOrDefaultAsync(r => r.ReportId == reportId);
        }


        /// <summary>
        /// this method sets the report status to aproved with a report response
        /// </summary>
        /// <param name="reportId">the report's id</param>
        /// <param name="moderatorId">the admin in charge id</param>
        /// <param name="response">the response to the report</param>
        /// <returns>a ReportResponseDTO with the moderator's response</returns>
        /// <exception cref="Exception"></exception>
        public async Task<ReportReponseDTO> Approve(int ReportId, int ModeratorId, string Response)
        {
            return await ProcessReportResponse(ReportId, ModeratorId, Response, ReportState.aprovada);
        }

        public async Task<Report> CreateReport(CreateReportDTO CreateReport)
        {
            if (CreateReport is null)
                throw new ArgumentNullException(nameof(CreateReport));

            if (!await UserExists(CreateReport.AuthorId))
                throw new Exception($"User ID {CreateReport.AuthorId} does not exist");

            if (!await AdExists(CreateReport.AdId))
                throw new Exception($"Ad ID {CreateReport.AdId} does not exist");

            if (await UserAlreadyReportedAd(CreateReport.AuthorId, CreateReport.AdId))
                throw new Exception($"User {CreateReport.AuthorId} has already reported ad {CreateReport.AdId}");

            if (!string.IsNullOrEmpty(CreateReport.Description) && CreateReport.Description.Length < 5)
                throw new Exception("Description must be at least 5 characters long");

            var report = new Report
            {
                AuthorId = CreateReport.AuthorId,
                AdId = CreateReport.AdId,
                Reason = CreateReport.Reason,
                Description = CreateReport.Description,
                State = ReportState.analise, //default state
                CreatedAt = DateTime.UtcNow,
                Ad = CreateReport.Ad,
                Author = CreateReport.Author
            };

            await _context.Reports.AddAsync(report);
            await _context.SaveChangesAsync();

            return report;

        }

        /// <summary>
        /// this method deletes a report when given it's id
        /// </summary>
        /// <param name="Id">the report's id</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<Report> DeleteReport(int Id)
        {
            var report = await GetReport(Id);
            if (report == null)
                throw new Exception($"Report {Id} not found");

            _context.Remove(report);

            await _context.SaveChangesAsync();

            return report;
        }

        /// <summary>
        /// dismisses the report, updates the state of the report for "não aprovada"
        /// </summary>
        /// <param name="ReportId">the report's id</param>
        /// <param name="ModeratorId">the moderator's id</param>
        /// <param name="Response">the report's response</param>
        /// <returns>A report response</returns>
        /// <exception cref="Exception"></exception>
        public async Task<ReportReponseDTO> Dismiss(int ReportId, int ModeratorId, string Response)
        {
            return await ProcessReportResponse(ReportId, ModeratorId, Response, ReportState.negada);
        }
        private async Task<ReportReponseDTO> ProcessReportResponse(int reportId, int moderatorId, string response, ReportState state)
        {
            if (!await ReportExists(reportId))
                throw new Exception($"Report ID {reportId} not found");

            var moderator = await GetUser(moderatorId);
            if (moderator is null)
                throw new Exception($"Moderator ID {moderatorId} not found");

            if (string.IsNullOrEmpty(response))
                throw new Exception("Response not available");

            var updateReportDTO = new UpdateReportDTO
            {
                State = state
            };

            await UpdateReport(reportId, updateReportDTO);

            var report = await GetReport(reportId);

            if (report == null)
                throw new ArgumentNullException("The report was not found.");

            return new ReportReponseDTO
            {
                ReportId = reportId,
                ModeratorId = moderatorId,
                Reason = report.Reason,
                Response = response,
                State = state,
                Author = report.Author,
                Ad = report.Ad,
                CreatedAt = DateTime.UtcNow
            };
        }


        /// <summary>
        /// Getter for the reports. It takes a filter that querys the database and returns a list with the reports
        /// </summary>
        /// <param name="filter">a dto that contains the parameter with wich to search for the reports</param>
        /// <returns>a list with the results</returns>
        public async Task<List<Report>> GetReports(ReportFilterDTO filter)
        {
            var query = _context.Reports
                .Include(r => r.Author)
                .Include(r => r.Ad)
                .AsQueryable();

            if (filter.ReportId.HasValue)
                query = query.Where(r => r.ReportId == filter.ReportId.Value);

            if (filter.AdId.HasValue)
                query = query.Where(r => r.AdId == filter.AdId.Value);

            if (filter.AuthorId.HasValue)
                query = query.Where(r => r.AuthorId == filter.AuthorId.Value);

            if (filter.State.HasValue)
                query = query.Where(r => r.State == filter.State.Value);

            if (filter.Reason.HasValue)
                query = query.Where(r => r.Reason == filter.Reason.Value);

            return await query.ToListAsync();
        }

        /// <summary>
        /// this method retrieves a report from the database
        /// </summary>
        /// <param name="Id">the report's id</param>
        /// <returns>the report given it's id</returns>
        /// <exception cref="Exception"></exception>
        public async Task<Report> ReadReport(int Id)
        {
            var report = await _context.Reports
                .Include(r => r.Author)
                .Include(r => r.Ad)
                .FirstOrDefaultAsync(r => r.ReportId == Id);

            if (report == null)
                throw new Exception($"Report {Id} not found");

            return report;
        }

        /// <summary>
        /// this method updates the state of the report
        /// </summary>
        /// <param name="ReportId">the report's id</param>
        /// <param name="UpdateReportDTO">the dto reponsible for the update</param>
        /// <returns>returns the updated report</returns>
        /// <exception cref="Exception"></exception>
        public async Task<Report> UpdateReport(int ReportId, UpdateReportDTO UpdateReportDTO)
        {
            var report = await GetReport(ReportId);
            if (report == null)
                throw new Exception($"Report ID {ReportId} not found");

            report.State = UpdateReportDTO.State;

            await _context.SaveChangesAsync();

            return report;
        }

        /// <summary>
        /// Verifies if a user is an admin based on their user id.
        /// </summary>
        /// <param name="userId">The id of the user to verify</param>
        /// <returns>true if the user is admin or false if not</returns>
        public async Task<bool> IsAdmin(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return false;
            }

            return user.IsAdmin;
        }
    }
}