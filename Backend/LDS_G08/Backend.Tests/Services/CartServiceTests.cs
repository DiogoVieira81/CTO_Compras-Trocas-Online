using Backend.Controllers;
using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Backend.Tests.Services
{
    public class CartServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly Mock<ISession> _mockSession;
        private readonly CartService _cartService;
        private readonly Dictionary<string, byte[ ]> _sessionStorage;

        /// <summary>
        /// The CartController
        /// </summary>
        private readonly CartController _controller;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public CartServiceTests()
        {
            _context = CreateInMemoryDatabase();
            _sessionStorage = new Dictionary<string, byte[ ]>();
            _mockSession = CreateSessionMock();
            _mockHttpContextAccessor = CreateHttpContextAccessorMock();
            _cartService = new CartService(_context, _mockHttpContextAccessor.Object);
        }

        private ApplicationDbContext CreateInMemoryDatabase()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        private Mock<ISession> CreateSessionMock()
        {
            var mockSession = new Mock<ISession>();

            mockSession.Setup(s => s.Set(It.IsAny<string>(), It.IsAny<byte[ ]>()))
                .Callback<string, byte[ ]>((key, value) => _sessionStorage[key] = value);

            mockSession.Setup(s => s.TryGetValue(It.IsAny<string>(), out It.Ref<byte[ ]>.IsAny))
                .Returns((string key, out byte[ ] value) =>
                {
                    var exists = _sessionStorage.TryGetValue(key, out var storedValue);
                    value = storedValue;
                    return exists;
                });

            mockSession.Setup(s => s.Remove(It.IsAny<string>()))
                .Callback<string>(key => _sessionStorage.Remove(key));

            return mockSession;
        }

        private Mock<IHttpContextAccessor> CreateHttpContextAccessorMock()
        {
            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var mockHttpContext = new Mock<HttpContext>();
            mockHttpContext.Setup(c => c.Session).Returns(_mockSession.Object);
            mockHttpContextAccessor.Setup(a => a.HttpContext).Returns(mockHttpContext.Object);
            return mockHttpContextAccessor;
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        private AddToCartDto CreateValidAddToCartDto(int sellerId = 1, int adId = 1, string title = "Test Product", decimal price = 100m, int quantity = 1)
        {
            return new AddToCartDto
            {
                SellerId = sellerId,
                AdId = adId,
                Title = title,
                Price = price,
                Quantity = quantity
            };
        }

        private User CreateTestUser(int userId = 1, string name = "Test User")
        {
            return new User
            {
                UserId = userId,
                Name = name,
                Email = $"user{userId}@test.com",
                Password = "hashedpassword",
                Location = "Test Address",
                Phone = "+351 987654321",
                BirthDate = new DateTime(1990, 1, 1),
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
        }

        private Ad CreateTestAd(int adId = 1, int sellerId = 2, int quantity = 10, decimal price = 100m)
        {
            return new Ad
            {
                AdId = adId,
                Title = $"Product {adId}",
                Description = "Test product description",
                Price = price,
                State = AdState.bomEstado,
                Quantity = quantity,
                SellerId = sellerId,
                CategoryId = 1,
                IsTrade = false,
                Restock = false,
                SendingCost = 5,
                CreatedAt = DateTime.UtcNow,
                AvgRating = 0m,
                Approval = Approval.aprovado,
                Active = true,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };
        }

        private CartDto CreateCartWithItems(int itemCount = 1)
        {
            var cart = new CartDto();
            for (int i = 1; i <= itemCount; i++)
            {
                cart.Items.Add(new CartItemDto
                {
                    AdId = i,
                    Title = $"Product {i}",
                    Price = 100.00m * i,
                    Quantity = 1
                });
            }
            return cart;
        }

        [Fact]
        public void TC034_AddToCart_ShouldAddNewItem()
        {
            var item = CreateValidAddToCartDto();

            _cartService.AddToCart(item);

            var cart = _cartService.GetCart();

            Assert.Single(cart.Items);
            Assert.Equal(item.AdId, cart.Items[0].AdId);
            Assert.Equal(item.Title, cart.Items[0].Title);
            Assert.Equal(item.Price, cart.Items[0].Price);
            Assert.Equal(item.Quantity, cart.Items[0].Quantity);
        }

        [Fact]
        public void TC034_AddToCart_ShouldAddMultipleItems()
        {
            var item1 = CreateValidAddToCartDto(adId: 1, title: "Product 1", price: 100m);
            var item2 = CreateValidAddToCartDto(adId: 2, title: "Product 2", price: 200m);

            _cartService.AddToCart(item1);
            _cartService.AddToCart(item2);

            var cart = _cartService.GetCart();

            Assert.Equal(2, cart.Items.Count);
            Assert.Equal(300m, cart.Total);
            Assert.Equal(2, cart.TotalItems);
        }

        [Fact]
        public void TC037_GetCart_ShouldReturnOk_WithEmptyCart()
        {
            var cart = _cartService.GetCart();

            Assert.NotNull(cart);
            Assert.Empty(cart.Items);
            Assert.Equal(0, cart.Total);
            Assert.Equal(0, cart.TotalItems);
        }

        [Fact]
        public void TC038_RemoveFromCart_ShouldRemoveItem()
        {
            var item = CreateValidAddToCartDto();

            _cartService.AddToCart(item);

            _cartService.RemoveFromCart(item.AdId);

            var cart = _cartService.GetCart();

            Assert.Empty(cart.Items);
        }

        [Fact]
        public void TC039_ClearCart_ShouldRemoveAllItems()
        {
            var item1 = CreateValidAddToCartDto(adId: 1);
            var item2 = CreateValidAddToCartDto(adId: 2);

            _cartService.AddToCart(item1);
            _cartService.AddToCart(item2);

            _cartService.ClearCart();

            var cart = _cartService.GetCart();

            Assert.Empty(cart.Items);
        }

        [Fact]
        public void TC040_IncrementQuantity_ShouldIncreaseQuantityByOne()
        {
            var item = CreateValidAddToCartDto(quantity: 1);

            _cartService.AddToCart(item);

            _cartService.IncrementQuantity(item.AdId);

            var cart = _cartService.GetCart();

            Assert.Equal(2, cart.Items[0].Quantity);
        }

        [Fact]
        public void TC040_DecrementQuantity_ShouldReturnOk()
        {
            var item = CreateValidAddToCartDto(quantity: 3);

            _cartService.AddToCart(item);

            _cartService.DecrementQuantity(item.AdId);

            var cart = _cartService.GetCart();

            Assert.Equal(2, cart.Items[0].Quantity);
        }

        [Fact]
        public async Task TC043_ProcessCheckout_ShouldCreateTransactions_WhenCheckoutIsSuccessful()
        {
            var user = CreateTestUser(userId: 1);
            var ad = CreateTestAd(adId: 1, quantity: 10);

            await _context.Users.AddAsync(user);
            await _context.Ads.AddAsync(ad);
            await _context.SaveChangesAsync();

            var item = CreateValidAddToCartDto(adId: 1, quantity: 3, price: 100m);

            _cartService.AddToCart(item);

            var result = await _cartService.ProcessCheckout(user.UserId, PaymentMethod.mbway);

            Assert.True(result.Success);
            Assert.Equal("Checkout was successful!", result.Message);
            Assert.Equal(3, result.TotalItems);
            Assert.Equal(300m, result.TotalValue);

            var transactions = await _context.Transactions.ToListAsync();

            Assert.Single(transactions);
            Assert.Equal(user.UserId, transactions[0].BuyerId);
            Assert.Equal(ad.AdId, transactions[0].AdId);
            Assert.Equal(3, transactions[0].Quantity);
            Assert.Equal(300m, transactions[0].Value);
        }

        [Fact]
        public async Task TC043_ProcessCheckout_ShouldUpdateStock_WhenCheckoutIsSuccessful()
        {
            var user = CreateTestUser(userId: 1);
            var ad = CreateTestAd(adId: 1, quantity: 10);

            await _context.Users.AddAsync(user);
            await _context.Ads.AddAsync(ad);
            await _context.SaveChangesAsync();

            var item = CreateValidAddToCartDto(adId: 1, quantity: 3);

            _cartService.AddToCart(item);

            var result = await _cartService.ProcessCheckout(user.UserId, PaymentMethod.mbway);

            Assert.True(result.Success);

            var updatedAd = await _context.Ads.FindAsync(ad.AdId);

            Assert.Equal(7, updatedAd.Quantity);
        }

        [Fact]
        public async Task TC043_ProcessCheckout_ShouldClearCart_WhenCheckoutIsSuccessful()
        {
            var user = CreateTestUser(userId: 1);
            var ad = CreateTestAd(adId: 1, quantity: 10);

            await _context.Users.AddAsync(user);
            await _context.Ads.AddAsync(ad);
            await _context.SaveChangesAsync();

            var item = CreateValidAddToCartDto(adId: 1, quantity: 3);

            _cartService.AddToCart(item);

            await _cartService.ProcessCheckout(user.UserId, PaymentMethod.mbway);

            var cart = _cartService.GetCart();

            Assert.Empty(cart.Items);
        }

        [Fact]
        public async Task TC043_ProcessCheckout_ShouldHandleMultipleItems()
        {
            var user = CreateTestUser(userId: 1);
            var ad1 = CreateTestAd(adId: 1, quantity: 10, price: 100m);
            var ad2 = CreateTestAd(adId: 2, quantity: 5, price: 200m);

            await _context.Users.AddAsync(user);
            await _context.Ads.AddRangeAsync(ad1, ad2);
            await _context.SaveChangesAsync();

            var item1 = CreateValidAddToCartDto(adId: 1, quantity: 2, price: 100m);
            var item2 = CreateValidAddToCartDto(adId: 2, quantity: 1, price: 200m);

            _cartService.AddToCart(item1);
            _cartService.AddToCart(item2);

            var result = await _cartService.ProcessCheckout(user.UserId, PaymentMethod.cartao);

            Assert.True(result.Success);
            Assert.Equal(3, result.TotalItems);
            Assert.Equal(400m, result.TotalValue);

            var transactions = await _context.Transactions.ToListAsync();

            Assert.Equal(2, transactions.Count);

            var updatedAd1 = await _context.Ads.FindAsync(ad1.AdId);
            var updatedAd2 = await _context.Ads.FindAsync(ad2.AdId);

            Assert.Equal(8, updatedAd1.Quantity);
            Assert.Equal(4, updatedAd2.Quantity);
        }
    }
}