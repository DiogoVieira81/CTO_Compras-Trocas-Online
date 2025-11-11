using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.Models
{
    /// <summary> The rating of an ad. </summary>
    public class AdRating
    {

        #region Attribute declaration

        /// <summary>The unique identifier of the rating (PK).</summary>
        public int AdRatingId { get; set; }

        /// <summary>The id of the ad (FK).</summary>
        public int AdId { get; set; }

        /// <summary>The id of the reviewer (FK).</summary>
        public int RaterId { get; set; }

        /// <summary>The rating given.</summary>
        public required int Rating { get; set; }

        /// <summary>An optional comment.</summary>
        [StringLength(100, MinimumLength = 5)]
        public string? Comment { get; set; }

        /// <summary>The URL of an attached image (optional).</summary>
        [StringLength(200, MinimumLength = 5)]
        public string? ImageURL { get; set; }

        /// <summary>The date at which the review was made.</summary>
        public DateTime? CreatedAt { get; set; }

        #endregion

        #region Navigation properties

        /// <summary>The rated ad.</summary>
        public virtual Ad? Ad { get; set; }

        /// <summary>The rater.</summary>
        public virtual User? Rater { get; set; }

        #endregion
    }
}