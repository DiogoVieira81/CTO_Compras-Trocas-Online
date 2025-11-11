using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services;
using Backend.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Backend.Tests.Controllers
{
    /// <summary>
    /// Integration tests for the AdminController.
    /// </summary>
    public class AdminControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        /// <summary>
        /// The object that creates the environment for the execution of integration tests
        /// </summary>
        private readonly HttpClient _client;

        /// <summary>
        /// The object that allows the sending and recieving of HTTP requests and responses
        /// </summary>
        private readonly WebApplicationFactory<Program> _factory;

        /// <summary>
        /// Constructor method to inicialize de variables needed for the propper execution of the tests
        /// </summary>
        /// <remarks>
        /// Clears the existing DBContext associated with the SQL database and inicializes an InMemory database for the tests
        /// </remarks>
        /// <param name="factory">Allows the execution of end to end integration tests</param>
        public AdminControllerTests(WebApplicationFactory<Program> factory)
        {
            var inMemoryDbName = $"TestDb_{Guid.NewGuid()}";

            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll(typeof(DbContextOptions<ApplicationDbContext>));
                    services.RemoveAll(typeof(IRedisService));
                    services.RemoveAll(typeof(IChatRealTimeService));
                    services.RemoveAll(typeof(IChatService));
                    services.RemoveAll(typeof(INotificationService));
                    services.RemoveAll(typeof(IReviewService));

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase(inMemoryDbName);
                    });

                    services.RemoveAll<RedisService>();
                });
            });

            if (_factory != null)
            {
                using (var scope = _factory.Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureCreated();
                }
            }
            else
            {
                throw new Exception("The _factory wasn't inicialized");
            }

            _client = _factory.CreateClient();

            SeedTestData(GetDbContext()).GetAwaiter();
        }

        private ApplicationDbContext GetDbContext()
        {
            var scope = _factory.Services.CreateScope();
            return scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        }

        private static async Task SeedTestData(ApplicationDbContext context)
        {
            var admin = new User
            {
                UserId = 1,
                Name = "Admin User",
                Email = "admin@example.com",
                Location = "Porto, Portugal",
                Password = BCrypt.Net.BCrypt.HashPassword("adminpass123456789"),
                BirthDate = DateTime.Now.AddYears(-30),
                Phone = "+351 912345678",
                ProfileImage = "admin.jpg",
                IsAdmin = true,
                IsDeleted = false,
                AvgRating = null,
                Ads = new List<Ad>(),
                RatingsReceived = new List<UserRating>(),
                UserRatingsPublished = new List<UserRating>(),
                AdRatingsPublished = new List<AdRating>(),
                ReportsAuthored = new List<Report>(),
                Favorites = new List<Favorite>(),
                TransactionsAsBuyer = new List<Transaction>(),
                RefreshTokens = new List<RefreshToken>()
            };

            var seller = new User
            {
                UserId = 2,
                Name = "Regular Seller",
                Email = "seller@example.com",
                Location = "Lisboa, Portugal",
                Password = BCrypt.Net.BCrypt.HashPassword("sellerpass123456789"),
                BirthDate = DateTime.Now.AddYears(-25),
                Phone = "+351 987654321",
                ProfileImage = "seller.jpg",
                IsAdmin = false,
                IsDeleted = false,
                AvgRating = 4.5m,
                Ads = new List<Ad>(),
                RatingsReceived = new List<UserRating>(),
                UserRatingsPublished = new List<UserRating>(),
                AdRatingsPublished = new List<AdRating>(),
                ReportsAuthored = new List<Report>(),
                Favorites = new List<Favorite>(),
                TransactionsAsBuyer = new List<Transaction>(),
                RefreshTokens = new List<RefreshToken>()
            };

            var category1 = new Category
            {
                CategoryId = 1,
                Name = "Eletrónicos",
                Approved = true,
                IsDeleted = false,
                Ads = new List<Ad>()
            };

            var pendingAd1 = new Ad
            {
                AdId = 1,
                Title = "iPhone 15 Pro",
                Description = "Smartphone Apple em excelente estado",
                Price = 800,
                State = AdState.bomEstado,
                Quantity = 1,
                SellerId = 2,
                CategoryId = 1,
                IsTrade = false,
                Restock = false,
                SendingCost = 5,
                Approval = Approval.analise,
                Active = false,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                AvgRating = null,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };

            var pendingAd2 = new Ad
            {
                AdId = 2,
                Title = "Samsung Galaxy S23",
                Description = "Telemóvel Samsung novo na caixa",
                Price = 700,
                State = AdState.novo,
                Quantity = 1,
                SellerId = 2,
                CategoryId = 1,
                IsTrade = false,
                Restock = false,
                SendingCost = 5,
                Approval = Approval.analise,
                Active = false,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                AvgRating = null,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };

            context.Users.AddRange(admin, seller);
            context.Categories.Add(category1);
            context.Ads.AddRange(pendingAd1, pendingAd2);

            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task ITC_AdminApprovesAd_PendingAd_ShouldChangeStateToApproved()
        {
            var adminToken = await LoginUser("admin@example.com", "adminpass123456789");

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

            var pendingAdsResponse = await _client.GetAsync("/api/admin/pendingAds");

            pendingAdsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var pendingAds = await pendingAdsResponse.Content.ReadFromJsonAsync<List<Ad>>();

            pendingAds.Should().NotBeNull();
            pendingAds.Should().HaveCount(2);
            pendingAds.Should().OnlyContain(ad => ad.Approval == Approval.analise);

            var approveResponse = await _client.PutAsync("/api/admin/approve/1", null);

            approveResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var approvedAd = await GetDbContext().Ads.FindAsync(1);

            approvedAd.Should().NotBeNull();
            approvedAd!.Approval.Should().Be(Approval.aprovado);

            var updatedPendingAdsResponse = await _client.GetAsync("/api/admin/pendingAds");
            var updatedPendingAds = await updatedPendingAdsResponse.Content.ReadFromJsonAsync<List<Ad>>();

            updatedPendingAds.Should().HaveCount(1);
            updatedPendingAds!.First().AdId.Should().Be(2);
        }

        #region Helper Methods

        private async Task<string> LoginUser(string email, string password)
        {
            var loginRequest = new LoginRequestDto
            {
                Email = email,
                Password = password
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
            response.EnsureSuccessStatusCode();

            var authResult = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

            return authResult!.AccessToken;
        }

        #endregion
    }
}