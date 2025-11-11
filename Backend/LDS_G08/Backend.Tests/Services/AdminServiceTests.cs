using Backend.Data;
using Backend.Models;
using Backend.Models.Enums;
using Backend.Services;
using Backend.Services.Interfaces;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unitary tests of the methods in AdminService.
    /// </summary>
    public class AdminServiceTests : IDisposable
    {
        /// <summary>
        /// The context of the application
        /// </summary>
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Mock of the ad service
        /// </summary>
        private readonly Mock<IAdService> _adServiceMock;

        /// <summary>
        /// The admin service instance to be used in the tests
        /// </summary>
        private readonly IAdminService _adminService;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public AdminServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _adServiceMock = new Mock<IAdService>();
            _adminService = new AdminService(_context, _adServiceMock.Object);

            SeedTestData();
        }

        /// <summary>
        /// Seeds the database with test data
        /// </summary>
        private void SeedTestData()
        {
            var admin = new User
            {
                UserId = 1,
                Name = "Admin User",
                Email = "admin@example.com",
                Location = "Porto, Portugal",
                Password = BCrypt.Net.BCrypt.HashPassword("testpass123456789"),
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
                Password = BCrypt.Net.BCrypt.HashPassword("testpass123456789"),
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

            var userWithTransactions = new User
            {
                UserId = 3,
                Name = "User With History",
                Email = "user@example.com",
                Location = "Braga, Portugal",
                Password = BCrypt.Net.BCrypt.HashPassword("testpass123456789"),
                BirthDate = DateTime.Now.AddYears(-28),
                Phone = "+351 911222333",
                ProfileImage = "user.jpg",
                IsAdmin = false,
                IsDeleted = false,
                AvgRating = 4.8m,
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

            var category2 = new Category
            {
                CategoryId = 2,
                Name = "Vestuário",
                Approved = true,
                IsDeleted = false,
                Ads = new List<Ad>()
            };

            var category3 = new Category
            {
                CategoryId = 3,
                Name = "Livros",
                Approved = true,
                IsDeleted = false,
                Ads = new List<Ad>()
            };

            var pendingCategory = new Category
            {
                CategoryId = 4,
                Name = "Desporto",
                Approved = false,
                IsDeleted = false,
                Ads = new List<Ad>()
            };

            var ad1 = new Ad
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

            var ad2 = new Ad
            {
                AdId = 2,
                Title = "Samsung Galaxy S23",
                Description = "Telemóvel Samsung novo",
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

            var ad3 = new Ad
            {
                AdId = 3,
                Title = "Laptop Dell",
                Description = "Portátil em bom estado",
                Price = 500,
                State = AdState.bomEstado,
                Quantity = 1,
                SellerId = 2,
                CategoryId = 1,
                IsTrade = false,
                Restock = false,
                SendingCost = 10,
                Approval = Approval.aprovado,
                Active = true,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                AvgRating = 4.5m,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };

            var transaction1 = new Transaction
            {
                TransactionId = 1,
                AdId = 3,
                BuyerId = 3,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                Value = 500,
                Quantity = 1,
                State = TransactionState.pendente,
                PaymentMethod = PaymentMethod.mbway,
                Buyer = userWithTransactions,
                Ad = ad3
            };

            userWithTransactions.TransactionsAsBuyer.Add(transaction1);

            _context.Users.AddRange(admin, seller, userWithTransactions);
            _context.Categories.AddRange(category1, category2, category3, pendingCategory);
            _context.Ads.AddRange(ad1, ad2, ad3);
            _context.Transactions.Add(transaction1);
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task TC048_GetAllPendingAds_ShouldReturnPendingAdsList()
        {
            var result = await _adminService.GetAllPendingAds();

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().OnlyContain(ad => ad.Approval == Approval.analise);
            result.Should().Contain(ad => ad.Title == "iPhone 15 Pro");
            result.Should().Contain(ad => ad.Title == "Samsung Galaxy S23");
        }

        [Fact]
        public async Task TC050_ApproveAd_ShouldUpdateToApproved()
        {
            var result = await _adminService.ApproveAdAsync(1);

            result.Should().BeTrue();

            var updatedAd = await _context.Ads.FindAsync(1);
            updatedAd.Should().NotBeNull();
            updatedAd!.Approval.Should().Be(Approval.aprovado);
        }

        [Fact]
        public async Task TC051_RejectAd_AdWithTransactions_ShouldMarkAsRejectedAndInactive()
        {
            _adServiceMock.Setup(s => s.hasTransactions(3))
                .ReturnsAsync(true);

            var result = await _adminService.RejectAdAsync(3);

            result.Should().BeTrue();

            var updatedAd = await _context.Ads.FindAsync(3);
            updatedAd.Should().NotBeNull();
            updatedAd!.Approval.Should().Be(Approval.rejeitado);
            updatedAd.Active.Should().BeFalse();
        }

        [Fact]
        public async Task TC052_CreateCategory_ValidName_ShouldCreateCategory()
        {
            var result = await _adminService.CreateCategory("Eletrónica");

            result.Should().NotBeNull();
            result.Name.Should().Be("Eletrónica");
            result.Approved.Should().BeTrue();
            result.IsDeleted.Should().BeFalse();

            var categoryInDb = await _context.Categories.FindAsync(result.CategoryId);
            categoryInDb.Should().NotBeNull();
            categoryInDb!.Name.Should().Be("Eletrónica");
        }

        [Fact]
        public async Task TC053_UpdateCategory_ShouldUpdateName()
        {
            var category = await _context.Categories.FindAsync(2);
            category!.Name = "Moda e Vestuário";

            var result = await _adminService.UpdateCategory(category.CategoryId, category.Name);

            result.Should().NotBeNull();
            result.Name.Should().Be("Moda e Vestuário");

            var updatedCategory = await _context.Categories.FindAsync(2);
            updatedCategory!.Name.Should().Be("Moda e Vestuário");
        }

        [Fact]
        public async Task TC054_DeleteCategory_ExistingCategory_ShouldRemoveCategory()
        {
            await _adminService.DeleteCategory(3);

            var deletedCategory = await _context.Categories.FindAsync(3);
            deletedCategory.Should().BeNull();
        }

        [Fact]
        public async Task TC066_GetPendingCategorySuggestions_ShouldReturnList()
        {
            var result = await _adminService.GetPendingCategorySuggestions();

            result.Should().NotBeNull();
            result.Should().HaveCount(1);
            result.Should().OnlyContain(c => !c.Approved);
            result.First().Name.Should().Be("Desporto");
        }

        [Fact]
        public async Task TC067_ApproveCategory_WithNewName_ShouldUpdateNameAndApprove()
        {
            var result = await _adminService.ApproveCategory(4, "Desporto e Lazer");

            result.Should().NotBeNull();
            result.Name.Should().Be("Desporto e Lazer");
            result.Approved.Should().BeTrue();

            var updatedCategory = await _context.Categories.FindAsync(4);
            updatedCategory!.Name.Should().Be("Desporto e Lazer");
            updatedCategory.Approved.Should().BeTrue();
        }

        [Fact]
        public async Task TC059_DeleteUser_UserWithTransactions_ShouldMarkAsDeleted()
        {
            var result = await _adminService.DeleteUser(3);

            result.Should().BeTrue();

            var user = await _context.Users.FindAsync(3);
            user.Should().NotBeNull();
            user!.IsDeleted.Should().BeTrue();
        }

        [Fact]
        public async Task GetCategoryById_ExistingCategory_ShouldReturnCategory()
        {
            var result = await _adminService.GetCategoryById(1);

            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.Name.Should().Be("Eletrónicos");
        }

        [Fact]
        public async Task GetAllCategories_ShouldReturnAllCategories()
        {
            var result = await _adminService.GetAllCategories();

            result.Should().NotBeNull();
            result.Should().HaveCount(4);
            result.Should().Contain(c => c.Name == "Eletrónicos");
            result.Should().Contain(c => c.Name == "Vestuário");
            result.Should().Contain(c => c.Name == "Livros");
            result.Should().Contain(c => c.Name == "Desporto");
        }
    }
}