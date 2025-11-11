using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    /// <summary>
    /// Provides administrative operations for managing ads, categories, and users within the system.
    /// </summary>
    public class AdminService : IAdminService
    {
        /// <summary>
        /// The context of the aplication's database
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Represents a service for managing ad.
        /// </summary>
        private readonly IAdService _adService;

        /// <summary>
        /// Constructor method for the Admin Service
        /// </summary>
        /// <param name="context">The application database context used for data operations.</param>
        /// <param name="adService">The ad service used for managing ads.</param>
        public AdminService(ApplicationDbContext context, IAdService adService)
        {
            _context = context;
            _adService = adService;
        }

        /// <summary>
        /// Retrieves a list of all ads that are pending approval.
        /// </summary>
        /// <returns>A task representing the asynchronous operation. The task result contains a list of ads
        /// that are pending approval.</returns>
        public async Task<List<Ad>> GetAllPendingAds()
        {
            return await _context.Ads.Where(ad => ad.Approval == Approval.analise).ToListAsync();
        }

        /// <summary>
        /// Approves the ad with the specified id.
        /// </summary>
        /// <param name="adId">The id of the ad to approve.</param>
        /// <returns>true if the ad was successfully approved or false
        /// if the ad does not exist.</returns>
        public async Task<bool> ApproveAdAsync(int adId)
        {
            var ad = await _context.Ads.FindAsync(adId);

            if (ad == null)
            {
                return false;
            }

            ad.Approval = Approval.aprovado;
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Rejects an ad based on its identifier.
        /// </summary>
        /// <param name="adId">The id of the ad to be rejected.</param>
        /// <returns>true if the ad was successfully rejected or false
        /// if the ad does not exist.</returns>
        public async Task<bool> RejectAdAsync(int adId)
        {
            var ad = await _context.Ads.FindAsync(adId);

            if (ad == null)
                return false;

            if (await _adService.hasTransactions(adId))
            {
                ad.Approval = Approval.rejeitado;
                ad.Active = false;

                await _context.SaveChangesAsync();

                return true;
            }

            await _adService.DeleteAd(adId);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Creates a new category with the specified name and adds it to the database.
        /// </summary>
        /// <param name="name">The name of the category to create.</param>
        /// <returns>The created category.</returns>
        public async Task<Category> CreateCategory(string name)
        {
            var category = new Category
            {
                Name = name,
                Approved = true,
                IsDeleted = false,

                Ads = new List<Ad>()
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return category;
        }

        /// <summary>
        /// Retrieves a category by its id.
        /// </summary>
        /// <param name="categoryId">The id of the category to retrieve</param>
        /// <returns>The category corresponding to the specified identifier.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if a category with the specified id does not exist.</exception>
        public async Task<CategoryDTO> GetCategoryById(int categoryId)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Select(a => new CategoryDTO
                {
                    Id = a.CategoryId,
                    Name = a.Name,
                    Approved = a.Approved,
                    IsDeleted = a.IsDeleted
                }).FirstOrDefaultAsync(c => c.Id == categoryId);

            if (category == null)
            {
                throw new KeyNotFoundException($"Category with id {categoryId} not found");
            }

            return category;
        }

        /// <summary>
        /// Retrieves all categories from the database.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of all categories.</returns>
        public async Task<List<CategoryDTO>> GetAllCategories()
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(c => new CategoryDTO
                {
                    Id = c.CategoryId,
                    Name = c.Name,
                    Approved = c.Approved,
                    IsDeleted = c.IsDeleted
                }).ToListAsync();
        }

        /// <summary>
        /// Updates an existing category with new values.
        /// </summary>
        /// <param name="categoryId">The id of the category to be updated.</param>
        /// <param name="newName">The new name for the category.</param>
        /// <returns>The updated category.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the category is null.</exception>
        /// <exception cref="KeyNotFoundException">Thrown if no category with the specified id exists.</exception>
        public async Task<Category> UpdateCategory(int categoryId, string newName)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            if (category == null)
            {
                throw new KeyNotFoundException($"existingCategory with id {category} not found");
            }

            category.Name = newName;

            await _context.SaveChangesAsync();

            return category;
        }

        /// <summary>
        /// Deletes the category with the specified id.
        /// </summary>
        /// <param name="categoryId">The id of the category to be deleted.</param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException">Thrown if a category with the specified id does not exist.</exception>
        public async Task DeleteCategory(int categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            if (category == null)
            {
                throw new KeyNotFoundException($"Category with id {categoryId} not found");
            }

            if (category.Ads.Any())
            {
                category.IsDeleted = true;
            }
            else
            {
                _context.Categories.Remove(category);
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Retrieves a list of category suggestions that are pending approval.
        /// </summary>
        /// <returns>
        /// A task representing the asynchronous operation. The task result contains a list of categories that have not been approved.
        /// </returns>
        public async Task<List<CategoryDTO>> GetPendingCategorySuggestions()
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => !c.Approved)
                .Select(c => new CategoryDTO
                {
                    Id = c.CategoryId,
                    Name = c.Name,
                    Approved = c.Approved,
                    IsDeleted = c.IsDeleted
                }).ToListAsync();
        }

        /// <summary>
        /// Approves a category by setting its approval status to true and optionally renames it.
        /// </summary>
        /// <param name="categoryId">The unique identifier of the category to approve.</param>
        /// <param name="newName">An optional new name for the category. If provided, the category's name will be updated.</param>
        /// <returns>The updated category with the approval status set to true.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if a category with the specified id is not found.</exception>
        public async Task<Category> ApproveCategory(int categoryId, string? newName = null)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            if (category == null)
                throw new KeyNotFoundException($"Category with id {categoryId} not found");

            if (!string.IsNullOrEmpty(newName))
                category.Name = newName;

            category.Approved = true;

            await _context.SaveChangesAsync();

            return category;
        }

        /// <summary>
        /// Deletes a user based on the specified user id. If the user has associated transactions, 
        /// reports, or ratings, the user is marked as deleted instead of being removed from the database. 
        /// Otherwise, the user and their associated ads are permanently removed.
        /// </summary>
        /// <param name="userId">The id of the user to be deleted.</param>
        /// <returns>
        /// true if the user was successfully marked as deleted or removed or false if the user does not exist.
        /// </returns>
        public async Task<bool> DeleteUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return false;
            }

            if (user.TransactionsAsBuyer.Any() || user.ReportsAuthored.Any() || user.AdRatingsPublished.Any() || user.UserRatingsPublished.Any())
            {
                user.IsDeleted = true;
                await _context.SaveChangesAsync();

                return true;
            }

            var ads = user.Ads.ToList();

            foreach (var ad in ads)
            {
                await _adService.DeleteAd(ad.AdId);
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;

        }

        /// <summary>
        /// Verifies if a user is an admin based on their user id.
        /// </summary>
        /// <param name="userId">The id of the user to verify</param>
        /// <returns>true if the user is admin or false if not</returns>
        public async Task<bool> IsAdmin(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return false;
            }

            return user.IsAdmin;
        }
    }
}