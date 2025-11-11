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
    public class CartControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<Program> _factory;
        private readonly string _dbName;

        public CartControllerTests(WebApplicationFactory<Program> factory)
        {
            _dbName = $"TestDb_Cart_{Guid.NewGuid()}";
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

        private async Task SeedTestData(ApplicationDbContext context)
        {
            var user = new User
            {
                UserId = 1,
                Name = "Test User",
                Email = "testuser@example.com",
                Password = BCrypt.Net.BCrypt.HashPassword("password123"),
                BirthDate = new DateTime(1990, 1, 1),
                Phone = "+351 912345678",
                Location = "Porto, Portugal",
                ProfileImage = "https://via.placeholder.com/150",
                IsAdmin = false,
                IsDeleted = false,
                Ads = new List<Ad>(),
                RatingsReceived = new List<UserRating>(),
                UserRatingsPublished = new List<UserRating>(),
                AdRatingsPublished = new List<AdRating>(),
                ReportsAuthored = new List<Report>(),
                Favorites = new List<Favorite>(),
                TransactionsAsBuyer = new List<Transaction>(),
                RefreshTokens = new List<RefreshToken>()
            };

            var category = new Category
            {
                CategoryId = 1,
                Name = "Electronics",
                Approved = true,
                IsDeleted = false,
                Ads = new List<Ad>()
            };

            var ads = new List<Ad>
            {
                new Ad
                {
                    AdId = 1,
                    CategoryId = 1,
                    SellerId = 1,
                    Title = "iPhone 14 Pro",
                    Price = 1099.99m,
                    Description = "iPhone 14 Pro novo",
                    State = AdState.novo,
                    Quantity = 10,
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
                },
                new Ad
                {
                    AdId = 2,
                    CategoryId = 1,
                    SellerId = 1,
                    Title = "AirPods Pro",
                    Price = 249.99m,
                    Description = "AirPods",
                    State = AdState.novo,
                    Quantity = 5,
                    Restock = false,
                    IsTrade = false,
                    SendingCost = 3.0m,
                    AvgRating = null,
                    Approval = Approval.aprovado,
                    Active = true,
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
            await context.SaveChangesAsync();
        }

        private async Task<string> AuthenticateAsync()
        {
            var loginDto = new
            {
                Email = "testuser@example.com",
                Password = "password123"
            };

            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var loginResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
            Assert.NotNull(loginResult);
            Assert.False(string.IsNullOrEmpty(loginResult.AccessToken));

            return loginResult.AccessToken;
        }

        [Fact]
        public async Task ITC012_CompleteCartFlow_AdProductsToCartAndCheckout_ShouldProcessThePayment()
        {
            var token = await AuthenticateAsync();
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var emptyCart = await _client.GetAsync("/api/cart");
            var cart1 = await emptyCart.Content.ReadFromJsonAsync<CartDto>();

            Assert.Empty(cart1.Items);

            await _client.PostAsJsonAsync("/api/cart/add", new AddToCartDto
            {
                AdId = 1,
                Title = "iPhone 14 Pro",
                Price = 1099.99m,
                Quantity = 1
            });

            var afterAdd = await _client.GetAsync("/api/cart");
            var cart2 = await afterAdd.Content.ReadFromJsonAsync<CartDto>();

            Assert.Single(cart2.Items);
            Assert.Equal(1099.99m, cart2.Total);

            await _client.PostAsync("/api/cart/increment/1", null);

            var afterIncrement = await _client.GetAsync("/api/cart");
            var cart3 = await afterIncrement.Content.ReadFromJsonAsync<CartDto>();

            Assert.Equal(2, cart3.Items[0].Quantity);
            Assert.Equal(2199.98m, cart3.Total);

            await _client.PostAsJsonAsync("/api/cart/add", new AddToCartDto
            {
                AdId = 2,
                Title = "AirPods Pro",
                Price = 249.99m,
                Quantity = 1
            });

            var beforeCheckout = await _client.GetAsync("/api/cart");
            var cart4 = await beforeCheckout.Content.ReadFromJsonAsync<CartDto>();

            Assert.Equal(2, cart4.Items.Count);
            Assert.Equal(3, cart4.TotalItems);
            Assert.Equal(2449.97m, cart4.Total);

            var checkoutDto = new CheckoutDto
            {
                PaymentMethod = PaymentMethod.mbway
            };

            var checkoutResponse = await _client.PostAsJsonAsync("/api/cart/checkout", checkoutDto);

            Assert.Equal(HttpStatusCode.OK, checkoutResponse.StatusCode);

            var checkoutResult = await checkoutResponse.Content.ReadFromJsonAsync<CheckoutResultDto>();

            Assert.NotNull(checkoutResult);
            Assert.True(checkoutResult.Success);
            Assert.Equal("Checkout was successful!", checkoutResult.Message);
            Assert.Equal(3, checkoutResult.TotalItems);
            Assert.Equal(2449.97m, checkoutResult.TotalValue);

            var afterCheckout = await _client.GetAsync("/api/cart");
            var cart5 = await afterCheckout.Content.ReadFromJsonAsync<CartDto>();

            Assert.Empty(cart5.Items);
            Assert.Equal(0m, cart5.Total);

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var transactions = await db.Transactions
                .Where(t => t.BuyerId == 1)
                .ToListAsync();

            Assert.Equal(2, transactions.Count);

            var transaction1 = transactions.First(t => t.AdId == 1);

            Assert.Equal(2, transaction1.Quantity);
            Assert.Equal(2199.98m, transaction1.Value);
            Assert.Equal(TransactionState.pendente, transaction1.State);
            Assert.Equal(PaymentMethod.mbway, transaction1.PaymentMethod);

            var transaction2 = transactions.First(t => t.AdId == 2);

            Assert.Equal(1, transaction2.Quantity);
            Assert.Equal(249.99m, transaction2.Value);
            Assert.Equal(TransactionState.pendente, transaction2.State);
            Assert.Equal(PaymentMethod.mbway, transaction2.PaymentMethod);
        }
    }
}