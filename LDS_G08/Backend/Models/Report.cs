using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    /// <summary> Denúncia feita por um utilizador a um anúncio. </summary>
    public class Report
    {
        /// <summary>Identificador da denúncia (PK).</summary>
        public int ReportId { get; set; }

        /// <summary>ID do autor da denúncia (FK).</summary>
        public int AuthorId { get; set; }

        /// <summary>ID do anúncio denunciado (FK).</summary>
        public int AdId { get; set; }

        /// <summary>Motivo da denúncia.</summary>
        public required string Reason { get; set; }

        /// <summary>Descrição detalhada do problema.</summary>
        [StringLength(300, MinimumLength = 5)]
        public string? Description { get; set; }

        /// <summary>Estado da denúncia.</summary>
        public required string State { get; set; } = "open";

        /// <summary>Data da criação da denúncia.</summary>
        public required DateTime CreatedAt { get; set; }

        /// <summary>Autor da denúncia.</summary>
        public required virtual User Author { get; set; }

        /// <summary>Anúncio denunciado.</summary>
        public required virtual Ad Ad { get; set; }
    }
}
