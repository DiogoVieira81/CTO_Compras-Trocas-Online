namespace Backend.Models
{
    /// <summary> Transacção/compra de um anúncio por um utilizador. </summary>
    public class Transaction
    {
        /// <summary>Identificador da transacção (PK).</summary>
        public int TransactionId { get; set; }

        /// <summary>ID do comprador (FK).</summary>
        public int BuyerId { get; set; }

        /// <summary>ID do anúncio comprado (FK).</summary>
        public int AdId { get; set; }

        /// <summary>Data de realização da compra.</summary>
        public required DateTime CreatedAt { get; set; }

        /// <summary>Valor total da compra.</summary>
        public required decimal Value { get; set; }

        /// <summary>Quantidade do produto comprada.</summary>
        public required int Quantity { get; set; }

        /// <summary>Estado da transacção.</summary>
        public required string State { get; set; }

        /// <summary>Método de pagamento utilizado.</summary>
        public required string PaymentMethod { get; set; }

        /// <summary>Comprador.</summary>
        public required virtual User Buyer { get; set; }

        /// <summary>Anúncio.</summary>
        public required virtual Ad Ad { get; set; }
    }
}
