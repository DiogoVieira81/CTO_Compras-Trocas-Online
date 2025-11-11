using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        /// <summary>
        /// Creates a new report
        /// </summary>
        /// <param name="createReportDTO">The report data</param>
        /// <returns>The created report</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Report>> CreateReport([FromBody] CreateReportDTO createReportDTO)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userId != createReportDTO.AuthorId) return Unauthorized(new { message = "Unauthorized access: You are not logged as the author of this report." });

            try
            {
                var report = await _reportService.CreateReport(createReportDTO);
                return CreatedAtAction(nameof(GetReportById), new { id = report.ReportId }, report);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Gets all reports with optional filtering
        /// </summary>
        /// <param name="reportId">Optional report ID filter</param>
        /// <param name="adId">Optional ad ID filter</param>
        /// <param name="authorId">Optional author ID filter</param>
        /// <param name="state">Optional state filter</param>
        /// <param name="reason">Optional reason filter</param>
        /// <returns>List of reports</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<Report>>> GetReports(
            [FromQuery] int? reportId = null,
            [FromQuery] int? adId = null,
            [FromQuery] int? authorId = null,
            [FromQuery] ReportState? state = null,
            [FromQuery] ReportReason? reason = null)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            var filter = new ReportFilterDTO
            {
                ReportId = reportId,
                AdId = adId,
                AuthorId = authorId,
                State = state,
                Reason = reason
            };

            var reports = await _reportService.GetReports(filter);
            return Ok(reports);
        }

        /// <summary>
        /// Gets a specific report by ID
        /// </summary>
        /// <param name="id">The report ID</param>
        /// <returns>The report</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Report>> GetReportById(int id)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            try
            {
                var report = await _reportService.ReadReport(id);
                return Ok(report);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Approves a report
        /// </summary>
        /// <param name="approveRequest">The approval request containing report ID, moderator ID, and response</param>
        /// <returns>The report response DTO</returns>
        [HttpPost("approve")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReportReponseDTO>> ApproveReport([FromBody] ApproveReportRequest approveRequest)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            try
            {
                var result = await _reportService.Approve(
                    approveRequest.ReportId,
                    approveRequest.ModeratorId,
                    approveRequest.Response
                );
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Dismisses a report
        /// </summary>
        /// <param name="dismissRequest">The dismiss request containing report ID, moderator ID, and response</param>
        /// <returns>The report response DTO</returns>
        [HttpPost("dismiss")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReportReponseDTO>> DismissReport([FromBody] DismissReportRequest dismissRequest)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            try
            {
                var result = await _reportService.Dismiss(
                    dismissRequest.ReportId,
                    dismissRequest.ModeratorId,
                    dismissRequest.Response
                );
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Deletes a report
        /// </summary>
        /// <param name="id">The report ID</param>
        /// <returns>No content</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteReport(int id)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            try
            {
                await _reportService.DeleteReport(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Extracts the authenticated user’s ID from the current claims principal.
        /// </summary>
        /// <returns>The user ID if authenticated, otherwise null.</returns>
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return null;

            return userId;
        }

        private bool IsAdmin()
        {
            var userId = GetCurrentUserId().Value;

            return _reportService.IsAdmin(userId).Result;
        }
    }

    public class ApproveReportRequest
    {
        public int ReportId { get; set; }
        public int ModeratorId { get; set; }
        public required string Response { get; set; }
    }

    public class DismissReportRequest
    {
        public int ReportId { get; set; }
        public int ModeratorId { get; set; }
        public required string Response { get; set; }
    }
}