using Backend.Models;

namespace Backend.Services.Interfaces
{
    /// <summary>
    /// The interface of the favorite service
    /// </summary>
    public interface IFavoriteService
    {
        Task<Favorite?> GetFavoriteById(int userId, int adId);
        Task<Favorite?> AddFavorite(Favorite favorite);
        Task DeleteFavorite(int userId, int adId);
        Task<List<Favorite>> GetUserFavorites(int userId);
        Task<List<Ad>?> getRecommendedFavorites(int userId);
        Task<List<Ad>> GetGuestFrontpageAds();
    }
}