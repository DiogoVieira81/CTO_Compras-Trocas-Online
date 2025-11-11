using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Backend.Tests.Controllers
{
    public class ReportControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;
        private readonly HttpClient _client2;
        private readonly HttpClient _clientAdmin;
        private int _authenticatedUserId;
        private int _authenticatedUserId2;
        private int _adminUserId;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
            PropertyNameCaseInsensitive = true
        };

        public ReportControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDatabase");
                    });

                    services.AddScoped<IReportService, ReportService>();

                    var sp = services.BuildServiceProvider();
                    using var scope = sp.CreateScope();
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureCreated();
                });
            });

            _client = _factory.CreateClient();
            _client2 = _factory.CreateClient();
            _clientAdmin = _factory.CreateClient();

            AuthenticateTestUserAsync().GetAwaiter().GetResult();
        }

        private async Task AuthenticateTestUserAsync()
        {
            var registerDto = new RegisterRequestDto
            {
                Name = "ReportTester",
                Email = "reportuser@example.com",
                Password = "password123",
                BirthDate = new DateTime(1990, 1, 1),
                Phone = "+351 911111111",
                Location = "Lisboa, Portugal",
                ProfileImage = "https://img.com/profile.png"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
            response.EnsureSuccessStatusCode();

            var authResult = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            Assert.NotNull(authResult);
            Assert.False(string.IsNullOrEmpty(authResult.AccessToken));

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            _authenticatedUserId = authResult.UserId;

            var register2Dto = new RegisterRequestDto
            {
                Name = "ReportTester2",
                Email = "reportuser2@example.com",
                Password = "password123",
                BirthDate = new DateTime(1990, 1, 1),
                Phone = "+351 911111112",
                Location = "Lisboa, Portugal",
                ProfileImage = "https://img.com/profile.png"
            };

            var response2 = await _client2.PostAsJsonAsync("/api/auth/register", register2Dto);
            response2.EnsureSuccessStatusCode();

            var authResult2 = await response2.Content.ReadFromJsonAsync<AuthResponseDto>();
            Assert.NotNull(authResult2);
            Assert.False(string.IsNullOrEmpty(authResult2.AccessToken));

            _client2.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", authResult2.AccessToken);

            _authenticatedUserId2 = authResult2.UserId;
        }

        private async Task AuthenticateAdminUserAsync()
        {
            var registerDto = new RegisterRequestDto
            {
                Name = "AdminUser",
                Email = "admin@example.com",
                Password = "admin123",
                BirthDate = new DateTime(1980, 1, 1),
                Phone = "+351 922222222",
                Location = "Porto, Portugal",
                ProfileImage = "https://img.com/admin.png"
            };

            var response = await _clientAdmin.PostAsJsonAsync("/api/auth/register", registerDto);
            response.EnsureSuccessStatusCode();

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var admin = db.Users.First(u => u.Email == registerDto.Email);
            admin.IsAdmin = true;
            await db.SaveChangesAsync();

            var loginDto = new LoginRequestDto
            {
                Email = registerDto.Email,
                Password = registerDto.Password
            };

            var loginResponse = await _clientAdmin.PostAsJsonAsync("/api/auth/login", loginDto);
            loginResponse.EnsureSuccessStatusCode();

            var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
            Assert.NotNull(authResult);
            Assert.False(string.IsNullOrEmpty(authResult.AccessToken));

            _clientAdmin.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            _adminUserId = authResult.UserId;
        }

        /// <summary>
        /// Helper method to create a test user
        /// </summary>
        /// <param name="userId">The user id</param>
        /// <param name="name">The user's name</param>
        /// <param name="email">The user's email</param>
        /// <returns>A test user</returns>
        private User CreateTestUser(int userId, string name, string email)
        {
            return new User
            {
                UserId = userId,
                Name = name,
                Email = email,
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
        }

        /// <summary>
        /// Helper method to create a test ad
        /// </summary>
        /// <param name="adId">The Ad Id</param>
        /// <param name="sellerId">The Seller Id</param>
        /// <param name="seller">The seller</param>
        /// <returns>A test ad</returns>
        private Ad CreateTestAd(int adId, int sellerId, User seller)
        {
            return new Ad
            {
                AdId = adId,
                CategoryId = 1,
                SellerId = sellerId,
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
        }

        /// <summary>
        /// This method seeds the database with data
        /// </summary>
        private async Task SeedDatabase()
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            var user1 = CreateTestUser(1, "Test User", "test@example.com");
            var user2 = CreateTestUser(3, "Test User 2", "test2@example.com");
            var moderator = CreateTestUser(2, "Moderator", "mod@example.com");
            moderator.IsAdmin = true;

            var ad = CreateTestAd(1, 1, user1);

            await context.Users.AddAsync(user1);
            await context.Users.AddAsync(user2);
            await context.Users.AddAsync(moderator);
            await context.Ads.AddAsync(ad);
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task ITC019_CompleteReportWorkflow_CreateFilterAndApprove_ShouldWorkEndToEnd()
        {
            await SeedDatabase();

            var createReportDTO1 = new CreateReportDTO
            {
                AuthorId = _authenticatedUserId,
                AdId = 1,
                Reason = ReportReason.conteudoOfensivo,
                Description = "This is offensive content"
            };

            var createResponse1 = await _client.PostAsJsonAsync("/api/reports", createReportDTO1);

            Assert.Equal(HttpStatusCode.Created, createResponse1.StatusCode);

            var content1 = await createResponse1.Content.ReadAsStringAsync();
            var createdReport1 = JsonSerializer.Deserialize<Report>(content1, JsonOptions);

            Assert.NotNull(createdReport1);
            Assert.Equal(1, createdReport1.AuthorId);
            Assert.Equal(1, createdReport1.AdId);
            Assert.Equal(ReportReason.conteudoOfensivo, createdReport1.Reason);
            Assert.Equal(ReportState.analise, createdReport1.State);

            var createReportDTO2 = new CreateReportDTO
            {
                AuthorId = _authenticatedUserId2,
                AdId = 1,
                Reason = ReportReason.fraude,
                Description = "This is a fraudulent ad"
            };

            var createResponse2 = await _client2.PostAsJsonAsync("/api/reports", createReportDTO2);

            Assert.Equal(HttpStatusCode.Created, createResponse2.StatusCode);

            var content2 = await createResponse2.Content.ReadAsStringAsync();
            var createdReport2 = JsonSerializer.Deserialize<Report>(content2, JsonOptions);

            Assert.NotNull(createdReport2);
            Assert.Equal(ReportReason.fraude, createdReport2.Reason);
            Assert.Equal(ReportState.analise, createdReport2.State);

            await AuthenticateAdminUserAsync();

            var filterResponse1 = await _clientAdmin.GetAsync($"/api/reports?State={(int)ReportState.analise}");

            Assert.Equal(HttpStatusCode.OK, filterResponse1.StatusCode);

            var filterContent1 = await filterResponse1.Content.ReadAsStringAsync();
            var reportsInAnalysis = JsonSerializer.Deserialize<List<Report>>(filterContent1, JsonOptions);

            Assert.NotNull(reportsInAnalysis);
            Assert.Equal(2, reportsInAnalysis.Count);
            Assert.All(reportsInAnalysis, r => Assert.Equal(ReportState.analise, r.State));

            var approveRequest = new
            {
                ReportId = createdReport1.ReportId,
                ModeratorId = 2,
                Response = "Report approved by moderator - content violated community guidelines"
            };

            var approveResponse = await _clientAdmin.PostAsJsonAsync("/api/reports/approve", approveRequest);

            Assert.Equal(HttpStatusCode.OK, approveResponse.StatusCode);

            var approveContent = await approveResponse.Content.ReadAsStringAsync();
            var approvalResult = JsonSerializer.Deserialize<ReportReponseDTO>(approveContent, JsonOptions);

            Assert.NotNull(approvalResult);
            Assert.Equal(createdReport1.ReportId, approvalResult.ReportId);
            Assert.Equal(2, approvalResult.ModeratorId);
            Assert.Equal(ReportState.aprovada, approvalResult.State);
            Assert.Equal("Report approved by moderator - content violated community guidelines", approvalResult.Response);

            using (var scope = _factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var updatedReport = await context.Reports.FindAsync(createdReport1.ReportId);

                Assert.NotNull(updatedReport);
                Assert.Equal(ReportState.aprovada, updatedReport.State);
            }

            var filterResponse2 = await _clientAdmin.GetAsync($"/api/reports?State={(int)ReportState.analise}");

            Assert.Equal(HttpStatusCode.OK, filterResponse2.StatusCode);

            var filterContent2 = await filterResponse2.Content.ReadAsStringAsync();
            var reportsStillInAnalysis = JsonSerializer.Deserialize<List<Report>>(filterContent2, JsonOptions);

            Assert.NotNull(reportsStillInAnalysis);
            Assert.Single(reportsStillInAnalysis);
            Assert.Equal(createdReport2.ReportId, reportsStillInAnalysis[0].ReportId);

            var filterResponse3 = await _clientAdmin.GetAsync($"/api/reports?State={(int)ReportState.aprovada}");

            Assert.Equal(HttpStatusCode.OK, filterResponse3.StatusCode);

            var filterContent3 = await filterResponse3.Content.ReadAsStringAsync();
            var approvedReports = JsonSerializer.Deserialize<List<Report>>(filterContent3, JsonOptions);

            Assert.NotNull(approvedReports);
            Assert.Single(approvedReports);
            Assert.Equal(createdReport1.ReportId, approvedReports[0].ReportId);
            Assert.Equal(ReportState.aprovada, approvedReports[0].State);
        }
    }
}