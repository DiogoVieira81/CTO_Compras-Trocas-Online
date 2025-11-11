using Backend.Models.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    /// <summary>
    /// Controller responsible for the authentication endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        /// <summary>
        /// The authentication service
        /// </summary>
        private readonly AuthService _authService;

        /// <summary>
        /// Constructor method for the authentication controller
        /// </summary>
        /// <param name="authService">The authentication service to use</param>
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Async method for registering a new user.
        /// </summary>
        /// <param name="request">The DTO that contains the data to be used in the registration, coming in the request's body</param>
        /// <returns>A response that contains the data of the user and an access token, or a bad request in case of an error with the request</returns>
        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            try
            {
                var response = await _authService.RegisterAsync(request);
                return CreatedAtAction(nameof(Register), new { id = response.UserId }, response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Authenticates an existing user.
        /// </summary>
        /// <param name="request">The DTO that contains the login credentials, coming in the request's body</param>
        /// <returns>
        /// A response that contains the data of the user and an access token,
        /// or a 401 error code (unauthorized) if an error occurs
        /// </returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                if (ex is UnauthorizedAccessException || ex is InvalidOperationException)
                {
                    return Unauthorized(new { message = ex.Message });
                }
                else
                    throw;
            }
        }

        /// <summary>
        /// Renews the access token using a valid refresh token.
        /// </summary>
        /// <param name="request">The DTO that contains the refresh token data, coming from the request'a body</param>
        /// <returns>
        /// A response with the new access token, or a 401 error code (Unauthorized) if an error occurs
        /// </returns>
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {
            try
            {
                var response = await _authService.RefreshTokenAsync(request.RefreshToken);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Performs a glogal logout for an authenticated user, revoking all of his refresh tokens.
        /// </summary>
        /// <returns>A confirmation message, or an error message if the user is not authenticated</returns>
        [HttpPost("logout")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Logout()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            await _authService.RevokeAllTokensAsync(userId);

            return Ok(new { message = "Logout was successful" });
        }

        /// <summary>
        /// Endpoint for testing if the user is authenticated.
        /// </summary>
        /// <returns>A response with the data of the authenticated user</returns>
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var name = User.FindFirst(ClaimTypes.Name)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var isAdmin = User.FindFirst("IsAdmin")?.Value;

            return Ok(new
            {
                userId,
                name,
                email,
                isAdmin = bool.Parse(isAdmin ?? "false")
            });
        }
    }
}