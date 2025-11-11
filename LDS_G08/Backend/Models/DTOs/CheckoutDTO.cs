using Backend.Models.Enums;

namespace Backend.Models.DTOs
{
    public class CheckoutDto
    {
        public required PaymentMethod PaymentMethod { get; set; }
    }

    public class CheckoutResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalValue { get; set; }
    }
}