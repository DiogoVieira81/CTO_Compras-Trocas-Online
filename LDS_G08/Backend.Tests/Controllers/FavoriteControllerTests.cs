using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Json;


namespace Backend.Tests.Controllers
{
    public class FavoriteControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<Program> _factory;
        private readonly string _dbName;

        public FavoriteControllerTests(WebApplicationFactory<Program> factory)
        {
            _dbName = $"TestDb_Favorites_Shared_{Guid.NewGuid()}";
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
                        options.UseInMemoryDatabase(_dbName);
                    });
                });
            });

            SeedDatabase();
            _client = _factory.CreateClient();
        }

        private void SeedDatabase()
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            SeedTestData(db).GetAwaiter().GetResult();
        }

        private ApplicationDbContext GetDbContext()
        {
            var scope = _factory.Services.CreateScope();
            return scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        }

        private async Task SeedTestData(ApplicationDbContext context)
        {
            var user = new User
            {
                UserId = 1,
                Name = "João Silva",
                Email = $"joaosilva@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("passforte"),
                BirthDate = new DateTime(1998, 6, 15),
                Phone = $"+351 912345678",
                Location = "Lisboa, Portugal",
                ProfileImage = "https://via.placeholder.com/151",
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

            var category = new Category
            {
                CategoryId = 1,
                Name = "João Silva",
                Approved = true,
                IsDeleted = false,

                Ads = [ ]
            };

            var ads = new List<Ad>
            {
                new Ad {
                    AdId = 1,
                    CategoryId = 1,
                    SellerId = 1,
                    Title = "teste",
                    Price = 100,
                    Description = "Descrição de teste",
                    State = AdState.novo,
                    Quantity = 1,
                    Restock = false,
                    IsTrade = false,
                    SendingCost = 5.0m,
                    Approval = Approval.aprovado,
                    Active = true,
                    AvgRating = null,
                    CreatedAt = DateTime.UtcNow,
                    Images = new List<ImageAd>(),
                    Reports = new List<Report>(),
                    FavoritedBy = new List<Favorite>(),
                    AdRatings = new List<AdRating>(),
                    Transactions = new List<Transaction>()
                },
                new Ad
                {
                    AdId = 2,
                    CategoryId = 1,
                    SellerId = 1,
                    Title = "teste2",
                    Price = 100,
                    Description = "Descrição de teste",
                    State = AdState.novo,
                    Quantity = 1,
                    Restock = false,
                    IsTrade = false,
                    SendingCost = 5.0m,
                    Approval = Approval.aprovado,
                    Active = true,
                    AvgRating = null,
                    CreatedAt = DateTime.UtcNow,
                    Images = new List<ImageAd>(),
                    Reports = new List<Report>(),
                    FavoritedBy = new List<Favorite>(),
                    AdRatings = new List<AdRating>(),
                    Transactions = new List<Transaction>()
                }
            };

            context.Categories.Add(category);
            context.Users.Add(user);
            context.Ads.AddRange(ads);
            context.Favorites.Add(new Favorite { UserId = 1, AdId = 1 });
            context.Favorites.Add(new Favorite { UserId = 1, AdId = 2 });
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task ITC024_DeleteAd_ShouldRemoveAssociatedFavorites_WithAuthentication()
        {
            using (var verificationDb = GetDbContext())
            {
                var adExists = await verificationDb.Ads.AnyAsync(a => a.AdId == 1);
                Assert.True(adExists, "O anúncio 1 deveria existir antes do teste");

                var favCount = await verificationDb.Favorites.CountAsync(f => f.AdId == 1);
                Assert.Equal(1, favCount);

                Console.WriteLine($"Before test - Ad 1 exists: {adExists}, Favorites for ad 1: {favCount}");
            }

            var loginDto = new
            {
                Email = "joaosilva@gmail.com",
                Password = "passforte"
            };

            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var loginResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();

            Assert.NotNull(loginResult);
            Assert.False(string.IsNullOrEmpty(loginResult.AccessToken));

            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginResult.AccessToken);

            var getBeforeDelete = await _client.GetAsync("/api/ad/1");
            if (getBeforeDelete.StatusCode != HttpStatusCode.OK)
            {
                using var debugDb = GetDbContext();
                var allAds = await debugDb.Ads.Select(a => new { a.AdId, a.Title }).ToListAsync();

                Console.WriteLine($"Available ads: {string.Join(", ", allAds)}");

                var errorContent = await getBeforeDelete.Content.ReadAsStringAsync();
                throw new Exception($"GET /api/ad/1 falhou: {getBeforeDelete.StatusCode} - {errorContent}. Available ads: {string.Join(", ", allAds)}");
            }

            var response = await _client.DeleteAsync("/api/ad/1");

            if (response.StatusCode != HttpStatusCode.NoContent)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"DELETE falhou: {response.StatusCode} - {errorContent}");
            }

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            using (var db = GetDbContext())
            {
                var adExists = await db.Ads.AnyAsync(a => a.AdId == 1);

                Assert.False(adExists, "O anúncio deveria ter sido eliminado");

                var favCount = await db.Favorites.CountAsync(f => f.AdId == 1);

                Assert.Equal(0, favCount);
            }
        }
    }
}