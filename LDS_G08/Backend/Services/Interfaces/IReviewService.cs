using Backend.Models;
using System.Collections.Generic;

namespace Backend.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for managing user and ad reviews
    /// </summary>
    public interface IReviewService
    {
        /// <summary>
        /// Retrieves all reviews for a given Ad
        /// </summary>
        /// <param name="adId">The ID of the Ad</param>
        /// <returns>A list of ad reviews associated with the given Ad</returns>
        Task<List<AdRating>?> GetAdReviews(int adId);

        /// <summary>
        /// Adds a new ad review
        /// </summary>
        /// <param name="rating">The ad rating to be added</param>
        /// <returns>The created ad rating</returns>
        Task<AdRating?> AddAdRating(AdRating rating);

        /// <summary>
        /// Deletes a specific ad review by its ID
        /// </summary>
        /// <param name="adRatingId">The ID of the ad review to delete</param>
        Task DeleteAdReview(int adRatingId);

        /// <summary>
        /// Verifies whether a given user has already reviewed a specific Ad
        /// </summary>
        /// <param name="adId">The ID of the Ad</param>
        /// <param name="raterId">The ID of the user who rated the ad</param>
        /// <returns>True if the user has already reviewed the ad; otherwise, false</returns>
        Task<bool> VerifyReviewFromAdByRaterId(int adId, int raterId);

        /// <summary>
        /// Retrieves a specific ad review by its unique ID
        /// </summary>
        /// <param name="adRatingId">The ID of the ad review</param>
        /// <returns>The ad review if found; otherwise, null</returns>
        Task<AdRating?> GetReviewFromAdByAdRatingId(int adRatingId);

        /// <summary>
        /// Verifies if a given Ad belongs to a specific user
        /// </summary>
        /// <param name="adId">The ID of the Ad</param>
        /// <param name="raterId">The ID of the user to verify ownership for</param>
        /// <returns>True if the ad belongs to the user; otherwise, false</returns>
        Task<bool> VerifyItsAnUserAd(int adId, int raterId);

        /// <summary>
        /// Checks whether a user has purchased a specific Ad
        /// </summary>
        /// <param name="raterId">The ID of the user to check (buyer)</param>
        /// <param name="adId">The ID of the Ad</param>
        /// <returns>True if the user has purchased the ad; otherwise, false</returns>
        Task<bool> HasUserPurchasedAd(int raterId, int adId);

        /// <summary>
        /// Retrieves all user reviews received by a specific user
        /// </summary>
        /// <param name="userId">The ID of the user whose reviews should be retrieved</param>
        /// <returns>A list of user reviews received by the given user</returns>
        Task<List<UserRating>?> GetUserReviews(int userId);

        /// <summary>
        /// Adds a new user review
        /// </summary>
        /// <param name="rating">The user review to be added</param>
        /// <returns>The created user review</returns>
        Task<UserRating?> AddUserRating(UserRating rating);

        /// <summary>
        /// Deletes a specific user review by its ID
        /// </summary>
        /// <param name="userRatingId">The ID of the user review to delete</param>
        Task DeleteUserReview(int userRatingId);

        /// <summary>
        /// Verifies whether a user has already reviewed another user
        /// </summary>
        /// <param name="raterId">The ID of the user who wrote the review</param>
        /// <param name="ratedId">The ID of the user being reviewed</param>
        /// <returns>True if the review exists; otherwise, false</returns>
        Task<bool> VerifyReviewFromUserByRaterId(int raterId, int ratedId);

        /// <summary>
        /// Retrieves a specific user review by its unique ID
        /// </summary>
        /// <param name="userRatingId">The ID of the user review</param>
        /// <returns>The user review if found; otherwise, null</returns>
        Task<UserRating?> GetReviewFromUserByUserRatingId(int userRatingId);

        /// <summary>
        /// Checks whether two users have interacted through chat messages
        /// </summary>
        /// <param name="userA">The ID of the first user</param>
        /// <param name="userB">The ID of the second user</param>
        /// <returns>True if both users have interacted via chat; otherwise, false</returns>
        Task<bool> HasUsersInteracted(int userA, int userB);
    }
}