using Backend.Models;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    /// <summary>
    /// Controller responsible for the favorites endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class FavoriteController : ControllerBase
    {
        /// <summary>
        /// The favorite service
        /// </summary>
        private readonly IFavoriteService _favoriteService;

        /// <summary>
        /// Constructor method for the favorite controller
        /// </summary>
        /// <param name="favoriteService">The favorite service to use</param>
        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        /// <summary>
        /// Adds a new ad to a user's list of favorites.
        /// </summary>
        /// <param name="favorite">Favorite object containing the user ID and ad ID.</param>
        /// <returns>
        /// Returns the created Favorite with status 201 (Created),
        /// 400 (BadRequest) if the input is invalid,
        /// 404 (NotFound) if the user or ad does not exist,
        /// or 409 (Conflict) if the favorite already exists.
        /// </returns>
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Favorite>> Create([FromBody] Favorite favorite)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userId != favorite.UserId) return Unauthorized(new { message = "Unauthorized access: You are not logged as the user that has this favorite." });

            var existing = await _favoriteService.GetFavoriteById(favorite.UserId, favorite.AdId);
            if (existing != null)
                return Conflict("This ad is already a favorite for this user.");

            var newFavorite = await _favoriteService.AddFavorite(favorite);

            if (newFavorite == null) return NotFound("Invalid values for userId and adId");

            return Created("", newFavorite);
        }

        /// <summary>
        /// Deletes a favorite for a given user and ad.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="adId">The ID of the ad.</param>
        /// <returns>
        /// Returns 204 (NoContent) if deleted successfully,
        /// or 404 (NotFound) if the favorite was not found.
        /// </returns>
        [HttpDelete("{userId}/{adId}")]
        [Authorize]
        public async Task<IActionResult> Delete(int userId, int adId)
        {
            var userIdLogged = GetCurrentUserId();

            if (userIdLogged == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userIdLogged != userId) return Unauthorized(new { message = "Unauthorized access: You are not logged as the user that has this favorite." });

            try
            {
                await _favoriteService.DeleteFavorite(userId, adId);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Favorite with userId {userId} and adId {adId} not found");
            }

            return NoContent();
        }

        /// <summary>
        /// Retrieves all favorites belonging to a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>
        /// Returns a list of the user's favorites,
        /// or 404 (NotFound) if the user has no favorites.
        /// </returns>
        [HttpGet("{userId}")]
        [Authorize]
        public async Task<IActionResult> GetFavorites(int userId)
        {
            var userIdLogged = GetCurrentUserId();

            if (userIdLogged == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userIdLogged != userId) return Unauthorized(new { message = "Unauthorized access: You are not logged as this user." });

            var favorites = await _favoriteService.GetUserFavorites(userId);

            if (favorites == null || !favorites.Any())
            {
                return NotFound($"The user {userId} has no favorites!");
            }

            return Ok(favorites);
        }

        /// <summary>
        /// Retrieves recommended ads for a user based on their favorite categories.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>
        /// Returns a list of recommended ads,
        /// or 404 (NotFound) if the user does not exist.
        /// </returns>
        [HttpGet("{userId}/frontpage")]
        [Authorize]
        public async Task<IActionResult> GetRecommendedFavorites(int userId)
        {
            var userIdLogged = GetCurrentUserId();

            if (userIdLogged == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userIdLogged != userId) return Unauthorized(new { message = "Unauthorized access: You are not logged as this user." });

            var recommendedFavorites = await _favoriteService.getRecommendedFavorites(userId);

            if (recommendedFavorites == null) return NotFound($"The user with ID: {userId} does not exist!");

            return Ok(recommendedFavorites);
        }

        /// <summary>
        /// Retrieves ads for the guest homepage (non-authenticated users).
        /// </summary>
        /// <returns>Returns a list of all available ads.</returns>
        [HttpGet("guest/frontpage")]
        public async Task<IActionResult> GetGuestFrontpage()
        {
            var ads = await _favoriteService.GetGuestFrontpageAds();
            return Ok(ads);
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