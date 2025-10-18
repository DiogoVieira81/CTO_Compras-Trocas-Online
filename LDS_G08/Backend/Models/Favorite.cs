namespace Backend.Models
{
    /// <summary> Representa um anúncio favoritado por um utilizador. </summary>
    public class Favorite
    {
        /// <summary>ID do utilizador que criou o favorito (FK).</summary>
        public int UserId { get; set; }

        /// <summary>ID do anúncio favoritado (FK).</summary>
        public int AdId { get; set; }

        /// /// <summary>Utilizador que favoritou.</summary>
        public required virtual User User { get; set; }

        /// <summary>Anúncio favorito.</summary>
        public required virtual Ad Ad { get; set; }
    }
}
