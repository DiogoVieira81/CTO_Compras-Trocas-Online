namespace Backend.Models
{
    /// <summary> Avaliação de um anúncio. </summary>
    public class AdRating
    {
        /// <summary>Identificador da avaliação (PK).</summary>
        public int AdRatingId { get; set; }

        /// <summary>ID para o anúncio avaliado (FK).</summary>
        public int AdId { get; set; }

        /// <summary>ID do utilizador que avaliou o anúncio (FK).</summary>
        public int RaterId { get; set; }

        /// <summary>Valor da avaliação.</summary>
        public required int Rating { get; set; }

        /// <summary>Comentário opcional.</summary>
        public required string Comment { get; set; }

        /// <summary>URL de imagem opcional.</summary>
        public required string ImageURL { get; set; }

        /// <summary>Data de criação da avaliação.</summary>
        public required DateTime CreatedAt { get; set; }

        /// <summary>Anúncio avaliado.</summary>
        public required virtual Ad Ad { get; set; }

        /// <summary>Utilizador que avaliou.</summary>
        public required virtual User Rater { get; set; }
    }
}
