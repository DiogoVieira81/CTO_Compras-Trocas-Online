using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.Models
{
    /// <summary> The image associated to an ad. </summary>
    public class ImageAd
    {

        #region Attribute declaration

        /// <summary>The unique identifier of the image (PK).</summary>
        public int ImageId { get; set; }

        /// <summary>The id of the ad that the image belongs to (FK).</summary>
        public int AdId { get; set; }

        /// <summary>URL of the image.</summary>
        [StringLength(200, MinimumLength = 5)]
        public required string ImageURL { get; set; }

        #endregion

        #region Navigation Properties

        /// <summary>The ad that the image belongs to.</summary>
        public required virtual Ad Ad { get; set; }

        #endregion
    }
}