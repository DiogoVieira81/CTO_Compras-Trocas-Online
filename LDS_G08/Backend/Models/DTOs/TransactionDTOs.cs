using Backend.Models.Enums;

namespace Backend.Models.DTOs
{
    /// <summary>
    /// DTO for the visualization of a transaction.
    /// </summary>
    public class TransactionDTO
    {
        /// <summary>The transaction's ID.</summary>
        public int TransactionId { get; set; }

        /// <summary>Creation Date.</summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>Total value.</summary>
        public decimal Value { get; set; }

        /// <summary>Amount bought.</summary>
        public int Quantity { get; set; }

        /// <summary>The transaction's state.</summary>
        public TransactionState State { get; set; }

        /// <summary>The chosen payment method.</summary>
        public PaymentMethod PaymentMethod { get; set; }

        /// <summary>Basic info of the ad.</summary>
        public required AdSummaryDTO Ad { get; set; }

        /// <summary>The info of the buyer.</summary>
        public PublicUserDTO? Buyer { get; set; }
    }

    /// <summary>
    /// DTO for the basic information of an ad to include in a transaction.
    /// </summary>
    public class AdSummaryDTO
    {
        /// <summary>The ad's ID.</summary>
        public int AdId { get; set; }

        /// <summary>The ad's title.</summary>
        public required string Title { get; set; }

        /// <summary>The price listed in the ad.</summary>
        public decimal? Price { get; set; }

        /// <summary>The main image of the ad.</summary>
        public string? ImageUrl { get; set; }

        /// <summary>The seller's name.</summary>
        public required string SellerName { get; set; }

        /// <summary>The seller's ID.</summary>
        public int SellerId { get; set; }
    }

    /// <summary>
    /// DTO for updating the state of an order.
    /// </summary>
    public class UpdateOrderStateDTO
    {
        /// <summary>The new state.</summary>
        public required TransactionState State { get; set; }
    }
}