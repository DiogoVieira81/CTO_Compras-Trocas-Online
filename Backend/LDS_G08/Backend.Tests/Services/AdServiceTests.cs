using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unitary tests of the methods in AdService.
    /// </summary>
    public class AdServiceTests
    {
        private readonly ApplicationDbContext _context;
        private readonly AdService _adService;

        public AdServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase($"AdServiceTestDb_{Guid.NewGuid()}")
                .Options;

            _context = new ApplicationDbContext(options);
            _adService = new AdService(_context);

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
                Password = "testpass123456789",
                BirthDate = DateTime.Now.AddYears(-25),
                Phone = "12345678901234",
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

            var category2 = new Category
            {
                CategoryId = 2,
                Name = "Livros",
                Approved = true,
                IsDeleted = false,

                Ads = new List<Ad>()
            };

            var ads = new List<Ad>
            {
                new Ad
                {
                    AdId = 1,
                    Title = "iPhone 12 Pro",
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
                new Ad
                {
                    AdId = 3,
                    Title = "Harry Potter Collection",
                    Description = "Coleção completa de livros Harry Potter em bom estado",
                    Price = 50,
                    State = AdState.usado,
                    Quantity = 1,
                    SellerId = 1,
                    CategoryId = 2,
                    IsTrade = false,
                    Restock = false,
                    SendingCost = 3,
                    Approval = Approval.aprovado,
                    Active = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    AvgRating = 4.0m,
                    Images = new List<ImageAd>(),
                    Reports = new List<Report>(),
                    FavoritedBy = new List<Favorite>(),
                    AdRatings = new List<AdRating>(),
                    Transactions = new List<Transaction>()
                },
                new Ad
                {
                    AdId = 4,
                    Title = "PlayStation 5",
                    Description = "Console PS5 novo com garantia de 2 anos",
                    Price = 450,
                    State = AdState.novo,
                    Quantity = 1,
                    SellerId = 1,
                    CategoryId = 1,
                    IsTrade = false,
                    Restock = false,
                    SendingCost = 10,
                    Approval = Approval.aprovado,
                    Active = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    AvgRating = 4.8m,
                    Images = new List<ImageAd>(),
                    Reports = new List<Report>(),
                    FavoritedBy = new List<Favorite>(),
                    AdRatings = new List<AdRating>(),
                    Transactions = new List<Transaction>()
                }
            };

            _context.Users.Add(user);
            _context.Categories.AddRange(category1, category2);
            _context.Ads.AddRange(ads);
            _context.SaveChanges();
        }

        [Fact]
        public async Task TC001_AddAd_ShouldAddAdSuccessfully_WhenValid()
        {
            var ad = CreateTestAd("Nintendo Switch", 300);

            var result = await _adService.AddAd(ad, null);

            result.Should().NotBeNull();
            result.AdId.Should().BeGreaterThan(0);
            result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

            var fromDb = await _context.Ads.FindAsync(result.AdId);

            fromDb.Should().NotBeNull();
            fromDb!.Title.Should().Be("Nintendo Switch");
        }

        [Fact]
        public async Task TC004_AddAd_WithSuggestedCategory_CreatesSuggestedCategoryAsNotApproved()
        {
            var ad = CreateTestAd("Frigorífico Vintage", 450);
            ad.Description = "Frigorífico dos anos 50";
            ad.SendingCost = 30;

            var result = await _adService.AddAd(ad, "Eletrodomésticos Vintage");

            result.Should().NotBeNull();
            result.Category.Should().NotBeNull();
            result.Category.Approved.Should().BeFalse();
            result.Category.Name.Should().Be("Eletrodomésticos Vintage");
        }

        [Fact]
        public async Task TC005_UpdateAd_ShouldUpdateExistingAd()
        {
            var ad = await _context.Ads.FirstAsync();
            ad.Title = "iPhone Atualizado";
            ad.Price = 550;

            await _adService.UpdateAd(ad);

            var updated = await _context.Ads.FindAsync(ad.AdId);

            updated!.Title.Should().Be("iPhone Atualizado");
            updated.Price.Should().Be(550);
        }

        [Fact]
        public async Task TC006_UpdateAd_ShouldThrow_WhenAdNotFound()
        {
            var fakeAd = CreateTestAd("Fake", 100);
            fakeAd.AdId = 999;

            Func<Task> act = async () => await _adService.UpdateAd(fakeAd);

            await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("Ad with id 999 not found");
        }

        [Fact]
        public async Task TC008_DeleteAd_ShouldRemoveAd_WhenExists()
        {
            var ad = CreateTestAd("Anúncio para apagar", 50);

            await _adService.AddAd(ad, null);

            await _adService.DeleteAd(ad.AdId);

            var deleted = await _context.Ads.FindAsync(ad.AdId);

            deleted.Should().BeNull();
        }

        [Fact]
        public async Task TC008_DeleteAd_ShouldThrow_WhenNotExists()
        {
            Func<Task> act = async () => await _adService.DeleteAd(999);

            await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("Ad with id 999 not found");
        }

        [Fact]
        public async Task TC011_GetAdById_ShouldReturnAd_WhenExists()
        {
            var result = await _adService.GetAdById(1);

            result.Should().NotBeNull();
            result!.AdId.Should().Be(1);
            result.Title.Should().Be("iPhone 12 Pro");
            result.Category.Should().NotBeNull();
            result.Seller.Should().NotBeNull();
        }

        [Fact]
        public async Task TC011_GetAdById_ShouldReturnNull_WhenNotExists()
        {
            var result = await _adService.GetAdById(999);

            result.Should().BeNull();
        }

        [Fact]
        public async Task TC012_SearchAds_WithSearchTerm_ShouldReturnMatchingAds()
        {
            var searchDto = new SearchAdDTO
            {
                SearchTerm = "iPhone"
            };

            var result = await _adService.SearchAds(searchDto);

            result.Should().NotBeNull();
            result.TotalCount.Should().Be(1);
            result.Ads.Should().HaveCount(1);
            result.Ads.First().Title.Should().Contain("iPhone");
        }

        [Fact]
        public async Task TC014_SearchAds_WithCategoryFilter_ShouldReturnAdsFromGivenCategory()
        {
            var searchDto = new SearchAdDTO
            {
                CategoryId = 1
            };

            var result = await _adService.SearchAds(searchDto);

            result.TotalCount.Should().Be(3);
            result.Ads.Should().AllSatisfy(ad => ad.CategoryId.Should().Be(1));
        }

        [Fact]
        public async Task TC015_SearchAds_WithPriceRange_ShouldReturnAdsInPriceRange()
        {
            var searchDto = new SearchAdDTO
            {
                MinPrice = 400,
                MaxPrice = 550
            };

            var result = await _adService.SearchAds(searchDto);

            result.TotalCount.Should().Be(2);
            result.Ads.Should().AllSatisfy(ad =>
            {
                ad.Price.Should().BeInRange(400, 550);
            });
        }

        [Fact]
        public async Task TC016_SearchAds_WithStateFilter_ShouldReturnAdsWithGivenState()
        {
            var searchDto = new SearchAdDTO
            {
                State = "novo"
            };

            var result = await _adService.SearchAds(searchDto);

            result.TotalCount.Should().Be(2);
            result.Ads.Should().AllSatisfy(ad => ad.State.Should().Be(AdState.novo));
        }

        [Fact]
        public async Task TC017_SearchAds_WithIsTradeFilter_ShouldReturnTradeAcceptingAds()
        {
            var searchDto = new SearchAdDTO
            {
                IsTrade = true
            };

            var result = await _adService.SearchAds(searchDto);

            result.TotalCount.Should().Be(1);
            result.Ads.First().IsTrade.Should().BeTrue();
            result.Ads.First().Title.Should().Contain("Samsung");
        }

        [Fact]
        public async Task TC018_SearchAds_WithLocation_ShouldReturnAdsFromGivenLocation()
        {
            var searchDto = new SearchAdDTO
            {
                Location = "Porto"
            };

            var result = await _adService.SearchAds(searchDto);

            result.TotalCount.Should().Be(4);
            result.Ads.Should().AllSatisfy(ad =>
                ad.Seller!.Location.Should().Contain("Porto"));
        }

        [Fact]
        public async Task TC019_SearchAds_WithMultipleFilters_ShouldReturnFilteredResults()
        {
            var searchDto = new SearchAdDTO
            {
                SearchTerm = "Samsung",
                CategoryId = 1,
                MinPrice = 500,
                State = "novo",
                SortBy = "price",
                SortOrder = "desc"
            };

            var result = await _adService.SearchAds(searchDto);

            result.TotalCount.Should().Be(1);
            result.Ads.First().Title.Should().Contain("Samsung");
            result.Ads.First().Price.Should().BeGreaterThanOrEqualTo(500);
            result.Ads.First().State.Should().Be(AdState.novo);
        }

        [Fact]
        public async Task TC020_SearchAds_SortByPriceAsc_ShouldReturnSortedAds()
        {
            var searchDto = new SearchAdDTO
            {
                SortBy = "price",
                SortOrder = "asc"
            };

            var result = await _adService.SearchAds(searchDto);

            result.Ads.Should().BeInAscendingOrder(ad => ad.Price);
            result.Ads.First().Price.Should().Be(50);
            result.Ads.Last().Price.Should().Be(600);
        }

        [Fact]
        public async Task TC021_SearchAds_SortByPriceDesc_ShouldReturnSortedAds()
        {
            var searchDto = new SearchAdDTO
            {
                SortBy = "price",
                SortOrder = "desc"
            };

            var result = await _adService.SearchAds(searchDto);

            result.Ads.Should().BeInDescendingOrder(ad => ad.Price);
            result.Ads.First().Price.Should().Be(600);
            result.Ads.Last().Price.Should().Be(50);
        }

        [Fact]
        public async Task TC022_SearchAds_SortByDateDesc_ShouldReturnNewestFirst()
        {
            var searchDto = new SearchAdDTO
            {
                SortBy = "date",
                SortOrder = "desc"
            };

            var result = await _adService.SearchAds(searchDto);

            result.Ads.Should().BeInDescendingOrder(ad => ad.CreatedAt);
            result.Ads.First().Title.Should().Contain("PlayStation");
        }

        [Fact]
        public async Task TC023_SearchAds_NoSearchParameters_ShouldReturnAllAds()
        {
            var searchDto = new SearchAdDTO();

            var result = await _adService.SearchAds(searchDto);

            result.TotalCount.Should().Be(4);
            result.Ads.Should().HaveCount(4);
        }

        [Fact]
        public async Task TC024_SearchAds_WithNoRegisteredAds_ShouldReturnEmptyList()
        {
            var searchDto = new SearchAdDTO
            {
                SearchTerm = "ProductThatDoesNotExist"
            };

            var result = await _adService.SearchAds(searchDto);

            result.TotalCount.Should().Be(0);
            result.Ads.Should().BeEmpty();
        }

        [Fact]
        public async Task TC025_SearchAds_WithPagination_ShouldReturnFirstPageWith2Ads()
        {
            var searchDto = new SearchAdDTO
            {
                PageNumber = 1,
                PageSize = 2
            };

            var result = await _adService.SearchAds(searchDto);

            result.Ads.Should().HaveCount(2);
            result.TotalCount.Should().Be(4);
            result.TotalPages.Should().Be(2);
            result.HasNext.Should().BeTrue();
            result.HasPrevious.Should().BeFalse();
        }

        [Fact]
        public async Task TC025_SearchAds_WithPagination_SecondPage_ShouldReturnSecondPageWith2Ads()
        {
            var searchDto = new SearchAdDTO
            {
                PageNumber = 2,
                PageSize = 2
            };

            var result = await _adService.SearchAds(searchDto);

            result.Ads.Should().HaveCount(2);
            result.PageNumber.Should().Be(2);
            result.HasNext.Should().BeFalse();
            result.HasPrevious.Should().BeTrue();
        }
        #region Helper methods

        /// <summary>
        /// Helper method that creates a test ad
        /// </summary>
        /// <param name="title">the title of the ad</param>
        /// <param name="price">The price of the Ad</param>
        /// <returns>Returns a new Ad</returns>
        private Ad CreateTestAd(string title = "Produto Teste", decimal price = 100)
        {
            return new Ad
            {
                Title = title,
                Description = "Descrição do produto teste",
                Price = price,
                State = 0,
                Quantity = 1,
                Restock = false,
                IsTrade = false,
                SendingCost = 10,
                Approval = Approval.aprovado,
                Active = true,
                CreatedAt = DateTime.Now,
                SellerId = 1,
                CategoryId = 0,

                Category = null!,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };
        }

        #endregion
    }
}