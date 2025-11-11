using Backend.Controllers;
using Backend.Models;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unit tests for FavoriteService
    /// </summary>
    public class FavoriteServiceTests
    {
        /// <summary>
        /// The mock of the FavoriteService
        /// </summary>
        private readonly Mock<IFavoriteService> _mockService;

        /// <summary>
        /// The FavoriteController
        /// </summary>
        private readonly FavoriteController _controller;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public FavoriteServiceTests()
        {
            _mockService = new Mock<IFavoriteService>();
            _controller = new FavoriteController(_mockService.Object);
        }

        private Ad CreateValidAd(int? adId = null, string title = "Produto teste")
        {
            return new Ad
            {
                AdId = adId ?? 1,
                CategoryId = 1,
                SellerId = 1,
                Title = title,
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
            };
        }

        private Favorite CreateValidFavorite(int userId = 1, int adId = 1)
        {
            return new Favorite
            {
                UserId = userId,
                AdId = adId
            };
        }

        private void SetUserIdentity(int userId)
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[ ]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString())
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Fact]
        public async Task TC026_AdFavorite_ShouldReturnAdded_WhenFavoriteIsValid()
        {
            SetUserIdentity(1);

            var favorite = CreateValidFavorite();
            _mockService.Setup(s => s.GetFavoriteById(1, 1)).ReturnsAsync((Favorite?)null);
            _mockService.Setup(s => s.AddFavorite(favorite)).ReturnsAsync(favorite);

            var result = await _controller.Create(favorite);

            var created = Assert.IsType<CreatedResult>(result.Result);
            Assert.Equal(favorite, created.Value);
        }

        [Fact]
        public async Task TC027_AdFavorite_ShouldReturnConflict_WhenFavoriteAlreadyExists()
        {
            SetUserIdentity(1);

            var favorite = CreateValidFavorite();
            _mockService.Setup(s => s.GetFavoriteById(1, 1)).ReturnsAsync(favorite);

            var result = await _controller.Create(favorite);

            Assert.IsType<ConflictObjectResult>(result.Result);
        }

        [Fact]
        public async Task TC028_Delete_ShouldReturnNoContent_WhenDeletedSuccessfully()
        {
            SetUserIdentity(1);

            _mockService.Setup(s => s.DeleteFavorite(1, 1)).Returns(Task.CompletedTask);

            var result = await _controller.Delete(1, 1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task TC029_Delete_ShouldReturnNotFound_WhenFavoriteNotFound()
        {
            SetUserIdentity(1);

            _mockService.Setup(s => s.DeleteFavorite(1, 1))
                .ThrowsAsync(new KeyNotFoundException());

            var result = await _controller.Delete(1, 1);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task TC030_GetFavorites_ShouldReturnOk_WhenFavoritesExist()
        {
            SetUserIdentity(1);

            var favorites = new List<Favorite> { CreateValidFavorite() };
            _mockService.Setup(s => s.GetUserFavorites(1)).ReturnsAsync(favorites);

            var result = await _controller.GetFavorites(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(favorites, ok.Value);
        }

        [Fact]
        public async Task TC031_GetFavorites_ShouldReturnNotFound_WhenNoFavoritesExist()
        {
            SetUserIdentity(1);

            _mockService.Setup(s => s.GetUserFavorites(1)).ReturnsAsync(new List<Favorite>());

            var result = await _controller.GetFavorites(1);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task TC032_GetRecommendedAds_ShouldReturnOk_WhenUserExists()
        {
            SetUserIdentity(1);

            var ads = new List<Ad> { CreateValidAd() };
            _mockService.Setup(s => s.getRecommendedFavorites(1)).ReturnsAsync(ads);

            var result = await _controller.GetRecommendedFavorites(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(ads, ok.Value);
        }

        [Fact]
        public async Task TC032_GetRecommendedAds_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            SetUserIdentity(1);

            _mockService.Setup(s => s.getRecommendedFavorites(1)).ReturnsAsync((List<Ad>?)null);

            var result = await _controller.GetRecommendedFavorites(1);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task TC033_GetGuestFrontpage_ShouldReturnOk_WithAds()
        {
            var ads = new List<Ad> { CreateValidAd() };
            _mockService.Setup(s => s.GetGuestFrontpageAds()).ReturnsAsync(ads);

            var result = await _controller.GetGuestFrontpage();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(ads, ok.Value);
        }

        [Fact]
        public async Task TC033_GetGuestFrontpage_ShouldReturnOk_WhenNoAdsExist()
        {
            _mockService.Setup(s => s.GetGuestFrontpageAds()).ReturnsAsync(new List<Ad>());

            var result = await _controller.GetGuestFrontpage();

            var ok = Assert.IsType<OkObjectResult>(result);
            var ads = Assert.IsAssignableFrom<List<Ad>>(ok.Value);
            Assert.Empty(ads);
        }
    }
}