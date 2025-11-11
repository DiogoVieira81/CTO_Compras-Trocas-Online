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
    public class TransactionControllerTests : IClassFixture<WebApplicationFactory<Program>>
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
        public TransactionControllerTests(WebApplicationFactory<Program> factory)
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

        private static Task SeedTestData(ApplicationDbContext context)
        {
            var seller = new User
            {
                UserId = 1,
                Name = "Seller",
                Email = "seller@example.com",
                Location = "Porto, Portugal",
                Password = BCrypt.Net.BCrypt.HashPassword("testpass123456789"),
                BirthDate = DateTime.Now.AddYears(-25),
                Phone = "+351 987654321",
                ProfileImage = "test.jpg",
                IsAdmin = false,
                AvgRating = null,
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

            var buyer = new User
            {
                UserId = 2,
                Name = "Buyer",
                Email = "buyer@example.com",
                Location = "Terceira, Açores, Portugal",
                Password = BCrypt.Net.BCrypt.HashPassword("testpass123456789"),
                BirthDate = DateTime.Now.AddYears(-25),
                Phone = "+351 987987987",
                ProfileImage = "test.jpg",
                IsAdmin = false,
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

            var category1 = new Category
            {
                CategoryId = 1,
                Name = "Eletrónicos",
                Approved = true,
                IsDeleted = false,

                Ads = new List<Ad>()
            };

            var ad1 = new Ad
            {
                AdId = 1,
                Title = "iPhone 17 Pro",
                Description = "Smartphone Apple em excelente estado",
                Price = 500,
                State = AdState.bomEstado,
                Quantity = 1,
                SellerId = 1,
                CategoryId = 1,
                IsTrade = false,
                Restock = false,
                SendingCost = 5,
                Approval = Approval.aprovado,
                Active = true,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                AvgRating = 4.5m,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };

            var ad2 = new Ad
            {
                AdId = 2,
                Title = "Samsung Galaxy S21",
                Description = "Telemóvel Samsung novo na caixa selada",
                Price = 600,
                State = AdState.novo,
                Quantity = 1,
                SellerId = 1,
                CategoryId = 1,
                IsTrade = true,
                Restock = false,
                SendingCost = 5,
                Approval = Approval.aprovado,
                Active = true,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                AvgRating = 5.0m,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };

            var ads = new List<Ad>
            {
                ad1,
                ad2,
            };

            var transaction1 = new Transaction
            {
                TransactionId = 1,
                AdId = 1,
                CreatedAt = DateTime.UtcNow,
                Value = 500,
                Quantity = 1,
                State = TransactionState.pendente,
                PaymentMethod = PaymentMethod.mbway,
                Buyer = buyer,
                Ad = ad1
            };

            var transaction2 = new Transaction
            {
                TransactionId = 2,
                AdId = 2,
                CreatedAt = DateTime.UtcNow,
                Value = 600,
                Quantity = 1,
                State = TransactionState.enviado,
                PaymentMethod = PaymentMethod.mbway,
                Buyer = buyer,
                Ad = ad2
            };

            context.Users.AddRange(seller, buyer);
            context.Categories.Add(category1);
            context.Ads.AddRange(ads);
            context.Transactions.AddRange(transaction1, transaction2);
            context.SaveChanges();
            return Task.CompletedTask;
        }

        [Fact]
        public async Task ITC016_SellerConfirmsSend_BuyerConfirmsReceived_ShouldCompleteTransaction()
        {
            var sellerToken = await LoginUser("seller@example.com", "testpass123456789");
            var buyerToken = await LoginUser("buyer@example.com", "testpass123456789");

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sellerToken);

            var transaction = await _client.GetAsync("/api/transaction/1");
            transaction.StatusCode.Should().Be(HttpStatusCode.OK);

            var updateStateAsSeller = await _client.PatchAsync("api/transaction/1/order-seller-confirmation", null);
            updateStateAsSeller.StatusCode.Should().Be(HttpStatusCode.OK);

            var sellerResult = await updateStateAsSeller.Content.ReadFromJsonAsync<TransactionDTO>();
            sellerResult.Should().NotBeNull();
            sellerResult!.State.Should().Be(TransactionState.enviado);

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", buyerToken);

            var updateStateAsBuyer = await _client.PatchAsync("api/transaction/1/order-buyer-confirmation", null);
            updateStateAsBuyer.StatusCode.Should().Be(HttpStatusCode.OK);

            var buyerResult = await updateStateAsBuyer.Content.ReadFromJsonAsync<TransactionDTO>();
            buyerResult.Should().NotBeNull();
            buyerResult!.State.Should().Be(TransactionState.recebido);

            var finalTransaction = await GetDbContext().Transactions.FindAsync(1);
            finalTransaction!.State.Should().Be(TransactionState.recebido);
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