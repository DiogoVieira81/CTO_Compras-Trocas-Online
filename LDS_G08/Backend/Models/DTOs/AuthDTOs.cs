using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs
{
    /// <summary>
    /// DTO for a request for the registration of a new user.
    /// </summary>
    public class RegisterRequestDto
    {
        /// <summary>
        /// The name of the user
        /// </summary>
        [Required(ErrorMessage = "The name is mandatory")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name must have between 2 and 50 characters")]
        public required string Name { get; set; }

        /// <summary>
        /// The email of the user
        /// </summary>
        [Required(ErrorMessage = "The email is mandatory")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        [StringLength(50, MinimumLength = 5)]
        public required string Email { get; set; }

        /// <summary>
        /// The password of the user
        /// </summary>
        [Required(ErrorMessage = "The password is mandatory")]
        [StringLength(16, MinimumLength = 8, ErrorMessage = "The password must contain from 8 to 16 characters.")]
        public required string Password { get; set; }

        /// <summary>
        /// The birthdate of the user
        /// </summary>
        [Required(ErrorMessage = "The birthdate is mandatory")]
        public required DateTime BirthDate { get; set; }

        /// <summary>
        /// The phone number of the user
        /// </summary>
        [Required(ErrorMessage = "The phone number is mandatory")]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "The phone number must have excatly 14 characters (including country code)")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public required string Phone { get; set; }

        /// <summary>
        /// The user's location
        /// </summary>
        [Required(ErrorMessage = "The location is mandatory")]
        [StringLength(50, MinimumLength = 10)]
        public required string Location { get; set; }

        /// <summary>
        /// The user's profile image
        /// </summary>
        [Required(ErrorMessage = "The profile picture is required")]
        [StringLength(200, MinimumLength = 5)]
        public required string ProfileImage { get; set; }
    }

    /// <summary>
    /// DTO for a login request.
    /// </summary>
    public class LoginRequestDto
    {
        /// <summary>
        /// The email to be used for the login
        /// </summary>
        [Required(ErrorMessage = "The email is mandatory")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public required string Email { get; set; }

        /// <summary>
        /// The password to be user for the login
        /// </summary>
        [Required(ErrorMessage = "The password is mandatory")]
        public required string Password { get; set; }
    }

    /// <summary>
    /// DTO for the authentication response.
    /// </summary>
    public class AuthResponseDto
    {
        /// <summary>
        /// The user id
        /// </summary>
        public required int UserId { get; set; }

        /// <summary>
        /// The user's name
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// The user's email
        /// </summary>
        public required string Email { get; set; }

        /// <summary>
        /// Indicates if the user is an admin or not
        /// </summary>
        public required bool IsAdmin { get; set; }

        /// <summary>
        /// The short-lived access token that is generated on the authentication
        /// </summary>
        public required string AccessToken { get; set; }

        /// <summary>
        /// The long-lived access token that refreshes the short-lived one
        /// </summary>
        public required string RefreshToken { get; set; }

        /// <summary>
        /// The access token's expiration date
        /// </summary>
        public required DateTime ExpiresAt { get; set; }
    }

    /// <summary>
    /// DTO for the refresh token request.
    /// </summary>
    public class RefreshTokenRequestDto
    {
        /// <summary>
        /// The refresh token of the request
        /// </summary>
        [Required(ErrorMessage = "The refresh token is mandatory")]
        public required string RefreshToken { get; set; }
    }
}