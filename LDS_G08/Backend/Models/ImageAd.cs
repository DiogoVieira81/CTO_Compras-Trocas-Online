using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    /// <summary> Imagem associada a um anúncio. </summary>
    public class ImageAd
    {
        /// <summary>Identificador da imagem (PK).</summary>
        public int ImageId { get; set; }

        /// <summary>ID do anúncio (FK).</summary>
        public int AdId { get; set; }

        /// <summary>URL ou caminho da imagem.</summary>
        [StringLength(200, MinimumLength = 5)]
        public required string ImageURL { get; set; }

        /// <summary>Anúncio ao qual esta imagem pertence.</summary>
        public required virtual Ad Ad { get; set; }
    }
}
