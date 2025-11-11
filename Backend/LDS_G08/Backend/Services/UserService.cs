using Azure.Core;
using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    /// <summary>
    /// Service responsible for showing the user's data in it's profile or the profile of other users.
    /// </summary>
    public class UserService : IUserService
    {
        /// <summary>
        /// The context of the aplication's database
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Represents a service for managing ad.
        /// </summary>
        private readonly IAdService _adService;

        /// <summary>
        /// Constructor method for the user service
        /// </summary>
        /// <param name="context">The database context to work with</param>
        public UserService(ApplicationDbContext context, IAdService adService)
        {
            _context = context;
            _adService = adService;
        }

        /// <summary>
        /// Returns the public profile of a user.
        /// </summary>
        /// <param name="userId">The ID of the user</param>
        /// <returns>A DTO with the public data, or null if it doesn't exist</returns>
        public async Task<PublicUserDTO?> GetPublicProfileAsync(int userId)
        {
            return await _context.Users.
                Where(u => u.UserId == userId).
                Select(u => new PublicUserDTO
                {
                    UserId = u.UserId,
                    Name = u.Name,
                    Location = u.Location,
                    ProfileImage = u.ProfileImage,
                    AvgRating = u.AvgRating,
                }).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Returns the private info of a user, meaning only the owner of the profile has access to this information.
        /// </summary>
        /// <param name="userId">The ID of the user</param>
        /// <returns>A DTO with the private data, or null if it doesn't exist</returns>
        public async Task<PrivateUserDTO?> GetPrivateProfileAsync(int userId)
        {
            return await _context.Users.
                Where(u => u.UserId == userId).
                Select(u => new PrivateUserDTO
                {
                    UserId = u.UserId,
                    Name = u.Name,
                    Email = u.Email,
                    BirthDate = u.BirthDate,
                    Phone = u.Phone,
                    HashedPassword = AuthService.HashPassword(u.Password),
                    Location = u.Location,
                    ProfileImage = u.ProfileImage,
                    AvgRating = u.AvgRating,
                }).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Updates the chosen data in the user's profile.
        /// </summary>
        /// <param name="userId">The ID of the user</param>
        /// <param name="updateDto">The data to pudate</param>
        /// <returns>A DTO with the updated data, or null if the user doesn't exist</returns>
        public async Task<PrivateUserDTO?> UpdateProfileAsync(int userId, UpdateUserDTO updateDto)
        {
            User? user = await _context.Users.Where(u => u.UserId == userId).FirstOrDefaultAsync();

            if (user == null)
                throw new ArgumentNullException("The user with the id [" + userId + "] does not exist.");

            if (!string.IsNullOrWhiteSpace(updateDto.Name))
                user.Name = updateDto.Name;

            if (!string.IsNullOrWhiteSpace(updateDto.Location))
                user.Location = updateDto.Location;

            if (!string.IsNullOrWhiteSpace(updateDto.Phone))
            {
                var phoneExists = await _context.Users
                    .AnyAsync(u => u.Phone == updateDto.Phone && u.UserId != userId);

                if (phoneExists)
                    throw new InvalidOperationException("This phone number is already registered in the platform");

                user.Phone = updateDto.Phone;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.ProfileImage))
                user.ProfileImage = updateDto.ProfileImage;

            await _context.SaveChangesAsync();

            return await GetPrivateProfileAsync(userId);
        }

        /// <summary>
        /// Async method to change the password of the user
        /// </summary>
        /// <param name="userId">The id of the user that is changing the password</param>
        /// <param name="passwordDTO">DTO that contains the current and the new password</param>
        /// <exception cref="ArgumentNullException">Thrown if the user is not found in the database</exception>
        /// <exception cref="InvalidOperationException">Thrown if the inserted password differs from the actual password of the user</exception>
        public async Task ChangePasswordAsync(int userId, changePasswordDTO passwordDTO)
        {
            User? user = await _context.Users.Where(u => u.UserId == userId).FirstOrDefaultAsync();

            if (user == null)
                throw new ArgumentNullException("The user with the id [" + userId + "] does not exist.");

            if (passwordDTO != null)
            {
                if (!AuthService.VerifyPassword(passwordDTO.CurrentPassword, user.Password))
                    throw new InvalidOperationException("The introduced password is wrong");

                user.Password = AuthService.HashPassword(passwordDTO.NewPassword);

                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Async method to return a list of all the ads of a user.
        /// </summary>
        /// <param name="userId">The id of the user</param>
        /// <returns>The list with the user's ads</returns>
        public async Task<List<Ad>> GetUserAdsAsync(int userId)
        {
            return await _context.Ads
                .Where(a => a.SellerId == userId && a.Active)
                .Include(a => a.Images)
                .Include(a => a.Category)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Async method to check if a user exists.
        /// </summary>
        /// <param name="userId">The id of the user</param>
        /// <returns>True if the user exists, False otherwise</returns>
        public async Task<bool> UserExistsAsync(int userId)
        {
            return await _context.Users.AnyAsync(u => u.UserId == userId);
        }

        /// <summary>
        /// Deletes a user based on the specified user id. If the user has associated transactions, 
        /// reports, or ratings, the user is marked as deleted instead of being removed from the database. 
        /// Otherwise, the user and their associated ads are permanently removed.
        /// </summary>
        /// <param name="userId">The id of the user to be deleted.</param>
        /// <returns>
        /// true if the user was successfully marked as deleted or removed or false if the user does not exist.
        /// </returns>
        public async Task<bool> DeleteUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return false;
            }

            if (user.TransactionsAsBuyer.Any() || user.ReportsAuthored.Any() || user.AdRatingsPublished.Any() || user.UserRatingsPublished.Any())
            {
                user.IsDeleted = true;
                await _context.SaveChangesAsync();

                return true;
            }

            var ads = user.Ads.ToList();

            foreach (var ad in ads)
            {
                await _adService.DeleteAd(ad.AdId);
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}