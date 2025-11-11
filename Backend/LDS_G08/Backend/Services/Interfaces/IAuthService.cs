using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Backend.Services.Interfaces
{
    public interface IAuthService
    {
        /// <summary>
        /// Async method to register a new user in the platform.
        /// </summary>
        /// <param name="request">The DTO that holds the information to be used in the registration, sent by the user</param>
        /// <returns>The DTO that holds the authentication response</returns>
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);

        /// <summary>
        /// Async method that authenticates an existing user
        /// </summary>
        /// <param name="request">The dto that holds the information sent by the user for the login</param>
        /// <returns>The DTO that holds the authentication response</returns>
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);

        /// <summary>
        /// Async method that renews the access token using the refresh token
        /// </summary>
        /// <param name="refreshTokenString">The string that identifies the refresh token</param>
        /// <returns>The DTO that holds the authentication response</returns>
        Task<AuthResponseDto> RefreshTokenAsync(string refreshTokenString);

        /// <summary>
        /// Async method to perform a global logout (revoke all the refresh tokens of a user).
        /// </summary>
        /// <param name="userId">The id of the user to globally logout</param>
        Task RevokeAllTokensAsync(int userId);
    }
}