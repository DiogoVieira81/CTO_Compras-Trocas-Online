using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.Models
{
    /// <summary> A rating submitted by an user to another. </summary>
    public class UserRating
    {

        #region Attribute declaration

        /// <summary>The unique identifier of the rating (PK).</summary>
        public int UserRatingId { get; set; }

        /// <summary>The id of the rated user. (FK)</summary>
        public int RatedId { get; set; }

        /// <summary>The id of the user that submitted the rating. (FK)</summary>
        public int RaterId { get; set; }

        /// <summary>The rating given.</summary>
        public required int Rating { get; set; }

        /// <summary>An optional comment.</summary>
        [StringLength(100, MinimumLength = 5)]
        public string? Comment { get; set; }

        /// <summary>URL of the optional image attached.</summary>
        [StringLength(200, MinimumLength = 5)]
        public string? ImageURL { get; set; }

        /// <summary>The date of submission of the rating.</summary>
        public DateTime? CreatedAt { get; set; }

        #endregion

        #region Navigation properties

        /// <summary>The rated user.</summary>
        public virtual User? Rated { get; set; }

        /// <summary>The user that submitted the rating.</summary>
        public virtual User? Rater { get; set; }

        #endregion
    }
}