using Backend.Models;
using Backend.Models.DTOs;

namespace Backend.Services.Interfaces
{
    public interface IAdminService
    {
        Task<List<Ad>> GetAllPendingAds();
        Task<bool> ApproveAdAsync(int adId);
        Task<bool> RejectAdAsync(int adId);
        Task<Category> CreateCategory(string name);
        Task<CategoryDTO> GetCategoryById(int id);
        Task<List<CategoryDTO>> GetAllCategories();
        Task DeleteCategory(int id);
        Task<Category> UpdateCategory(int categoryId, string newName);
        Task<List<CategoryDTO>> GetPendingCategorySuggestions();
        Task<Category> ApproveCategory(int categoryId, string? newName = null);
        Task<bool> DeleteUser(int userId);
        Task<bool> IsAdmin(int userId);

    }
}