using Backend.Models.Enums;

namespace Backend.Models
{
    /// <summary> The purchase of an ad by a user. </summary>
    public class Transaction
    {

        #region Attribute declaration

        /// <summary>The unique identifier of the transaction (PK).</summary>
        public int TransactionId { get; set; }

        /// <summary>The id of the buyer (FK).</summary>
        public int BuyerId { get; set; }

        /// <summary>The id of the bought ad (FK).</summary>
        public int AdId { get; set; }

        /// <summary>The date of the purchase.</summary>
        public required DateTime CreatedAt { get; set; }

        /// <summary>The total value of the transaction.</summary>
        public required decimal Value { get; set; }

        /// <summary>The amount of product purchased.</summary>
        public required int Quantity { get; set; }

        /// <summary>The state of the transaction.</summary>
        public required TransactionState State { get; set; }

        /// <summary>The used payment method.</summary>
        public required PaymentMethod PaymentMethod { get; set; } = PaymentMethod.porSelecionar;

        #endregion

        #region Navigation properties

        /// <summary>The buyer.</summary>
        public virtual User? Buyer { get; set; }

        /// <summary>The bought ad.</summary>
        public virtual Ad? Ad { get; set; }

        #endregion
    }
}