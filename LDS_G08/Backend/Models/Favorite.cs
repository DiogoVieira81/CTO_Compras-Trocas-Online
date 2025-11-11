using System.Text.Json.Serialization;

namespace Backend.Models
{
    /// <summary> Represents an ad that has been favorited by a user. </summary>
    public class Favorite
    {

        #region Attribute declaration

        /// <summary>The id of the user that favorited the ad (FK).</summary>
        public int UserId { get; set; }

        /// <summary>The id of the favorited ad (FK).</summary>
        public int AdId { get; set; }

        #endregion

        #region Navigation properties

        /// /// <summary>The user that favorited the ad.</summary>
        [JsonIgnore]
        public virtual User? User { get; set; }

        /// <summary>The favorited ad.</summary>
        [JsonIgnore]
        public virtual Ad? Ad { get; set; }

        #endregion
    }
}