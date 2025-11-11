using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.Models
{
    /// <summary> The categories that an ad can belong to. </summary>
    public class Category
    {

        #region Attribute declaration

        /// <summary>Unique identifier of the category (PK).</summary>
        public int CategoryId { get; set; }

        /// <summary>The category's name.</summary>
        [StringLength(20, MinimumLength = 2)]
        public required string Name { get; set; }

        /// <summary>
        /// Indicates if the category was approved by the platform administrators 
        /// (category suggestions have the default value "false").
        /// </summary>
        public required bool Approved { get; set; } = false;

        /// <summary>Indicates if the category is deleted.</summary>
        public required bool IsDeleted { get; set; } = false;

        #endregion

        #region Navigation properties

        /// <summary>The ads that have this category.</summary>
        public required virtual ICollection<Ad> Ads { get; set; } = [ ];

        #endregion
    }
}