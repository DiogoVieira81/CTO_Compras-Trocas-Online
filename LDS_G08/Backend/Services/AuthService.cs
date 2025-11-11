using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Backend.Services
{
    /// <summary>
    /// Service responsible for the authentication and generation of JWT tokens.
    /// </summary>
    public class AuthService : IAuthService
    {
        /// <summary>
        /// The context of the aplication's database
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// The setting to use for the configuration of the JWT
        /// </summary>
        private readonly JwtSettings _jwtSettings;

        /// <summary>
        /// Constructor method for the authentication service
        /// </summary>
        /// <param name="context">The database context to work with</param>
        /// <param name="jwtSettings">The settings to use for the authentication configurations</param>
        public AuthService(ApplicationDbContext context, IOptions<JwtSettings> jwtSettings)
        {
            _context = context;
            _jwtSettings = jwtSettings.Value;
        }

        /// <summary>
        /// Async method to register a new user in the platform.
        /// </summary>
        /// <param name="request">The DTO that holds the information to be used in the registration, sent by the user</param>
        /// <returns>The DTO that holds the authentication response</returns>
        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                throw new InvalidOperationException("This email is already associated to another account");
            }

            if (await _context.Users.AnyAsync(u => u.Phone == request.Phone))
            {
                throw new InvalidOperationException("This phone number is already associated to another account");
            }

            var age = DateTime.UtcNow.Year - request.BirthDate.Year;
            if (request.BirthDate.Date > DateTime.UtcNow.AddYears(-age)) age--;

            if (age < 18)
            {
                throw new InvalidOperationException("You have to be at least 18 to register in the platform");
            }

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Password = HashPassword(request.Password),
                BirthDate = request.BirthDate,
                Phone = request.Phone,
                Location = request.Location,
                ProfileImage = request.ProfileImage,
                IsAdmin = false,
                IsDeleted = false,

                Ads = [ ],
                RatingsReceived = [ ],
                UserRatingsPublished = [ ],
                AdRatingsPublished = [ ],
                ReportsAuthored = [ ],
                Favorites = [ ],
                TransactionsAsBuyer = [ ],
                RefreshTokens = [ ]
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var accessToken = GenerateAccessToken(user);
            var refreshToken = await GenerateRefreshTokenAsync(user.UserId);

            return new AuthResponseDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                IsAdmin = user.IsAdmin,
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes)
            };
        }

        /// <summary>
        /// Async method that authenticates an existing user
        /// </summary>
        /// <param name="request">The DTO that holds the information sent by the user for the login</param>
        /// <returns>The DTO that holds the authentication response</returns>
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
            {
                throw new UnauthorizedAccessException("The email or the password are incorrect");
            }

            if (user.LockedUntil.HasValue && user.LockedUntil.Value > DateTime.UtcNow)
            {
                var minutesRemaining = (int)(user.LockedUntil.Value - DateTime.UtcNow).TotalMinutes;
                throw new InvalidOperationException(
                    $"The account was temporarely blocked due to several failed login attempts. " +
                    $"Try again in {minutesRemaining} minutes."
                );
            }

            if (user.LockedUntil.HasValue && user.LockedUntil.Value <= DateTime.UtcNow)
            {
                user.LockedUntil = null;
                user.FailedLoginAttempts = 0;
                await _context.SaveChangesAsync();
            }

            if (!VerifyPassword(request.Password, user.Password))
            {
                user.FailedLoginAttempts++;

                if (user.FailedLoginAttempts >= 5)
                {
                    user.LockedUntil = DateTime.UtcNow.AddMinutes(30);
                    await _context.SaveChangesAsync();

                    throw new InvalidOperationException(
                        "The account was blocked for 30 minutes due to multiple failed login attemps."
                    );
                }

                await _context.SaveChangesAsync();
                throw new UnauthorizedAccessException("The email or the password are incorrect");
            }

            user.FailedLoginAttempts = 0;
            user.LockedUntil = null;
            await _context.SaveChangesAsync();

            var accessToken = GenerateAccessToken(user);
            var refreshToken = await GenerateRefreshTokenAsync(user.UserId);

            return new AuthResponseDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                IsAdmin = user.IsAdmin,
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes)
            };
        }

        /// <summary>
        /// Async method that renews the access token using the refresh token
        /// </summary>
        /// <param name="refreshTokenString">The string that identifies the refresh token</param>
        /// <returns>The DTO that holds the authentication response</returns>
        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshTokenString)
        {
            var refreshToken = await _context.Set<RefreshToken>()
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == refreshTokenString);

            if (refreshToken == null || refreshToken.IsRevoked || refreshToken.ExpiresAt < DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("The refresh token is invalid or has expired");
            }

            var user = refreshToken.User ?? throw new InvalidOperationException("User not found");

            refreshToken.IsRevoked = true;
            refreshToken.RevokedAt = DateTime.UtcNow;

            var accessToken = GenerateAccessToken(user);
            var newRefreshToken = await GenerateRefreshTokenAsync(user.UserId);

            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                IsAdmin = user.IsAdmin,
                AccessToken = accessToken,
                RefreshToken = newRefreshToken.Token,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes)
            };
        }

        /// <summary>
        /// Async method to perform a global logout (revoke all the refresh tokens of a user).
        /// </summary>
        /// <param name="userId">The id of the user to globally logout</param>
        public async Task RevokeAllTokensAsync(int userId)
        {
            var tokens = await _context.Set<RefreshToken>()
                .Where(rt => rt.UserId == userId && !rt.IsRevoked)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
                token.RevokedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Generates a JWT access token for a user.
        /// </summary>
        /// <param name="user">The user that is getting the access token</param>
        /// <returns>The access token</returns>
        private string GenerateAccessToken(User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, user.Name),
                new(ClaimTypes.Email, user.Email),
                new("IsAdmin", user.IsAdmin.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Async method that generates a new refresh token and saves it to the DB.
        /// </summary>
        /// <param name="userId">The id of the user that is going to recieve the refresh token</param>
        /// <returns>The refresh token</returns>
        private async Task<RefreshToken> GenerateRefreshTokenAsync(int userId)
        {
            var refreshToken = new RefreshToken
            {
                Token = GenerateSecureToken(),
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationInDays)
            };

            _context.Set<RefreshToken>().Add(refreshToken);
            await _context.SaveChangesAsync();

            return refreshToken;
        }

        /// <summary>
        /// Generates a random, secure token.
        /// </summary>
        /// <returns>The random token</returns>
        private static string GenerateSecureToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        /// <summary>
        /// Creates an hashed password with BCrypt.
        /// </summary>
        /// <param name="password">The password to encrypt</param>
        /// <returns>The hashed password</returns>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verifies if the password corresponds with the hashed password.
        /// </summary>
        /// <param name="password">The non-encrypted password</param>
        /// <param name="hash">The encrypted password</param>
        /// <returns>True, if the password and the hashed one correspond, and false otherwise</returns>
        public static bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}