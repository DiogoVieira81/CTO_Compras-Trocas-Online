using Backend.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Backend.Models
{
    /// <summary> A report submitted by a user about an ad. </summary>
    public class Report
    {

        #region Attribute declaration

        /// <summary>The unique identifier of the report (PK).</summary>
        public int ReportId { get; set; }

        /// <summary>The id of the user that submitted the report (FK).</summary>
        public int AuthorId { get; set; }

        /// <summary>The id of the reported ad (FK).</summary>
        public int AdId { get; set; }

        /// <summary>The report's cause.</summary>
        public required ReportReason Reason { get; set; }

        /// <summary>Optional description of the report's case.</summary>
        [StringLength(300, MinimumLength = 5)]
        public string? Description { get; set; }

        /// <summary>The state of the report.</summary>
        public required ReportState State { get; set; } = ReportState.analise;

        /// <summary>The report's submission date.</summary>
        public required DateTime CreatedAt { get; set; }

        #endregion

        #region Navigation properties

        /// <summary>The author of the report.</summary>
        public virtual User? Author { get; set; }

        /// <summary>The reported ad.</summary>
        public virtual Ad? Ad { get; set; }

        #endregion
    }
}