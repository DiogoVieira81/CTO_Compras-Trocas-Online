using Backend.Data;
using Backend.Models;
using Backend.Models.Enums;
using Backend.Services;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unitary tests of the methods in ReviewService.
    /// </summary>
    public class ReviewServiceTests
    {
        /// <summary>
        /// The context of the application
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// A mock for the chat service, to allow the checking of review conditions
        /// </summary>
        private readonly Mock<IChatService> _mockChatService;

        /// <summary>
        /// The review service instance to be used in the tests
        /// </summary>
        private readonly ReviewService _reviewService;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public ReviewServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _mockChatService = new Mock<IChatService>();
            _reviewService = new ReviewService(_context, _mockChatService.Object);
        }

        private User CreateUser(int userId, string name = "TestUser", decimal avgRating = 0)
        {
            return new User
            {
                UserId = userId,
                Name = name,
                Email = $"{name.ToLower()}@example.com",
                Password = BCrypt.Net.BCrypt.HashPassword("123"),
                ProfileImage = "https://img.com/alice.png",
                BirthDate = new DateTime(1998, 6, 15),
                Phone = $"+351 912345678",
                Location = "Lisboa, Portugal",
                AvgRating = avgRating,
                IsAdmin = false,
                IsDeleted = false,
                Ads = [ ],
                RatingsReceived = new List<UserRating>(),
                UserRatingsPublished = [ ],
                AdRatingsPublished = [ ],
                ReportsAuthored = [ ],
                Favorites = [ ],
                TransactionsAsBuyer = [ ],
                RefreshTokens = [ ]
            };
        }

        private Ad CreateAd(int adId, int sellerId, decimal avgRating = 0)
        {
            return new Ad
            {
                AdId = adId,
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
                AvgRating = avgRating,
                Approval = Approval.aprovado,
                Active = true,
                CreatedAt = DateTime.UtcNow,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };
        }

        private Transaction CreateTransaction(int transactionId, User buyer, Ad ad)
        {
            return new Transaction
            {
                TransactionId = transactionId,
                BuyerId = buyer.UserId,
                Buyer = buyer,
                AdId = ad.AdId,
                Ad = ad,
                CreatedAt = DateTime.UtcNow,
                Value = 100,
                Quantity = 1,
                State = TransactionState.recebido,
                PaymentMethod = PaymentMethod.mbway
            };
        }

        private AdRating CreateAdRating(int adId, int raterId, int rating = 5, string comment = "Good product.")
        {
            return new AdRating
            {
                AdId = adId,
                RaterId = raterId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            };
        }

        private UserRating CreateUserRating(int raterId, int ratedId, int rating = 5, string comment = "Great seller!")
        {
            return new UserRating
            {
                RaterId = raterId,
                RatedId = ratedId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            };
        }

        private async Task SeedDatabase(params object[ ] entities)
        {
            foreach (var entity in entities)
            {
                _context.Add(entity);
            }
            await _context.SaveChangesAsync();
        }

        [Fact]
        public async Task TC113_AddAdRating_ShouldSucceed_WhenUserHasPurchasedAd()
        {
            var seller = CreateUser(1, "Seller");
            var buyer = CreateUser(2, "Buyer");
            var ad = CreateAd(1, seller.UserId);

            await SeedDatabase(seller, buyer, ad);

            var transaction = CreateTransaction(1, buyer, ad);
            await SeedDatabase(transaction);

            var rating = CreateAdRating(ad.AdId, buyer.UserId, 5);

            var result = await _reviewService.AddAdRating(rating);

            Assert.NotNull(result);
            Assert.Equal(5, result.Rating);
            Assert.Equal(buyer.UserId, result.RaterId);
            Assert.Equal(ad.AdId, result.AdId);

            var updatedAd = await _context.Ads.FindAsync(ad.AdId);

            if (updatedAd == null)
            {
                throw new ArgumentNullException(nameof(updatedAd));
            }
            Assert.Equal(5.0m, updatedAd.AvgRating);
        }

        [Fact]
        public async Task TC115_AddAdRating_ShouldThrowException_WhenUserHasNotPurchasedAd()
        {
            var seller = CreateUser(1, "Seller");
            var user = CreateUser(2, "User");
            var ad = CreateAd(1, seller.UserId);

            await SeedDatabase(seller, user, ad);

            var rating = CreateAdRating(ad.AdId, user.UserId, 5);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _reviewService.AddAdRating(rating)
            );
        }

        [Fact]
        public async Task TC116_AddUserRating_ShouldSucceed_WhenUsersHaveInteracted()
        {
            var rater = CreateUser(1, "Rater");
            var rated = CreateUser(2, "Rated");

            await SeedDatabase(rater, rated);

            _mockChatService.Setup(c => c.GetChatHistoryAsync(rater.UserId, rated.UserId, It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(new List<ChatMessageDto>
                {
                    new ChatMessageDto("1", rater.UserId, rated.UserId, "Hello", 1000, true),
                    new ChatMessageDto("2", rated.UserId, rater.UserId, "Hi there", 2000, true)
                });

            var rating = CreateUserRating(rater.UserId, rated.UserId, 5);

            var result = await _reviewService.AddUserRating(rating);

            Assert.NotNull(result);
            Assert.Equal(5, result.Rating);
            Assert.Equal(rater.UserId, result.RaterId);
            Assert.Equal(rated.UserId, result.RatedId);

            var updatedUser = await _context.Users.FindAsync(rated.UserId);

            if (updatedUser == null)
            {
                throw new ArgumentNullException(nameof(updatedUser));
            }

            Assert.Equal(5.0m, updatedUser.AvgRating);
        }

        [Fact]
        public async Task TC118_AddUserRating_ShouldThrowException_WhenUsersHaveNotInteracted()
        {
            var rater = CreateUser(1, "Rater");
            var rated = CreateUser(2, "Rated");

            await SeedDatabase(rater, rated);

            _mockChatService.Setup(c => c.GetChatHistoryAsync(rater.UserId, rated.UserId, It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(new List<ChatMessageDto>());

            var rating = CreateUserRating(rater.UserId, rated.UserId, 5);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _reviewService.AddUserRating(rating)
            );
        }

        [Fact]
        public async Task TC125_GetUserReviews_ShouldReturnAllReviews_WhenUserExists()
        {
            var rated = CreateUser(1, "Rated");
            var rater1 = CreateUser(2, "Rater1");
            var rater2 = CreateUser(3, "Rater2");

            await SeedDatabase(rated, rater1, rater2);

            var rating1 = CreateUserRating(rater1.UserId, rated.UserId, 4);
            var rating2 = CreateUserRating(rater2.UserId, rated.UserId, 5);

            await _context.UserRatings.AddRangeAsync(rating1, rating2);
            await _context.SaveChangesAsync();

            var result = await _reviewService.GetUserReviews(rated.UserId);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }
    }
}