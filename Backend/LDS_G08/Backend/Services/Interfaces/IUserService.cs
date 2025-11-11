using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;

namespace Backend.Services.Interfaces
{
    public interface IUserService
    {
        /// <summary>
        /// Returns the public profile of a user.
        /// </summary>
        /// <param name="userId">The ID of the user</param>
        /// <returns>A DTO with the public data, or null if it doesn't exist</returns>
        Task<PublicUserDTO?> GetPublicProfileAsync(int userId);

        /// <summary>
        /// Returns the private info of a user, meaning only the owner of the profile has access to this information.
        /// </summary>
        /// <param name="userId">The ID of the user</param>
        /// <returns>A DTO with the private data, or null if it doesn't exist</returns>
        Task<PrivateUserDTO?> GetPrivateProfileAsync(int userId);

        /// <summary>
        /// Updates the chosen data in the user's profile.
        /// </summary>
        /// <param name="userId">The ID of the user</param>
        /// <param name="updateDto">The data to pudate</param>
        /// <returns>A DTO with the updated data, or null if the user doesn't exist</returns>
        Task<PrivateUserDTO?> UpdateProfileAsync(int userId, UpdateUserDTO updateDto);

        /// <summary>
        /// Async method to change the password of the user
        /// </summary>
        /// <param name="userId">The id of the user that is changing the password</param>
        /// <param name="passwordDTO">DTO that contains the current and the new password</param>
        /// <exception cref="ArgumentNullException">Thrown if the user is not found in the database</exception>
        /// <exception cref="InvalidOperationException">Thrown if the inserted password differs from the actual password of the user</exception>
        Task ChangePasswordAsync(int userId, changePasswordDTO passwordDTO);

        /// <summary>
        /// Async method to return a list of all the ads of a user.
        /// </summary>
        /// <param name="userId">The id of the user</param>
        /// <returns>The list with the user's ads</returns>
        Task<List<Ad>> GetUserAdsAsync(int userId);

        /// <summary>
        /// Async method to check if a user exists.
        /// </summary>
        /// <param name="userId">The id of the user</param>
        /// <returns>True if the user exists, False otherwise</returns>
        Task<bool> UserExistsAsync(int userId);

        /// <summary>
        /// Method to delete a user given based on their id.
        /// </summary>
        /// <param name="userId">The id of the user being deleted</param>
        /// <returns>True if the user was successfully deleted or marked as deleted, false if the user does not exist.</returns>
        Task<bool> DeleteUser(int userId);
    }
}