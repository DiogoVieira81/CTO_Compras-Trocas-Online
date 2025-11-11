namespace Backend.Models
{
    /// <summary>
    /// Settings for the generation and validation of JWTs.
    /// </summary>
    public class JwtSettings
    {
        /// <summary>Secret key to sign the tokens.</summary>
        public required string SecretKey { get; set; }

        /// <summary>The token issuer.</summary>
        public required string Issuer { get; set; }

        /// <summary>The token's audience.</summary>
        public required string Audience { get; set; }

        /// <summary>The token's expiration time (in minutes).</summary>
        public int ExpirationInMinutes { get; set; }

        /// <summary>The refresh token's expiration time (in days).</summary>
        public int RefreshTokenExpirationInDays { get; set; }
    }
}