using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    /// <summary> Avaliação de um utilizador (um utilizador a avaliar outro). </summary>
    public class UserRating
    {
        /// <summary>Identificador da avaliação (PK).</summary>
        public int UserRatingId { get; set; }

        /// <summary>ID do utilizador que foi avaliado. (FK)</summary>
        public int RatedId { get; set; }

        /// <summary>ID do utilizador que fez a avaliação. (FK)</summary>
        public int RaterId { get; set; }

        /// <summary>Valor da avaliação.</summary>
        public required int Rating { get; set; }

        /// <summary>Comentário opcional associado à avaliação.</summary>
        [StringLength(100, MinimumLength = 5)]
        public string? Comment { get; set; }

        /// <summary>URL opcional de imagem associada.</summary>
        [StringLength(200, MinimumLength = 5)]
        public string? ImageURL { get; set; }

        /// <summary>Data de criação da avaliação.</summary>
        public required DateTime CreatedAt { get; set; }

        /// <summary>Utilizador que foi avaliado.</summary>
        public required virtual User Rated { get; set; }

        /// <summary>Utilizador que avaliou.</summary>
        public required virtual User Rater { get; set; }
    }
}
