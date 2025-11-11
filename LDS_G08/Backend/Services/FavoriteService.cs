using Backend.Data;
using Backend.Models;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    /// <summary>
    /// Service responsible for handling user favorites operations.
    /// </summary>
    public class FavoriteService : IFavoriteService
    {
        /// <summary>
        /// The context of the aplication's database.
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Constructor method for the favorite service.
        /// </summary>
        /// <param name="context">The database context to work with</param>
        public FavoriteService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new favorite for a user after verifying that both the user and ad exist.
        /// </summary>
        /// <param name="favorite">The Favorite object containing the user ID and ad ID.</param>
        /// <returns>
        /// The created Favorite if successful,
        /// or null if the user or ad does not exist.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown if the provided favorite is null.</exception>
        public async Task<Favorite?> AddFavorite(Favorite favorite)
        {
            if (favorite == null)
            {
                throw new ArgumentNullException(nameof(favorite));
            }

            var usersIds = await _context.Users.AnyAsync(u => u.UserId == favorite.UserId);
            var adsIds = await _context.Ads.AnyAsync(ad => ad.AdId == favorite.AdId);

            if (!usersIds || !adsIds) return null;

            await _context.Favorites.AddAsync(favorite);
            await _context.SaveChangesAsync();
            return favorite;
        }

        /// <summary>
        /// Deletes a favorite for a given user and ad.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="adId">The ad ID.</param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException">Thrown if the favorite does not exist.</exception>
        public async Task DeleteFavorite(int userId, int adId)
        {
            var favorite = await _context.Favorites.FindAsync(userId, adId);

            if (favorite == null)
            {
                throw new KeyNotFoundException($"Favorite with userId {userId} and adId {adId} not found");
            }

            _context.Favorites.Remove(favorite);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Retrieves all favorites for a given user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>A list of Favorite objects belonging to the user.</returns>
        public async Task<List<Favorite>> GetUserFavorites(int userId)
        {
            var userFavorites = await _context.Favorites.Where(f => f.UserId == userId).ToListAsync();
            var adIdsFavorites = userFavorites.Select(f => f.AdId).ToList();
            var ads = await _context.Ads.Where(ad => adIdsFavorites.Contains(ad.AdId)).ToListAsync();
            var returnAds = ads.Where(ad => ad.Active).ToList();
            var returnAdsIds = returnAds.Select(ad => ad.AdId).ToList();

            return userFavorites.Where(f => returnAdsIds.Contains(f.AdId)).ToList();
        }

        /// <summary>
        /// Retrieves a specific favorite by user ID and ad ID.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="adId">The ad ID.</param>
        /// <returns>The matching Favorite, or null if not found.</returns>
        public async Task<Favorite?> GetFavoriteById(int userId, int adId)
        {
            return await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.AdId == adId);
        }

        /// <summary>
        /// Retrieves a list of recommended ads for the user based on their favorite categories.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>
        /// A list of recommended Ad objects ordered by relevance,
        /// or null if the user does not exist.
        /// </returns>
        public async Task<List<Ad>?> getRecommendedFavorites(int userId)
        {
            bool userExists = await _context.Users.AnyAsync(u => u.UserId == userId);
            if (!userExists)
            {
                return null;
            }

            var favorites = await _context.Favorites.Where(f => f.UserId == userId).ToListAsync();

            if (!favorites.Any()) return await _context.Ads.ToListAsync();

            var favoriteAdIds = favorites.Select(f => f.AdId);

            var favoriteAds = await _context.Ads.Where(ad => favoriteAdIds.Contains(ad.AdId)).ToListAsync();

            var categoryCount = favoriteAds.GroupBy(ad => ad.CategoryId).ToDictionary(g => g.Key, g => g.Count());

            var allAds = await _context.Ads.ToListAsync();
            var recommendedAds = new List<Ad>();

            foreach (var category in categoryCount)
            {
                var adsInCategory = allAds.Where(ad => ad.CategoryId == category.Key && !favoriteAdIds.Contains(ad.AdId) && ad.Active).ToList();

                recommendedAds.AddRange(adsInCategory.Take(category.Value));
            }

            var recommendedAdIds = recommendedAds.Select(ad => ad.AdId).ToList();

            var otherAds = allAds.Where(ad => !recommendedAdIds.Contains(ad.AdId) && ad.Active).OrderByDescending(ad => ad.CreatedAt).ToList();

            recommendedAds.AddRange(otherAds);

            return recommendedAds;
        }

        /// <summary>
        /// Retrieves ads for the guest homepage (unauthenticated users).
        /// </summary>
        /// <returns>A list of all available Ad objects.</returns>
        public async Task<List<Ad>> GetGuestFrontpageAds()
        {
            return await _context.Ads.Where(ad => ad.Active).OrderByDescending(ad => ad.CreatedAt).ToListAsync();
        }
    }
}