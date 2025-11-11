using Backend.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs
{
    public class AdDTO
    {
        /// <summary>Unique identifier of the ad (PK).</summary>
        public int AdId { get; set; }

        /// <summary>The name of the category of the ad.</summary>
        public string? CategoryName { get; set; }

        /// <summary>The id of the ad's owner (FK).</summary>
        public int SellerId { get; set; }

        /// <summary>The ad's title.</summary>
        [StringLength(60, MinimumLength = 2)]
        public required string Title { get; set; }

        /// <summary>The product's price.</summary>
        public decimal? Price { get; set; }

        /// <summary>The ad's description.</summary>
        [StringLength(300, MinimumLength = 5)]
        public string? Description { get; set; }

        /// <summary>The product's state.</summary>
        public required AdState State { get; set; }

        /// <summary>The amount of product in stock.</summary>
        public required int Quantity { get; set; }

        /// <summary>Indicates if the ad is going to be restocked or not.</summary>
        public required bool Restock { get; set; }

        /// <summary>Indicates if the owner accepts trades or not.</summary>
        public required bool IsTrade { get; set; }

        /// <summary>The associated sending cost.</summary>
        public decimal? SendingCost { get; set; }

        /// <summary>The creation date of the ad.</summary>
        public DateTime CreatedAt { get; set; }

        public List<AdRatingDTO>? Ratings { get; set; }
    }

    public class AdRatingDTO
    {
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
        public required DateTime CreatedAt { get; set; }
    }
}