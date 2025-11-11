using Backend.Data;
using Backend.Models;
using Backend.Models.Enums;
using Backend.Services;
using Backend.Services.Interfaces;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unitary tests of the methods in TransactionService.
    /// </summary>
    public class TransactionServiceTests : IDisposable
    {
        /// <summary>
        /// The context of the application
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// The transaction service instance to be used in the tests
        /// </summary>
        private readonly ITransactionService _transactionService;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public TransactionServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _transactionService = new TransactionService(_context);

            SeedTestData();
        }

        /// <summary>
        /// Seeds the database with test data
        /// </summary>
        private void SeedTestData()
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

            _context.Users.AddRange(seller, buyer);
            _context.Categories.Add(category1);
            _context.Ads.AddRange(ads);
            _context.Transactions.AddRange(transaction1, transaction2);
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task TC074_GetPurchaseHistory_WithTransactions_ShouldReturnAllPurchases()
        {
            var result = await _transactionService.GetPurchaseHistoryAsync(2);

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().OnlyContain(t => t.Ad.SellerId == 1);
            result.Should().Contain(t => t.State == TransactionState.pendente);
        }

        [Fact]
        public async Task TC076_ConfirmReceived_FromSentState_ShouldUpdateToRecieved()
        {
            var result = await _transactionService.UpdateTransactionStateAsBuyerAsync(
                2,
                2
            );

            result.Should().NotBeNull();
            result!.State.Should().Be(TransactionState.recebido);

            var updatedTransaction = await _context.Transactions.FindAsync(2);
            updatedTransaction!.State.Should().Be(TransactionState.recebido);
        }

        [Fact]
        public async Task TC076_ConfirmReceived_NotBuyer_ShouldThrowUnauthorizedException()
        {
            Func<Task> act = async () => await _transactionService.UpdateTransactionStateAsBuyerAsync(
                1,
                1
            );

            await act.Should().ThrowAsync<UnauthorizedAccessException>()
                .WithMessage("Only the buyer can update the state of the transaction in this stage.");
        }

        [Fact]
        public async Task TC077_GetSalesHistory_WithSales_ShouldReturnAllSales()
        {
            var result = await _transactionService.GetSalesHistoryAsync(1);

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().OnlyContain(t => t.Ad.SellerId == 1);

            result.Should().Contain(t => t.Buyer!.Name == "Buyer");
        }

        [Fact]
        public async Task TC078_SendToWarehouse_FromPendenteState_ShouldUpdateToEnviado()
        {
            var result = await _transactionService.UpdateTransactionStateAsSellerAsync(
                1,
                1
            );

            result.Should().NotBeNull();
            result!.State.Should().Be(TransactionState.enviado);

            var updatedTransaction = await _context.Transactions.FindAsync(1);
            updatedTransaction!.State.Should().Be(TransactionState.enviado);
        }
    }
}