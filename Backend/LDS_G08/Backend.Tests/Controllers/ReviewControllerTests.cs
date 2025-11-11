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
    public class ReviewControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public ReviewControllerTests(WebApplicationFactory<Program> factory)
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
                        options.UseInMemoryDatabase("IntegrationTestDb");
                    });
                });
            });
        }

        [Fact]
        public async Task ITC006_AddAdReview_ShouldReturnCreated_WhenUserPurchasedAd()
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var client = _factory.CreateClient();

            var sellerRequest = new RegisterRequestDto
            {
                Name = "Seller",
                Email = "seller@example.com",
                Password = "password123",
                BirthDate = new DateTime(1990, 1, 1),
                Phone = "+351 911111111",
                Location = "Lisboa, Portugal",
                ProfileImage = "https://img.com/alice.png"
            };

            var buyerRequest = new RegisterRequestDto
            {
                Name = "Buyer",
                Email = "buyer@example.com",
                Password = "password123",
                BirthDate = new DateTime(1995, 1, 1),
                Phone = "+351 922222222",
                Location = "Porto, Portugal",
                ProfileImage = "https://img.com/alice.png"
            };

            var sellerResponse = await client.PostAsJsonAsync("/api/auth/register", sellerRequest);
            var buyerResponse = await client.PostAsJsonAsync("/api/auth/register", buyerRequest);

            var sellerResult = await sellerResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
            var buyerResult = await buyerResponse.Content.ReadFromJsonAsync<AuthResponseDto>();

            var sellerId = (await db.Users.FirstAsync(u => u.Email == sellerRequest.Email)).UserId;
            var buyerId = (await db.Users.FirstAsync(u => u.Email == buyerRequest.Email)).UserId;

            var ad = new Ad
            {
                AdId = 1,
                CategoryId = 1,
                SellerId = sellerId,
                Title = "Test Ad",
                Price = 100,
                Description = "Descrição de teste",
                State = AdState.novo,
                Quantity = 1,
                Restock = false,
                IsTrade = false,
                SendingCost = 5.0m,
                AvgRating = 0,
                Approval = Approval.aprovado,
                Active = true,
                CreatedAt = DateTime.UtcNow,
                Images = [ ],
                Reports = [ ],
                FavoritedBy = [ ],
                AdRatings = [ ],
                Transactions = [ ]
            };

            var transaction = new Transaction
            {
                TransactionId = 1,
                BuyerId = buyerId,
                Buyer = await db.Users.FindAsync(buyerId) ?? null,
                AdId = ad.AdId,
                Ad = ad,
                CreatedAt = DateTime.UtcNow,
                Value = 100,
                Quantity = 1,
                State = TransactionState.recebido,
                PaymentMethod = PaymentMethod.mbway
            };

            db.Ads.Add(ad);
            db.Transactions.Add(transaction);
            await db.SaveChangesAsync();

            client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", buyerResult!.AccessToken);

            var review = new AdRating
            {
                AdId = ad.AdId,
                RaterId = buyerId,
                Rating = 5,
                Comment = "Excelente produto!",
                CreatedAt = DateTime.UtcNow
            };

            var response = await client.PostAsJsonAsync("/api/review/ad", review);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var createdReview = await response.Content.ReadFromJsonAsync<AdRating>();

            Assert.NotNull(createdReview);
            Assert.Equal(5, createdReview.Rating);

            var storedReview = await db.AdRatings.FirstOrDefaultAsync(r => r.AdId == ad.AdId);

            Assert.NotNull(storedReview);
            Assert.Equal(buyerId, storedReview.RaterId);
        }
    }
}