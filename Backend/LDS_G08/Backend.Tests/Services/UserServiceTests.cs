using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services;
using Backend.Services.Interfaces;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unitary tests of the methods in UserService.
    /// </summary>
    public class UserServiceTests : IDisposable
    {
        /// <summary>
        /// The context of the application
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Mock of the ad service
        /// </summary>
        private readonly Mock<IAdService> _adServiceMock;

        /// <summary>
        /// The user service instance to be used in the tests
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public UserServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _adServiceMock = new Mock<IAdService>();
            _userService = new UserService(_context, _adServiceMock.Object);

            SeedTestData();
        }

        /// <summary>
        /// Seeds the database with test data
        /// </summary>
        private void SeedTestData()
        {
            var user = new User
            {
                UserId = 1,
                Name = "Test User",
                Email = "test@example.com",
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

            var category1 = new Category
            {
                CategoryId = 1,
                Name = "Eletrónicos",
                Approved = true,
                IsDeleted = false,

                Ads = new List<Ad>()
            };

            var ads = new List<Ad>
            {
                new Ad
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
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    AvgRating = 4.5m,
                    Approval = Approval.aprovado,
                    Active = true,
                    Images = new List<ImageAd>(),
                    Reports = new List<Report>(),
                    FavoritedBy = new List<Favorite>(),
                    AdRatings = new List<AdRating>(),
                    Transactions = new List<Transaction>()
                },
                new Ad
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
                },
            };

            _context.Users.Add(user);
            _context.Categories.Add(category1);
            _context.Ads.AddRange(ads);
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task TC072_UpdatePersonalData_ShouldReturnUpdatedData()
        {
            var request = new UpdateUserDTO
            {
                Name = "João Silva",
                Phone = "+351 919191919",
                Location = "Azurém, Guimarães, Portugal",
                ProfileImage = "newProfileImage.jpg"
            };

            var result = await _userService.UpdateProfileAsync(1, request);

            result.Should().NotBeNull();
            result.UserId.Should().BeGreaterThan(0);
            result.Name.Should().Be("João Silva");
            result.Email.Should().Be("test@example.com");
            result.Phone.Should().Be("+351 919191919");
            result.Location.Should().Be("Azurém, Guimarães, Portugal");
            result.ProfileImage.Should().Be("newProfileImage.jpg");
        }

        [Fact]
        public async Task TC073_UpdatePhoneNumber_AlreadyExists_ShouldThrowInvalidOperationException()
        {
            var exampleUser = new User
            {
                UserId = 2,
                Name = "Example User",
                Email = "example@example.com",
                Location = "Porto, Portugal",
                Password = "testpass123456789",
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

            _context.Users.Add(exampleUser);
            await _context.SaveChangesAsync();

            var request = new UpdateUserDTO
            {
                Phone = "+351 987987987"
            };

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _userService.UpdateProfileAsync(1, request)
            );

            exception.Message.Should().Contain("This phone number is already registered");
        }

        [Fact]
        public async Task TC079_GetMyAds_ShouldReturnAdsList()
        {
            var result = await _userService.GetUserAdsAsync(1);

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().OnlyContain(a => a.SellerId == 1);
            result.Select(a => a.Title).Should().Contain(["iPhone 17 Pro", "Samsung Galaxy S21"]);
        }

        [Fact]
        public async Task TC081_GetPublicProfile_UserExists_ShouldReturnOnlyPublicData()
        {
            var result = await _userService.GetPublicProfileAsync(1);

            result.Should().NotBeNull();
            result!.UserId.Should().Be(1);
            result.Name.Should().Be("Test User");
            result.Location.Should().Be("Porto, Portugal");
            result.ProfileImage.Should().Be("test.jpg");

            result.Should().BeOfType<PublicUserDTO>();
            result.Should().NotBeOfType<PrivateUserDTO>();
        }

        [Fact]
        public async Task TC082_ChangePassword_WithCorrectCurrentPassword_ShouldSucceed()
        {
            var currentPassword = "testpass123456789";
            var newPassword = "newPassword987654321";

            var changeRequest = new changePasswordDTO
            {
                CurrentPassword = currentPassword,
                NewPassword = newPassword
            };

            await _userService.ChangePasswordAsync(1, changeRequest);

            var updatedUser = await _context.Users.FindAsync(1);
            updatedUser.Should().NotBeNull();

            BCrypt.Net.BCrypt.Verify(newPassword, updatedUser!.Password).Should().BeTrue();

            BCrypt.Net.BCrypt.Verify(currentPassword, updatedUser.Password).Should().BeFalse();
        }

        [Fact]
        public async Task TC083_ChangePassword_WithIncorrectCurrentPassword_ShouldFail()
        {
            var correctPassword = "testpass123456789";
            var incorrectPassword = "wrongPassword";
            var newPassword = "newPassword987654321";

            var changeRequest = new changePasswordDTO
            {
                CurrentPassword = incorrectPassword,
                NewPassword = newPassword
            };

            Func<Task> act = async () => await _userService.ChangePasswordAsync(1, changeRequest);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("The introduced password is wrong");

            var unchangedUser = await _context.Users.FindAsync(1);
            unchangedUser.Should().NotBeNull();
            BCrypt.Net.BCrypt.Verify(correctPassword, unchangedUser!.Password).Should().BeTrue();
        }
    }
}