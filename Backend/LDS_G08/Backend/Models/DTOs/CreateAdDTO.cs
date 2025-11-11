using Backend.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs
{


    public class CreateAdDto
    {
        [Required]
        [StringLength(60, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [StringLength(300, MinimumLength = 5)]
        public string? Description { get; set; }

        public decimal? Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public int SellerId { get; set; }

        public int CategoryId { get; set; } = 0;

        [Required]
        public AdState State { get; set; } = 0;

        [Required]
        public bool IsTrade { get; set; }

        [Required]
        public bool Restock { get; set; }

        public decimal? SendingCost { get; set; }
    }
}