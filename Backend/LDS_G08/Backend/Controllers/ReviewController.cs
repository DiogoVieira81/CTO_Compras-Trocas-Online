using Backend.Models;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    /// <summary>
    /// Controller responsible for the reviews endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        /// <summary>
        /// The review service
        /// </summary>
        private readonly IReviewService _reviewService;

        /// <summary>
        /// Constructor method for the review controller
        /// </summary>
        /// <param name="reviewService">The review service for managing reviews</param>
        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        /// <summary>
        /// Creates a new review for an Ad.
        /// </summary>
        /// <param name="review">The review data</param>
        /// <returns>Returns the created review or an appropriate error response</returns>
        [HttpPost("ad")]
        [Authorize]
        public async Task<IActionResult> AddAdReview([FromBody] AdRating review)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userId != review.RaterId) return Unauthorized(new { message = "Unauthorized access: You are not logged as the rater." });

            var reviewExists = await _reviewService.VerifyReviewFromAdByRaterId(review.AdId, review.RaterId);

            if (reviewExists) return Conflict("The user already has a review on this ad.");

            var isAnUserAd = await _reviewService.VerifyItsAnUserAd(review.AdId, review.RaterId);

            if (isAnUserAd) return Conflict("You can't review your own ad");

            try
            {
                var newReview = await _reviewService.AddAdRating(review);

                if (newReview == null)
                    return NotFound("Invalid values for raterId and adId.");

                return Created("", newReview);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves all reviews for a specific Ad
        /// </summary>
        /// <param name="adId">The ID of the Ad</param>
        /// <returns>A list of reviews or an error message</returns>
        [HttpGet("ad/{adId}")]
        public async Task<IActionResult> GetAdReviews(int adId)
        {
            var adReviews = await _reviewService.GetAdReviews(adId);

            if (adReviews == null) return NotFound($"The ad with ID: {adId} does not exist!");

            if (adReviews.Count == 0) return Ok(new { message = "This ad does not have any review yet." });

            return Ok(adReviews);
        }

        /// <summary>
        /// Deletes an existing ad review
        /// </summary>
        /// <param name="adRatingId">The ID of the ad review to delete</param>
        /// <returns>Nothing or an appropriate error response</returns>
        [HttpDelete("ad/{adRatingId}")]
        [Authorize]
        public async Task<IActionResult> DeleteAdReview(int adRatingId)
        {
            var review = await _reviewService.GetReviewFromAdByAdRatingId(adRatingId);

            if (review == null) return NotFound(new { message = $"AdRating with id {adRatingId} not found" });

            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userId != review.RaterId) return Unauthorized(new { message = "Unauthorized access: You are not logged as the rater." });

            await _reviewService.DeleteAdReview(adRatingId);

            return NoContent();
        }

        /// <summary>
        /// Creates a new review for a user
        /// </summary>
        /// <param name="review">The user review data</param>
        /// <returns>Returns the created review or an appropriate error response</returns>
        [HttpPost("user")]
        [Authorize]
        public async Task<IActionResult> AddUserReview([FromBody] UserRating review)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userId == review.RatedId) return Conflict("You can't review yourself.");
            if (userId != review.RaterId) return Unauthorized(new { message = "Unauthorized access: You are not logged as the rater." });

            var reviewExists = await _reviewService.VerifyReviewFromUserByRaterId(review.RaterId, review.RatedId);

            if (reviewExists) return Conflict("The user already has a review on this user.");

            try
            {
                var newReview = await _reviewService.AddUserRating(review);

                if (newReview == null)
                    return NotFound("Invalid values for raterId and adId.");

                return Created("", newReview);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves all reviews received by a specific user
        /// </summary>
        /// <param name="userId">The ID of the user</param>
        /// <returns>A list of user reviews or a message if none exist</returns>
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserReviews(int userId)
        {
            var userReviews = await _reviewService.GetUserReviews(userId);

            if (userReviews == null) return NotFound($"The user with ID: {userId} does not exist!");

            if (userReviews.Count == 0) return Ok(new { message = "This user does not have any review yet." });

            return Ok(userReviews);
        }

        /// <summary>
        /// Deletes a specific user review
        /// </summary>
        /// <param name="userRatingId">The ID of the user review to delete</param>
        /// <returns>Nothing or an appropriate error response</returns>
        [HttpDelete("user/{userRatingId}")]
        [Authorize]
        public async Task<IActionResult> DeleteUserReview(int userRatingId)
        {
            var review = await _reviewService.GetReviewFromUserByUserRatingId(userRatingId);

            if (review == null) return NotFound(new { message = $"UserRating with id {userRatingId} not found" });

            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userId != review.RaterId) return Unauthorized(new { message = "Unauthorized access: You are not logged as the rater." });

            await _reviewService.DeleteUserReview(userRatingId);

            return NoContent();
        }

        /// <summary>
        /// Extracts the authenticated user’s ID from the current claims principal.
        /// </summary>
        /// <returns>The user ID if authenticated, otherwise null.</returns>
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return null;

            return userId;
        }
    }
}