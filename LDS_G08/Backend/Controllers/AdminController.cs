using Backend.Models;
using Backend.Models.DTOs;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    /// <summary>
    /// Controller responsible for the admin endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AdminController : ControllerBase
    {
        /// <summary>
        /// The admin service.
        /// </summary>
        private readonly IAdminService _adminService;

        /// <summary>
        /// Constructor method for the admin controller.
        /// </summary>
        /// <param name="adminService">The service used to perform administrative operations.</param>

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        /// <summary>
        /// Async method to create a new category.
        /// </summary>
        /// <param name="name">Name of the category to be created</param>
        /// <returns>The created category</returns>
        [HttpPost("category")]
        public async Task<ActionResult<Category>> CreateCategory([FromBody] string name)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { message = "O nome da categoria não pode estar vazio." });
            }

            var category = await _adminService.CreateCategory(name);
            return Ok(category);
        }

        /// <summary>
        /// Retrieves a category by its id.
        /// </summary>
        /// <param name="id">The category id to be retrieved</param>
        /// <returns>The retrieved category or NotFound if no category with the given id is found</returns>
        [HttpGet("category/{id}")]
        public async Task<ActionResult<CategoryDTO>> GetCategoryById(int id)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            try
            {
                var category = await _adminService.GetCategoryById(id);
                return Ok(category);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves all categories.
        /// </summary>
        /// <returns>A list containing all the categories</returns>
        [HttpGet("categories")]
        public async Task<ActionResult<List<CategoryDTO>>> GetAllCategories()
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            return await _adminService.GetAllCategories();
        }

        /// <summary>
        /// Upadates a category's name.
        /// </summary>
        /// <param name="id">The id of the category to be updated</param>
        /// <param name="newName">The new name given to the category</param>
        /// <returns>The updated category</returns>
        [HttpPut("category/{id}")]
        public async Task<ActionResult<Category>> UpdateCategory(int id, [FromBody] string newName)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            try
            {
                var updatedCategory = await _adminService.UpdateCategory(id, newName);
                return Ok(updatedCategory);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Deketes a category by its id.
        /// </summary>
        /// <param name="id">The id</param>
        /// <returns>Ok if the category is deleted successfully or NotFound if no category with the given id is found</returns>
        [HttpDelete("category/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            try
            {
                var category = await _adminService.GetCategoryById(id);

                await _adminService.DeleteCategory(id);

                return Ok(new { message = "Category successfully deleted" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves a list of ads awaiting approval from an admin.
        /// </summary>
        /// <returns>The list of pending ads</returns>
        [HttpGet("pendingAds")]
        public async Task<ActionResult<List<Ad>>> GetPendingAds()
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            return await _adminService.GetAllPendingAds();
        }

        /// <summary>
        /// Approves an ad given its id.
        /// </summary>
        /// <param name="adId">The id of the ad being approved</param>
        /// <returns>Ok if the ad is successfully approved or NotFound if no ad with the given id is found</returns>
        [HttpPut("approve/{adId}")]
        public async Task<IActionResult> ApproveAd(int adId)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            var result = await _adminService.ApproveAdAsync(adId);

            if (!result)
                return NotFound(new { message = "Anúncio não encontrado." });

            return Ok(new { message = "Anúncio aprovado com sucesso!" });
        }

        /// <summary>
        /// Rejects an ad given its id.
        /// </summary>
        /// <param name="adId">The id of the ad being rejected</param>
        /// <returns>Ok if the ad is successfully rejected or NotFound if no ad with the given id is found</returns>
        [HttpPut("reject/{adId}")]
        public async Task<IActionResult> RejectAd(int adId)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            var result = await _adminService.RejectAdAsync(adId);

            if (!result)
                return NotFound(new { message = "Anúncio não encontrado." });

            return Ok(new { message = "Anúncio rejeitado com sucesso!" });
        }

        /// <summary>
        /// Retrieves all pending category suggestions.
        /// </summary>
        /// <returns>A list containing all pending category suggestions</returns>
        [HttpGet("pending-suggestions")]
        public async Task<ActionResult<List<Category>>> GetPendingSuggestions()
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            var suggestions = await _adminService.GetPendingCategorySuggestions();
            return Ok(suggestions);
        }

        /// <summary>
        /// Approves a pending category suggestion.
        /// </summary>
        /// <param name="categoryId">The id of the category being approved</param>
        /// <param name="request">Request DTO containing a name to give to the category being approved</param>
        /// <returns>Ok if the category is successfully approved or NotFound if no category with the given id is found</returns>
        [HttpPut("approve-category/{categoryId}")]
        public async Task<ActionResult<Category>> ApproveCategory(int categoryId, [FromBody] ApproveCategoryRequest request)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            try
            {
                var category = await _adminService.ApproveCategory(categoryId, request?.NewName);
                return Ok(category);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Deletes a user given its id.
        /// </summary>
        /// <param name="userId">The id of the user being deleted</param>
        /// <returns>Ok if the user is successfully deletd or NotFound if no user with the given id is found</returns>
        [HttpDelete("delete-user/{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            if (!IsAdmin())
            {
                return Unauthorized(new { message = "Unauthorized access: You are not logged as an Admin." });
            }

            try
            {
                await _adminService.DeleteUser(userId);
                return Ok(new { message = "User successfully deleted." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Extracts the authenticated user’s ID from the current claims principal.
        /// </summary>
        /// <returns>The user ID if authenticated, otherwise null.</returns>
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return null;

            return userId;
        }

        private bool IsAdmin()
        {
            var userId = GetCurrentUserId().Value;

            return _adminService.IsAdmin(userId).Result;
        }

    }
}