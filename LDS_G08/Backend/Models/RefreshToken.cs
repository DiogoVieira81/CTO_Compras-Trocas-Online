using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.Models
{
    /// <summary>
    /// Represents a refresh token to renew a JWT session.
    /// </summary>
    public class RefreshToken
    {
        /// <summary>The unique identifier of the token (PK).</summary>
        [Key]
        public int RefreshTokenId { get; set; }

        /// <summary>The token itself.</summary>
        [Required]
        [StringLength(200)]
        public required string Token { get; set; }

        /// <summary>FK for the owner of the token.</summary>
        public int UserId { get; set; }

        /// <summary>The token's creation date.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>The token's expiration date.</summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>Indicates if the token as been revoked.</summary>
        public bool IsRevoked { get; set; } = false;

        /// <summary>Revokation date (if applyable).</summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>User navigation.</summary>
        public virtual User? User { get; set; }
    }
}