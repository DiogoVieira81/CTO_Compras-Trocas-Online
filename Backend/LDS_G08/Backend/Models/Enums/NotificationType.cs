using System.ComponentModel.DataAnnotations;

namespace Backend.Models.Enums
{
    public enum NotificationType
    {
        [Display(Name = "Nova Mensagem")]
        NewMessage = 0,

        [Display(Name = "Anúncio Favoritado")]
        AdFavorited = 1,

        [Display(Name = "Atualização em Favorito")]
        FavoriteAdUpdated = 2,

        [Display(Name = "Resultado de Denúncia")]
        ReportResult = 3,

        [Display(Name = "Mudança de Estado da Encomenda")]
        OrderStatusChanged = 4,

        [Display(Name = "Nova Avaliação")]
        NewRating = 5,

        [Display(Name = "Anúncio Vendido")]
        AdSold = 6
    }
}