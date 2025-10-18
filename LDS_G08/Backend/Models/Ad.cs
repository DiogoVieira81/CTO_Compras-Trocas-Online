using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace Backend.Models
{
    /// <summary> Representa um anúncio/publicação. </summary>
    public class Ad
    {
        /// <summary>Identificador único do anúncio (PK).</summary>
        public int AdId { get; set; }

        /// <summary>ID da categoria deste anúncio. (FK)</summary>
        public int CategoryId { get; set; }

        /// <summary>ID do dono do anúncio. (FK)</summary>
        public int SellerId { get; set; }

        /// <summary>Título do anúncio.</summary>
        [StringLength(60, MinimumLength = 2)]
        public required string Title { get; set; }

        /// <summary>Preço do artigo.</summary>
        public decimal? Price { get; set; }

        /// <summary>Descrição do anúncio.</summary>
        [StringLength(300, MinimumLength = 5)]
        public string? Description { get; set; }

        /// <summary>Estado do artigo.</summary>
        public required string State { get; set; }

        /// <summary>Quantidade em stock.</summary>
        public required int Quantity { get; set; }

        /// <summary>Indicador da intenção de reposição do stock ~do produto.</summary>
        public required bool Restock { get; set; }

        /// <summary>Indica se o anúncio é de troca ou não.</summary>
        public required bool IsTrade { get; set; }

        /// <summary>Custo de envio associado.</summary>
        public decimal? SendingCost { get; set; }

        /// <summary>Média das avaliações do anúncio.</summary>
        public decimal? AvgRating { get; set; }

        /// <summary>Data de criação do anúncio.</summary>
        public required DateTime CreatedAt { get; set; }


        /// <summary>Categoria do anúncio.</summary>
        public required virtual Category Category { get; set; }

        /// <summary>Vendedor do anúncio.</summary>
        public required virtual User Seller { get; set; }

        /// <summary>Imagens associadas a este anúncio.</summary>
        public required virtual ICollection<ImageAd> Images { get; set; } = [];

        /// <summary>Denúncias deste anúncio.</summary>
        public required virtual ICollection<Report> Reports { get; set; } = [];

        /// <summary>Utilizadores que favoritaram este anúncio.</summary>
        public required virtual ICollection<Favorite> FavoritedBy { get; set; } = [];

        /// <summary>Avaliações feitas a este anúncio.</summary>
        public required virtual ICollection<AdRating> AdRatings { get; set; } = [];

        /// <summary>Compras deste anúncio.</summary>
        public required virtual ICollection<Transaction> Transactions { get; set; } = [];
    }
}
