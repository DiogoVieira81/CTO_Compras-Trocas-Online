using Backend.Models;
using Backend.Models.DTOs;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace Backend.Services.Interfaces
{
    public interface IAdService
    {
        Task<List<AdDTO>> GetAllAds();
        Task<Ad?> GetAdById(int id);
        Task<Ad> AddAd(Ad ad, string? sugestedCategoryName);
        Task UpdateAd(Ad ad);
        Task DeleteAd(int id);
        Task<SearchAdResultDTO> SearchAds(SearchAdDTO searchDto);
        Task<bool> hasTransactions(int adId);
    }
}