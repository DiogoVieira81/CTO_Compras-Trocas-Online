using Backend.Data;
using Backend.Models;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    /// <summary>
    /// Service responsible for managing ad and user reviews.
    /// </summary>
    public class ReviewService : IReviewService
    {
        /// <summary>
        /// The context of the aplication's database
        /// </summary>
        private readonly ApplicationDbContext _context;
        /// <summary>
        /// The chat service
        /// </summary>
        private readonly IChatService _chatService;

        /// <summary>
        /// Constructor method for the review service
        /// </summary>
        /// <param name="context">The database context</param>
        /// <param name="chatService">The chat service</param>
        public ReviewService(ApplicationDbContext context, IChatService chatService)
        {
            _context = context;
            _chatService = chatService;
        }

        /// <summary>
        /// Retrieves all reviews associated with a specific Ad
        /// </summary>
        /// <param name="adId">The ID of the Ad</param>
        /// <returns>A list of reviews for the given ad or null if the ad does not exist.</returns>
        public async Task<List<AdRating>?> GetAdReviews(int adId)
        {
            var ad = await _context.Ads.FirstOrDefaultAsync(ad => ad.AdId == adId && ad.Active);

            if (ad == null) return null;

            return ad.AdRatings.ToList();
        }

        /// <summary>
        /// Adds a new review for an Ad.
        /// </summary>
        /// <param name="rating">The ad rating to add</param>
        /// <returns>The created ad rating if successful; otherwise null</returns>
        /// <exception cref="ArgumentNullException">Thrown when rating is null</exception>
        /// <exception cref="InvalidOperationException">Thrown when the user has not purchased the ad</exception>
        public async Task<AdRating?> AddAdRating(AdRating rating)
        {
            if (rating == null)
            {
                throw new ArgumentNullException(nameof(rating));
            }

            var userIdExists = await _context.Users.AnyAsync(u => u.UserId == rating.RaterId);
            var adIdExists = await _context.Ads.AnyAsync(ad => ad.AdId == rating.AdId);

            if (!userIdExists || !adIdExists) return null;

            var hasPurchased = await HasUserPurchasedAd(rating.RaterId, rating.AdId);
            if (!hasPurchased)
                throw new InvalidOperationException("The user cannot review this ad because they haven't purchased it.");

            var ad = await _context.Ads.FindAsync(rating.AdId);
            if (ad == null) return null;

            var adReviewsCount = await _context.AdRatings.CountAsync(r => r.AdId == rating.AdId);

            ad.AvgRating = ((ad.AvgRating * adReviewsCount) + rating.Rating) / (adReviewsCount + 1);

            await _context.AdRatings.AddAsync(rating);
            await _context.SaveChangesAsync();
            return rating;
        }

        /// <summary>
        /// Deletes an ad review by its ID
        /// </summary>
        /// <param name="adRatingId">The ID of the ad review to delete</param>
        /// <exception cref="KeyNotFoundException">Thrown when the review does not exist</exception>
        public async Task DeleteAdReview(int adRatingId)
        {
            var adRating = await _context.AdRatings.FindAsync(adRatingId);

            if (adRating == null) throw new KeyNotFoundException($"AdRating with id {adRatingId} not found");

            _context.AdRatings.Remove(adRating);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Retrieves all user reviews received by a given user
        /// </summary>
        /// <param name="userId">The ID of the user whose reviews should be retrieved</param>
        /// <returns>A list of user reviews or null if the user does not exist.</returns>
        public async Task<List<UserRating>?> GetUserReviews(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && !u.IsDeleted);

            if (user == null) return null;

            return user.RatingsReceived.ToList();
        }

        /// <summary>
        /// Adds a new review for a user
        /// </summary>
        /// <param name="rating">The user review to add</param>
        /// <returns>The created user review if successful; otherwise null</returns>
        /// <exception cref="ArgumentNullException">Thrown when the review is null</exception>
        /// <exception cref="InvalidOperationException">Thrown when the rater has not interacted with the rated user</exception>
        public async Task<UserRating?> AddUserRating(UserRating rating)
        {
            if (rating == null)
            {
                throw new ArgumentNullException(nameof(rating));
            }

            var raterIdExists = await _context.Users.AnyAsync(u => u.UserId == rating.RaterId);
            var ratedIdExists = await _context.Users.AnyAsync(u => u.UserId == rating.RatedId);

            if (!raterIdExists || !ratedIdExists) return null;

            var hasInteracted = await HasUsersInteracted(rating.RaterId, rating.RatedId);
            if (!hasInteracted)
                throw new InvalidOperationException("You can only review users you've interacted with via chat.");

            var rated = await _context.Users.FindAsync(rating.RatedId);
            if (rated == null) return null;

            var ratedReviewsCount = await _context.UserRatings.CountAsync(ur => ur.RatedId == rating.RatedId);

            rated.AvgRating = ((rated.AvgRating * ratedReviewsCount) + rating.Rating) / (ratedReviewsCount + 1);

            rating.CreatedAt = rating.CreatedAt == null ? DateTime.UtcNow : rating.CreatedAt;

            await _context.UserRatings.AddAsync(rating);
            await _context.SaveChangesAsync();
            return rating;
        }

        /// <summary>
        /// Deletes a user review by its ID
        /// </summary>
        /// <param name="userRatingId">The ID of the user review to delete</param>
        /// <exception cref="KeyNotFoundException">Thrown when the review does not exist</exception>
        public async Task DeleteUserReview(int userRatingId)
        {
            var userRating = await _context.UserRatings.FindAsync(userRatingId);

            if (userRating == null) throw new KeyNotFoundException($"UserRating with id {userRatingId} not found");

            _context.UserRatings.Remove(userRating);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Checks if a specific user has already created a review for a given advertisement
        /// </summary>
        /// <param name="adId">The ID of the Ad</param>
        /// <param name="raterId">The ID of the user who rated the ad</param>
        /// <returns>true if a review exists; otherwise false</returns>
        public async Task<bool> VerifyReviewFromAdByRaterId(int adId, int raterId)
        {
            return await _context.AdRatings.AnyAsync(ar => ar.AdId == adId && ar.RaterId == raterId);
        }

        /// <summary>
        /// Retrieves a specific ad review by its ID
        /// </summary>
        /// <param name="adRatingId">The ID of the ad review</param>
        /// <returns>The ad review or null if not found</returns>
        public async Task<AdRating?> GetReviewFromAdByAdRatingId(int adRatingId)
        {
            return await _context.AdRatings.FindAsync(adRatingId);
        }

        /// <summary>
        /// Checks if a specific user has already reviewed another user
        /// </summary>
        /// <param name="raterId">The ID of the user who wrote the review</param>
        /// <param name="ratedId">The ID of the user being reviewed</param>
        /// <returns>true if a review exists; otherwise false</returns>
        public async Task<bool> VerifyReviewFromUserByRaterId(int raterId, int ratedId)
        {
            return await _context.UserRatings.AnyAsync(ur => ur.RatedId == ratedId && ur.RaterId == raterId);
        }

        /// <summary>
        /// Verifies whether a given Ad belongs to a specific user
        /// </summary>
        /// <param name="adId">The ID of the Ad</param>
        /// <param name="raterId">The ID of the user who may be the seller</param>
        /// <returns>true if the ad belongs to the user; otherwise false</returns>
        public async Task<bool> VerifyItsAnUserAd(int adId, int raterId)
        {
            return await _context.Ads.AnyAsync(ad => ad.AdId == adId && ad.SellerId == raterId);
        }

        /// <summary>
        /// Checks if a user has purchased a specific ad, allowing them to review it
        /// </summary>
        /// <param name="raterId">The ID of the buyer</param>
        /// <param name="adId">The ID of the Ad</param>
        /// <returns>true if the user purchased the ad; otherwise false</returns>
        public async Task<bool> HasUserPurchasedAd(int raterId, int adId)
        {
            return await _context.Transactions
                .AnyAsync(t => t.BuyerId == raterId && t.AdId == adId);
        }

        /// <summary>
        /// Checks whether two users have interacted through chat messages.
        /// </summary>
        /// <param name="userA">The ID of the first user</param>
        /// <param name="userB">The ID of the second user</param>
        /// <returns>true if both users have sent messages; otherwise false</returns>
        public async Task<bool> HasUsersInteracted(int userA, int userB)
        {
            var messages = await _chatService.GetChatHistoryAsync(userA, userB);

            if (messages == null || messages.Count < 2)
                return false;

            var hasUserASent = messages.Any(m => m.SenderId == userA);
            var hasUserBSent = messages.Any(m => m.SenderId == userB);

            return hasUserASent && hasUserBSent;
        }

        /// <summary>
        /// Retrieves a specific user review by its ID
        /// </summary>
        /// <param name="userRatingId">The ID of the user review</param>
        /// <returns>The user review or null if not found.</returns>
        public async Task<UserRating?> GetReviewFromUserByUserRatingId(int userRatingId)
        {
            return await _context.UserRatings.FindAsync(userRatingId);
        }
    }
}