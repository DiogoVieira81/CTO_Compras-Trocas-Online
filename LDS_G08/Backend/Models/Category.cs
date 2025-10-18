using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    /// <summary> Categoria de anúncios. </summary>
    public class Category
    {
        /// <summary>Identificador da categoria (PK).</summary>
        public int CategoryId { get; set; }

        /// <summary>Nome da categoria.</summary>
        [StringLength(20, MinimumLength = 2)]
        public required string Name { get; set; }

        /// <summary>Indica se a categoria foi aprovada.</summary>
        public required bool Approved { get; set; } = false;

        /// <summary>Anúncios pertencentes a esta categoria.</summary>
        public required virtual ICollection<Ad> Ads { get; set; } = [];
    }
}
