using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    /// <summary>
    /// Representa um utilizador da aplicação.
    /// </summary>
    /// <remarks>
    /// Contém propriedades básicas do utilizador e colecções de entidades relacionadas.
    /// </remarks>
    public class User
    {
        /// <summary>Identificador único do utilizador (PK).</summary>
        public int UserId { get; set; }

        /// <summary>Nome completo do utilizador.</summary>
        [StringLength(50, MinimumLength = 2)]
        public required string Name { get; set; }

        /// <summary>Endereço de e-mail do utilizador.</summary>
        [StringLength(50, MinimumLength = 5)]
        public required string Email { get; set; }

        /// <summary>Data de nascimento do utilizador.</summary>
        public required DateTime BirthDate { get; set; }

        /// <summary>Número de telefone.</summary>
        [StringLength(14, MinimumLength = 14)]
        public required string Phone { get; set; }

        /// <summary>Hash da password do utilizador.</summary>
        [StringLength(16, MinimumLength = 8)]
        public required string Password { get; set; }

        /// <summary>Localização textual.</summary>
        [StringLength(50, MinimumLength = 10)]
        public required string Location { get; set; }

        /// <summary>URL da imagem de perfil.</summary>
        [StringLength(200, MinimumLength = 5)]
        public required string ProfileImage { get; set; }

        /// <summary>Indicador do estatuto do utilizador (administrador ou não).</summary>
        public required bool IsAdmin { get; set; }

        /// <summary>Média das avaliações recebidas.</summary>
        public decimal? AvgRating { get; set; }

        /// <summary> Anúncios publicados por este utilizador. </summary>
        public required virtual ICollection<Ad> Ads { get; set; } = [];

        /// <summary>Avaliações feitas por outros utilizadores a este.</summary>
        public required virtual ICollection<UserRating> RatingsReceived { get; set; } = [];

        /// <summary>Avaliações publicadas por este utilizador a outros.</summary>
        public required virtual ICollection<UserRating> UserRatingsPublished { get; set; } = [];

        /// <summary>Avaliações de anúncios publicadas por este utilizador.</summary>
        public required virtual ICollection<AdRating> AdRatingsPublished { get; set; } = [];

        /// <summary>Denúncias que este utilizador submeteu.</summary>
        public required virtual ICollection<Report> ReportsAuthored { get; set; } = [];

        /// <summary>Favoritos do utilizador.</summary>
        public required virtual ICollection<Favorite> Favorites { get; set; } = [];

        /// <summary>Histórico de compras do utilizador.</summary>
        public required virtual ICollection<Transaction> TransactionsAsBuyer { get; set; } = [];
    }
}
