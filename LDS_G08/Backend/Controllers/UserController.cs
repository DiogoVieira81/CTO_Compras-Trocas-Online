using Backend.Models.DTOs;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    /// <summary>
    /// Controller responsible for the user profile endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        /// <summary>
        /// The user service
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Constructor method for the user controller
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="authService">The user service instance</param>
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Async method to get the public profile of a user.
        /// </summary>
        /// <param name="id">The id of the user</param>
        /// <returns>The public data of the user</returns>
        [HttpGet("{id}/public")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(PublicUserDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPublicProfile(int id)
        {
            var profile = await _userService.GetPublicProfileAsync(id);

            if (profile == null)
                return NotFound(new { message = "Profile not found" });

            return Ok(profile);
        }

        /// <summary>
        /// Async method to get the private profile of an authenticated user.
        /// </summary>
        /// <returns>The user's private data</returns>
        [HttpGet("myProfile")]
        [Authorize]
        [ProducesResponseType(typeof(PrivateUserDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            var profile = await _userService.GetPrivateProfileAsync(userId.Value);

            if (profile == null)
                return NotFound(new { message = "Profile not found" });

            return Ok(profile);
        }

        /// <summary>
        /// Async method to update the user information.
        /// </summary>
        /// <param name="updateDto">The new fields to update</param>
        /// <returns>A DTO with the updated data</returns>
        [HttpPut("myProfile")]
        [Authorize]
        [ProducesResponseType(typeof(PrivateUserDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateUserDTO updateDto)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            try
            {
                var updatedProfile = await _userService.UpdateProfileAsync(userId.Value, updateDto);

                if (updatedProfile == null)
                    return NotFound(new { message = "Profile not found." });

                return Ok(updatedProfile);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentNullException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Async method to change the password of the user
        /// </summary>
        /// <param name="passwordDto"></param>
        /// <param name="passwordDTO">DTO that contains the current and the new password</param>
        /// <exception cref="ArgumentNullException">Thrown if the user is not found in the database</exception>
        /// <exception cref="InvalidOperationException">Thrown if the inserted password differs from the actual password of the user</exception>
        [HttpPut("change-password")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangePassword([FromBody] changePasswordDTO passwordDto)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            try
            {
                await _userService.ChangePasswordAsync(userId.Value, passwordDto);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentNullException ex)
            {
                return NotFound(new { message = ex.Message });
            }

            return Ok();
        }

        /// <summary>
        /// Async method to get all the ads of a user.
        /// </summary>
        /// <param name="id">The id of the user</param>
        /// <returns>The ad list</returns>
        [HttpGet("{id}/ads")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserAds(int id)
        {
            var userExists = await _userService.UserExistsAsync(id);

            if (!userExists)
                return NotFound(new { message = "User not found" });

            var ads = await _userService.GetUserAdsAsync(id);

            return Ok(ads);
        }

        /// <summary>
        /// Deletes a user given its id.
        /// </summary>
        /// <param name="userId">The id of the user being deleted</param>
        /// <returns>Ok if the user is successfully deletd or NotFound if no user with the given id is found</returns>
        [HttpDelete("delete-user/{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var userIdLogged = GetCurrentUserId();

            if (userIdLogged == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userIdLogged != userId) return Conflict(new { message = "You are not logged as this user." });

            try
            {
                await _userService.DeleteUser(userId);
                return Ok(new { message = "User successfully deleted." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Method to get the id of the authenticated user from the JWT.
        /// </summary>
        /// <returns>The id of the user, or null if there is no token.</returns>
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return null;

            return userId;
        }
    }
}