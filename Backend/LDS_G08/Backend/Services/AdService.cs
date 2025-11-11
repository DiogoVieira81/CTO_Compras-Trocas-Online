using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Backend.Services
{
    public class AdService : IAdService
    {
        private readonly ApplicationDbContext _context;

        public AdService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new ad with an optional category name 
        /// </summary>
        public async Task<Ad> AddAd(Ad ad, string? suggestedCategoryName)
        {
            if (ad == null)
            {
                throw new ArgumentNullException(nameof(ad));
            }

            if (ad.Quantity <= 0)
            {
                throw new ArgumentException("The provided quantity is invalid.");
            }

            if (ad.Category != null && ad.Category.IsDeleted)
            {
                throw new ArgumentException("The provided category is deleted.");
            }

            if (!string.IsNullOrEmpty(suggestedCategoryName))
            {
                var tempCategory = new Category
                {
                    Name = suggestedCategoryName,
                    Approved = false,
                    IsDeleted = false,

                    Ads = new List<Ad>()
                };

                _context.Categories.Add(tempCategory);
                await _context.SaveChangesAsync();

                ad.Category = tempCategory;
                ad.CategoryId = tempCategory.CategoryId;
            }

            ad.CreatedAt = DateTime.UtcNow;

            await _context.Ads.AddAsync(ad);
            await _context.SaveChangesAsync();

            return ad;
        }

        /// <summary>
        /// Deletes an Ad when given its id
        /// </summary>
        public async Task DeleteAd(int id)
        {
            var ad = await _context.Ads
        .Include(a => a.FavoritedBy)
        .FirstOrDefaultAsync(a => a.AdId == id);

            if (ad == null)
            {
                throw new KeyNotFoundException($"Ad with id {id} not found");
            }

            if (ad.Transactions.Any() || ad.Reports.Any())
            {
                ad.Active = false;
            }
            else
            {
                _context.Ads.Remove(ad);
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Getter for all the ads
        /// </summary>
        public async Task<List<AdDTO>> GetAllAds()
        {
            return await _context.Ads
                .AsNoTracking()
                .Select(a => new AdDTO
                {
                    AdId = a.AdId,
                    Title = a.Title,
                    CategoryName = a.Category == null ? "No Category" : a.Category.Name,
                    SellerId = a.SellerId,
                    Price = a.Price,
                    Description = a.Description,
                    State = a.State,
                    Quantity = a.Quantity,
                    Restock = a.Restock,
                    IsTrade = a.IsTrade,
                    SendingCost = a.SendingCost,
                    CreatedAt = a.CreatedAt,
                    Ratings = a.AdRatings.Select(r => new AdRatingDTO
                    {
                        AdRatingId = r.AdRatingId,
                        Rating = r.Rating,
                        RaterId = r.Rating,
                        AdId = r.AdId,
                        CreatedAt = r.CreatedAt == null ? DateTime.UtcNow : r.CreatedAt.Value,
                        Comment = r.Comment ?? "",
                        ImageURL = r.ImageURL ?? "",
                    }).ToList()
                })
                .ToListAsync();
        }

        /// <summary>
        /// Getter for an Ad when given its id
        /// </summary>
        public async Task<Ad?> GetAdById(int id)
        {
            return await _context.Ads
                .Include(a => a.Category)
                .Include(a => a.Seller)
                .FirstOrDefaultAsync(a => a.AdId == id);
        }

        /// <summary>
        /// Update method for an Ad
        /// </summary>
        public async Task UpdateAd(Ad ad)
        {
            if (ad == null)
            {
                throw new ArgumentNullException(nameof(ad));
            }

            var existingAd = await _context.Ads.FindAsync(ad.AdId);

            if (existingAd == null)
            {
                throw new KeyNotFoundException($"Ad with id {ad.AdId} not found");
            }

            existingAd.Title = ad.Title;
            existingAd.Description = ad.Description;
            existingAd.Price = ad.Price;
            existingAd.Category = ad.Category;

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Search ads with filters, sorting and pagination
        /// </summary>
        public async Task<SearchAdResultDTO> SearchAds(SearchAdDTO searchDto)
        {
            var query = _context.Ads
                .Include(a => a.Category)
                .Include(a => a.Seller)
                .Include(a => a.Images)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.ToLower();
                query = query.Where(a =>
                    a.Title.ToLower().Contains(searchTerm) ||
                    (a.Description != null && a.Description.ToLower().Contains(searchTerm)) ||
                    (a.Category != null && a.Category.Name.ToLower().Contains(searchTerm))
                );
            }

            if (searchDto.CategoryId.HasValue)
            {
                query = query.Where(a => a.CategoryId == searchDto.CategoryId.Value);
            }

            if (searchDto.MinPrice.HasValue)
            {
                query = query.Where(a => a.Price >= searchDto.MinPrice.Value);
            }

            if (searchDto.MaxPrice.HasValue)
            {
                query = query.Where(a => a.Price <= searchDto.MaxPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchDto.State))
            {
                if (Enum.TryParse<AdState>(searchDto.State, true, out var adState))
                {
                    query = query.Where(a => a.State == adState);
                }
            }

            if (!string.IsNullOrWhiteSpace(searchDto.Location))
            {
                var location = searchDto.Location.ToLower();
                query = query.Where(a => a.Seller != null && a.Seller.Location.ToLower().Contains(location));
            }

            if (searchDto.IsTrade.HasValue)
            {
                query = query.Where(a => a.IsTrade == searchDto.IsTrade.Value);
            }

            query = ApplySorting(query, searchDto.SortBy, searchDto.SortOrder);

            var totalCount = await query.CountAsync();

            var ads = await query
                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            return new SearchAdResultDTO
            {
                Ads = ads,
                TotalCount = totalCount,
                PageNumber = searchDto.PageNumber,
                PageSize = searchDto.PageSize
            };
        }

        /// <summary>
        /// Apply sorting to the query
        /// </summary>
        private IQueryable<Ad> ApplySorting(IQueryable<Ad> query, string? sortBy, string? sortOrder)
        {
            var isDescending = sortOrder?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "price" => isDescending
                    ? query.OrderByDescending(a => a.Price)
                    : query.OrderBy(a => a.Price),

                "date" => isDescending
                    ? query.OrderByDescending(a => a.CreatedAt)
                    : query.OrderBy(a => a.CreatedAt),

                "title" => isDescending
                    ? query.OrderByDescending(a => a.Title)
                    : query.OrderBy(a => a.Title),

                "rating" => isDescending
                    ? query.OrderByDescending(a => a.AvgRating ?? 0)
                    : query.OrderBy(a => a.AvgRating ?? 0),
                _ => query.OrderByDescending(a => a.CreatedAt)
            };
        }

        /// <summary>
        /// Checks if the ad has transactions 
        /// </summary>
        /// <param name="adId">The id of the ad</param>
        /// <returns>true if the ad has transactions and false if not</returns>
        /// <exception cref="KeyNotFoundException">If no ad is found</exception>
        public async Task<bool> hasTransactions(int adId)
        {
            var ad = await _context.Ads.Include(a => a.Transactions).FirstOrDefaultAsync(a => a.AdId == adId);

            if (ad == null)
                throw new KeyNotFoundException($"Ad with id {adId} not found");

            return ad.Transactions.Any();
        }
    }
}