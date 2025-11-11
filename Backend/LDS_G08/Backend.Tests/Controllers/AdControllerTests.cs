using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Backend.Tests.Controllers
{
    /// <summary>
    /// Integration tests to the methods in AdController.
    /// </summary>
    public class AdControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        /// <summary>
        /// The object that allows the sending and recieving of HTTP requests and responses
        /// </summary>
        private readonly HttpClient _client;

        /// <summary>
        /// The object that creates the environment for the execution of integration tests
        /// </summary>
        private readonly WebApplicationFactory<Program> _factory;

        /// <summary>
        /// The name of the inMemory database
        /// </summary>
        private readonly string _dbName;

        /// <summary>
        /// Constructor method to inicialize de variables needed for the propper execution of the tests
        /// </summary>
        /// <remarks>
        /// Clears the existing DBContext associated with the SQL database and inicializes an InMemory database for the tests
        /// </remarks>
        /// <param name="factory">Allows the execution of end to end integration tests</param>
        public AdControllerTests(WebApplicationFactory<Program> factory)
        {
            _dbName = $"TestDb_Ads_{Guid.NewGuid()}";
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
                Email = "joaosilva@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("passforte"),
                BirthDate = new DateTime(1998, 6, 15),
                Phone = "+351 912345678",
                Location = "Lisboa, Portugal",
                ProfileImage = "https://via.placeholder.com/151",
                IsAdmin = true,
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
                Name = "Eletrónicos",
                Approved = true,
                IsDeleted = false,
                Ads = [ ]
            };

            var ad = new Ad
            {
                AdId = 1,
                CategoryId = 1,
                SellerId = 1,
                Title = "iPhone 13 Pro",
                Price = 800,
                Description = "iPhone em excelente estado",
                State = AdState.bomEstado,
                Quantity = 1,
                Restock = false,
                IsTrade = false,
                SendingCost = 5.0m,
                AvgRating = null,
                Approval = Approval.aprovado,
                Active = true,
                CreatedAt = DateTime.UtcNow,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };

            context.Categories.Add(category);
            context.Users.Add(user);
            context.Ads.Add(ad);
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task ITC01_CreateAd_WithAuthenticatedUser_ShouldCreateNewAd()
        {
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

            var createAdDto = new CreateAdDto
            {
                Title = "MacBook Pro 2023",
                Description = "MacBook em perfeito estado",
                Price = 1500,
                Quantity = 1,
                CategoryId = 1,
                IsTrade = false,
                Restock = false,
                SendingCost = 10.0m
            };

            var response = await _client.PostAsJsonAsync("/api/ad", createAdDto);

            if (response.StatusCode != HttpStatusCode.Created)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"POST falhou: {response.StatusCode} - {errorContent}");
            }

            var createdAd = await response.Content.ReadFromJsonAsync<Ad>();

            Assert.NotNull(createdAd);
            Assert.Equal("MacBook Pro 2023", createdAd.Title);
            Assert.Equal(1500, createdAd.Price);
            Assert.Equal(1, createdAd.SellerId);

            using (var db = GetDbContext())
            {
                var adExists = await db.Ads.AnyAsync(a => a.Title == "MacBook Pro 2023");

                Assert.True(adExists, "O anúncio deveria existir na base de dados");

                var ad = await db.Ads.FirstOrDefaultAsync(a => a.Title == "MacBook Pro 2023");

                Assert.NotNull(ad);
                Assert.Equal(1500, ad.Price);
                Assert.Equal(1, ad.SellerId);
            }
        }

        [Fact]
        public async Task ITC020_MultipleSearchesWithAndWithoutParameters_ShouldReturnCorrectAds()
        {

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

            var createAdDto1 = new CreateAdDto
            {
                Title = "Samsung Galaxy S23",
                Description = "Telemóvel novo",
                Price = 600,
                Quantity = 1,
                CategoryId = 1,
                IsTrade = false,
                Restock = false,
                SendingCost = 10.0m
            };

            var createAdDto2 = new CreateAdDto
            {
                Title = "iPad Air",
                Description = "Tablet em bom estado",
                Price = 450,
                Quantity = 1,
                CategoryId = 1,
                IsTrade = true,
                Restock = false,
                SendingCost = 7.0m
            };

            await _client.PostAsJsonAsync("/api/ad", createAdDto1);
            await _client.PostAsJsonAsync("/api/ad", createAdDto2);

            using (var db = GetDbContext())
            {
                var adExists = await db.Ads.AnyAsync(a => a.Title == "Samsung Galaxy S23");

                Assert.True(adExists, "O anúncio deveria existir na base de dados");

                var ad = await db.Ads.FirstOrDefaultAsync(a => a.Title == "Samsung Galaxy S23");

                Assert.NotNull(ad);
                Assert.Equal(600, ad.Price);
                Assert.Equal(1, ad.SellerId);

                var adExists2 = await db.Ads.AnyAsync(a => a.Title == "iPad Air");

                Assert.True(adExists, "O anúncio deveria existir na base de dados");

                var ad2 = await db.Ads.FirstOrDefaultAsync(a => a.Title == "iPad Air");

                Assert.NotNull(ad2);
                Assert.Equal(450, ad2.Price);
                Assert.Equal(1, ad2.SellerId);
            }

            var response = await _client.GetAsync("/api/ad/search?keyword=samsung&minPrice=500&maxPrice=700");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<SearchAdResultDTO>();

            Assert.NotNull(result);
            Assert.True(result.TotalCount > 0, "Deveria encontrar pelo menos um anúncio");
            Assert.Contains(result.Ads, a => a.Title.Contains("Samsung"));

            var allAdsResponse = await _client.GetAsync("/api/ad/search");

            Assert.Equal(HttpStatusCode.OK, allAdsResponse.StatusCode);

            var allAdsResult = await allAdsResponse.Content.ReadFromJsonAsync<SearchAdResultDTO>();

            Assert.NotNull(allAdsResult);
            Assert.True(allAdsResult.TotalCount >= 3, "Deveria retornar todos os anúncios");
        }

        [Fact]
        public async Task IT021_ApproveCategory_ShouldReflectChangesInAdCategory()
        {
            var loginDto = new
            {
                Email = "joaosilva@gmail.com",
                Password = "passforte"
            };

            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var loginResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();

            Assert.NotNull(loginResult);

            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginResult.AccessToken);

            var createAdDto = new CreateAdDto
            {
                Title = "Produto Teste",
                Description = "Descrição do produto",
                Price = 100,
                Quantity = 1,
                CategoryId = 0,
                IsTrade = false,
                Restock = false,
                SendingCost = 5.0m
            };

            var createResponse = await _client.PostAsJsonAsync("/api/ad?suggestedCategoryName=Categoria", createAdDto);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var createdAd = await createResponse.Content.ReadFromJsonAsync<Ad>();

            Assert.NotNull(createdAd);
            Assert.NotNull(createdAd.Category);

            var categoryId = createdAd.Category.CategoryId;

            var approveRequest = new { NewName = "Nova Categoria" };
            var approveResponse = await _client.PutAsJsonAsync($"/api/Admin/approve-category/{categoryId}", approveRequest);

            Assert.Equal(HttpStatusCode.OK, approveResponse.StatusCode);

            using (var db = GetDbContext())
            {
                var updatedAd = await db.Ads
                    .Include(a => a.Category)
                    .FirstOrDefaultAsync(a => a.AdId == createdAd.AdId);

                Assert.NotNull(updatedAd);
                Assert.NotNull(updatedAd.Category);
                Assert.Equal("Nova Categoria", updatedAd.Category.Name);
                Assert.True(updatedAd.Category.Approved);
            }
        }

        [Fact]
        public async Task ITC022_FullWorkflow_CreateWithCategorySuggestionAndApproval()
        {
            var loginDto = new
            {
                Email = "joaosilva@gmail.com",
                Password = "passforte"
            };

            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var loginResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();

            Assert.NotNull(loginResult);

            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginResult.AccessToken);

            var createAdDto = new CreateAdDto
            {
                Title = "Nintendo 64",
                Description = "Console vintage anos 90",
                Price = 200.00m,
                Quantity = 1,
                CategoryId = 0,
                IsTrade = false,
                Restock = false,
                SendingCost = 10.0m
            };

            var createResponse = await _client.PostAsJsonAsync(
                "/api/ad?suggestedCategoryName=Gaming Retro",
                createAdDto
            );

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var responseContent = await createResponse.Content.ReadAsStringAsync();
            var createdAd = await createResponse.Content.ReadFromJsonAsync<Ad>();

            Assert.NotNull(createdAd);
            Assert.NotNull(createdAd.Category);

            var adId = createdAd.AdId;
            var categoryId = createdAd.Category.CategoryId;

            var pendingResponse = await _client.GetAsync("/api/Admin/pending-suggestions");

            Assert.Equal(HttpStatusCode.OK, pendingResponse.StatusCode);

            var pendingContent = await pendingResponse.Content.ReadAsStringAsync();

            Assert.Contains("Gaming Retro", pendingContent);

            var approveRequest = new { NewName = "Consolas Retro" };
            var approveResponse = await _client.PutAsJsonAsync(
                $"/api/Admin/approve-category/{categoryId}",
                approveRequest
            );

            Assert.Equal(HttpStatusCode.OK, approveResponse.StatusCode);

            var pendingAfterResponse = await _client.GetAsync("/api/Admin/pending-suggestions");
            var pendingAfterContent = await pendingAfterResponse.Content.ReadAsStringAsync();

            Assert.Equal("[]", pendingAfterContent);

            var adResponse = await _client.GetAsync($"/api/ad/{adId}");

            Assert.Equal(HttpStatusCode.OK, adResponse.StatusCode);

            var adContent = await adResponse.Content.ReadAsStringAsync();

            Assert.Contains("Consolas Retro", adContent);

            var updatedAd = await adResponse.Content.ReadFromJsonAsync<Ad>();

            Assert.NotNull(updatedAd);
            Assert.NotNull(updatedAd.Category);
            Assert.Equal("Consolas Retro", updatedAd.Category.Name);
            Assert.True(updatedAd.Category.Approved);
        }
    }
}