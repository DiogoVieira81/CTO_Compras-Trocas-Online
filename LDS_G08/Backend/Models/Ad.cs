using Backend.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.Models
{
    /// <summary> Represents an ad. </summary>
    public class Ad
    {
        #region Attribute declaration

        /// <summary>Unique identifier of the ad (PK).</summary>
        public int AdId { get; set; }

        /// <summary>The id of the category of the ad (FK).</summary>
        public int CategoryId { get; set; }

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

        /// <summary>The average of the ad's ratings.</summary>
        public decimal? AvgRating { get; set; }

        public required Approval Approval { get; set; }

        public required bool Active { get; set; }

        /// <summary>The creation date of the ad.</summary>
        public DateTime CreatedAt { get; set; }

        public DateTime? OutOfStockAt { get; set; }

        #endregion

        #region navigation properties

        /// <summary>The ad's category.</summary>
        public virtual Category? Category { get; set; }

        /// <summary>The seller of the Ad.</summary>
        [JsonIgnore]
        public virtual User? Seller { get; set; }

        /// <summary>The ad's images.</summary>
        public required virtual ICollection<ImageAd> Images { get; set; } = [ ];

        /// <summary>Reports submitted about this ad.</summary>
        public required virtual ICollection<Report> Reports { get; set; } = [ ];

        /// <summary>The users that saved this ad as "favorite".</summary>
        public required virtual ICollection<Favorite> FavoritedBy { get; set; } = [ ];

        /// <summary>This ad's ratings.</summary>
        public required virtual ICollection<AdRating> AdRatings { get; set; } = [ ];

        /// <summary>The purchases of this ad.</summary>
        public required virtual ICollection<Transaction> Transactions { get; set; } = [ ];

        #endregion
    }
}