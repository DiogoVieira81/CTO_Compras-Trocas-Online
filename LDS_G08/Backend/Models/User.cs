using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.Models
{
    /// <summary>
    /// Represents a user in the app.
    /// </summary>
    /// <remarks>
    /// Contains the user's basic properties and his collections.
    /// </remarks>
    public class User
    {
        /// <summary>The user's unique identifier (PK).</summary>
        public int UserId { get; set; }

        /// <summary>The user's name.</summary>
        [StringLength(50, MinimumLength = 2)]
        public required string Name { get; set; }

        /// <summary>The user's email address.</summary>
        [StringLength(50, MinimumLength = 5)]
        public required string Email { get; set; }

        /// <summary>The user's birthdate.</summary>
        public required DateTime BirthDate { get; set; }

        /// <summary>The user's phone number.</summary>
        [StringLength(14, MinimumLength = 14)]
        public required string Phone { get; set; }

        /// <summary>Hash of the user's password.</summary>
        [StringLength(200, MinimumLength = 8)]
        public required string Password { get; set; }

        /// <summary>Textual location of the user.</summary>
        [StringLength(50, MinimumLength = 10)]
        public required string Location { get; set; }

        /// <summary>URL of the profile image.</summary>
        [StringLength(200, MinimumLength = 5)]
        public required string ProfileImage { get; set; }

        /// <summary>Indicator of the role of the user (whether he is an admin or not).</summary>
        public required bool IsAdmin { get; set; }

        /// <summary>Average of the ratings received.</summary>
        public decimal? AvgRating { get; set; }

        /// <summary>Number of failed login attempts.</summary>
        public int FailedLoginAttempts { get; set; } = 0;

        /// <summary>The date at which the account will be unlocked.</summary>
        public DateTime? LockedUntil { get; set; }

        /// <summary>Indicates whether the user account is deleted.</summary>
        public required bool IsDeleted { get; set; } = false;

        /// <summary> Ads published by this user.</summary>
        public required virtual ICollection<Ad> Ads { get; set; } = [ ];

        /// <summary>Ratings published by other users about this.</summary>
        public required virtual ICollection<UserRating> RatingsReceived { get; set; } = [ ];

        /// <summary>Ratings that this user published on other users.</summary>
        public required virtual ICollection<UserRating> UserRatingsPublished { get; set; } = [ ];

        /// <summary>Ratings that this user published on ads.</summary>
        [JsonIgnore]
        public virtual ICollection<AdRating>? AdRatingsPublished { get; set; } = [ ];

        /// <summary>Reports that this user submitted.</summary>
        public required virtual ICollection<Report> ReportsAuthored { get; set; } = [ ];

        /// <summary>The ads that the user favorited.</summary>
        public required virtual ICollection<Favorite> Favorites { get; set; } = [ ];

        /// <summary>The user's transaction history.</summary>
        public required virtual ICollection<Transaction> TransactionsAsBuyer { get; set; } = [ ];

        /// <summary>The user's refresh tokens.</summary>
        public required virtual ICollection<RefreshToken> RefreshTokens { get; set; } = [ ];
    }
}