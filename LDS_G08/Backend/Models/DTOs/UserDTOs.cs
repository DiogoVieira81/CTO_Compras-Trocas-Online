using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs
{

    /// <summary>
    /// DTO to get de publically accessible information of a user
    /// </summary>
    public class PublicUserDTO
    {
        /// <summary>The user's unique identifier.</summary>
        [Required(ErrorMessage = "The user id is mandatory")]
        public required int UserId { get; set; }

        /// <summary>The user's name.</summary>
        [Required(ErrorMessage = "The name is mandatory")]
        [StringLength(50, MinimumLength = 2)]
        public required string Name { get; set; }

        /// <summary>Textual location of the user.</summary>
        [Required(ErrorMessage = "The location is mandatory")]
        [StringLength(50, MinimumLength = 10)]
        public required string Location { get; set; }

        /// <summary>URL of the profile image.</summary>
        [Required(ErrorMessage = "The profile image url is mandatory")]
        [StringLength(200, MinimumLength = 5)]
        public required string ProfileImage { get; set; }

        /// <summary>Average of the ratings received.</summary>
        public decimal? AvgRating { get; set; }
    }

    /// <summary>
    /// DTO to get the private information of a user
    /// </summary>
    public class PrivateUserDTO : PublicUserDTO
    {
        /// <summary>The user's email address.</summary>
        [Required(ErrorMessage = "The email is mandatory")]
        [StringLength(50, MinimumLength = 5)]
        public required string Email { get; set; }

        /// <summary>Hash of the user's password.</summary>
        [Required(ErrorMessage = "The hashed password is mandatory")]
        [StringLength(200, MinimumLength = 8)]
        public required string HashedPassword { get; set; }

        /// <summary>The user's birthdate.</summary>
        [Required(ErrorMessage = "The bitthdate is mandatory")]
        public required DateTime BirthDate { get; set; }

        /// <summary>The user's phone number.</summary>
        [Required(ErrorMessage = "The phone number is mandatory")]
        [StringLength(14, MinimumLength = 14)]
        public required string Phone { get; set; }
    }

    /// <summary>
    /// DTO for editing the informations of the user
    /// </summary>
    public class UpdateUserDTO
    {
        /// <summary>The user's name.</summary>
        [StringLength(50, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 50 caracteres")]
        public string? Name { get; set; }

        /// <summary>Textual location of the user.</summary>
        [StringLength(50, MinimumLength = 10, ErrorMessage = "A localização deve ter entre 10 e 50 caracteres")]
        public string? Location { get; set; }

        /// <summary>The user's phone number.</summary>
        [StringLength(14, MinimumLength = 14, ErrorMessage = "O telefone deve ter 14 caracteres")]
        [Phone(ErrorMessage = "Telefone inválido")]
        public string? Phone { get; set; }

        /// <summary>URL of the profile image.</summary>
        [StringLength(200, MinimumLength = 5, ErrorMessage = "A URL deve ter entre 5 e 200 caracteres")]
        [Url(ErrorMessage = "URL inválida")]
        public string? ProfileImage { get; set; }
    }

    /// <summary>
    /// DTO for changing the current password of a user into a new one
    /// </summary>
    public class changePasswordDTO
    {
        /// <summary>The user's current password.</summary>
        [Required(ErrorMessage = "The current password is mandatory")]
        [StringLength(200, MinimumLength = 8)]
        public required string CurrentPassword { get; set; }

        /// <summary>The password that is going to replace the current one.</summary>
        [Required(ErrorMessage = "The new password is mandatory")]
        [StringLength(200, MinimumLength = 8)]
        public required string NewPassword { get; set; }
    }
}