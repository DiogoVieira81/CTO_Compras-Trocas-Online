using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unitary tests of the methods in ReportService.
    /// </summary>
    public class ReportServiceTests
    {
        /// <summary>
        /// The context of the application
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// The report service instance to be used in the tests
        /// </summary>
        private readonly IReportService _reportService;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public ReportServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _reportService = new ReportService(_context);

            SeedTestData();
        }

        private void SeedTestData()
        {
            var user = new User
            {
                UserId = 1,
                Name = "Diogo",
                Email = "diogo@gmail.com",
                BirthDate = new DateTime(1990, 1, 1),
                Phone = "+351912345678",
                Password = "hashedpassword123",
                Location = "Porto, Portugal",
                ProfileImage = "https://example.com/profile.jpg",
                IsAdmin = false,
                IsDeleted = false,
                Ads = [ ],
                RatingsReceived = [ ],
                UserRatingsPublished = [ ],
                AdRatingsPublished = [ ],
                ReportsAuthored = [ ],
                Favorites = [ ],
                TransactionsAsBuyer = [ ],
                RefreshTokens = [ ]
            };

            var seller = new User
            {
                UserId = 2,
                Name = "Joaquim",
                Email = "joaquim@gmail.com",
                BirthDate = new DateTime(1990, 1, 1),
                Phone = "+351912344678",
                Password = "hashedpassword123",
                Location = "Porto, Portugal",
                ProfileImage = "https://example.com/profile.jpg",
                IsAdmin = false,
                IsDeleted = false,
                Ads = [ ],
                RatingsReceived = [ ],
                UserRatingsPublished = [ ],
                AdRatingsPublished = [ ],
                ReportsAuthored = [ ],
                Favorites = [ ],
                TransactionsAsBuyer = [ ],
                RefreshTokens = [ ]
            };

            var ad = new Ad
            {
                AdId = 1,
                CategoryId = 1,
                SellerId = 2,
                Title = "Test Ad",
                Description = "Test Description for the ad",
                Price = 100,
                State = AdState.novo,
                Quantity = 5,
                Restock = true,
                IsTrade = false,
                SendingCost = 5.50m,
                Approval = Approval.aprovado,
                Active = true,
                CreatedAt = DateTime.UtcNow,
                Seller = seller,
                Images = [ ],
                Reports = [ ],
                FavoritedBy = [ ],
                AdRatings = [ ],
                Transactions = [ ]
            };

            _context.Users.Add(user);
            _context.Users.Add(seller);
            _context.Ads.Add(ad);
            _context.SaveChanges();
        }

        [Fact]
        public async Task TC105_CreateReport_WithValidData_ShouldCreateReport()
        {
            var createReportDTO = new CreateReportDTO
            {
                AuthorId = 1,
                AdId = 1,
                Reason = ReportReason.conteudoOfensivo,
                Description = "This is offensive content"
            };

            var result = await _reportService.CreateReport(createReportDTO);

            Assert.NotNull(result);
            Assert.Equal(1, result.AuthorId);
            Assert.Equal(1, result.AdId);
            Assert.Equal(ReportReason.conteudoOfensivo, result.Reason);
            Assert.Equal(ReportState.analise, result.State);
            Assert.Equal("This is offensive content", result.Description);
        }

        [Fact]
        public async Task TC107_GetReports_WithFilterByState_ShouldReturnFilteredReports()
        {
            var report1 = new Report
            {
                ReportId = 1,
                AuthorId = 1,
                AdId = 1,
                Reason = ReportReason.anuncioEnganoso,
                Description = "Anuncio enganoso",
                State = ReportState.analise,
                CreatedAt = DateTime.UtcNow
            };

            var report2 = new Report
            {
                ReportId = 2,
                AuthorId = 1,
                AdId = 1,
                Reason = ReportReason.fraude,
                Description = "Fraudulent ad",
                State = ReportState.aprovada,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Reports.AddAsync(report1);
            await _context.Reports.AddAsync(report2);
            await _context.SaveChangesAsync();

            var filter = new ReportFilterDTO
            {
                State = ReportState.analise
            };

            var result = await _reportService.GetReports(filter);

            Assert.Single(result);
            Assert.Equal(ReportState.analise, result[0].State);
            Assert.Equal(1, result[0].ReportId);
        }

        [Fact]
        public async Task TC110_Approve_WithValidData_ShouldUpdateReportStateToApproved()
        {
            var report = new Report
            {
                ReportId = 1,
                AuthorId = 1,
                AdId = 1,
                Reason = ReportReason.anuncioEnganoso,
                Description = "Anuncio enganoso",
                State = ReportState.analise,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Reports.AddAsync(report);
            await _context.SaveChangesAsync();

            var result = await _reportService.Approve(1, 1, "Report approved by moderator");

            Assert.NotNull(result);
            Assert.Equal(1, result.ReportId);
            Assert.Equal(1, result.ModeratorId);
            Assert.Equal(ReportState.aprovada, result.State);
            Assert.Equal("Report approved by moderator", result.Response);

            var updatedReport = await _context.Reports.FindAsync(1);

            if (updatedReport == null)
            {
                throw new ArgumentNullException(nameof(updatedReport));
            }

            Assert.Equal(ReportState.aprovada, updatedReport.State);
        }
    }
}