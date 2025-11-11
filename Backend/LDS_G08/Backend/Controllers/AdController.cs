using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdController : ControllerBase
    {
        private readonly IAdService _adService;

        public AdController(IAdService adService)
        {
            _adService = adService;
        }

        private int? GetAuthenticatedUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User not authenticated");

            return userId;
        }

        private bool IsUserAdmin()
        {
            var isAdminClaim = User.FindFirst("IsAdmin")?.Value;

            return bool.TryParse(isAdminClaim, out bool isAdmin) && isAdmin;
        }

        private bool CanModifyAd(Ad ad, int userId)
        {
            return ad.SellerId == userId || IsUserAdmin();
        }

        [HttpGet]
        public async Task<ActionResult<List<Ad>>> GetAll()
        {
            var ads = await _adService.GetAllAds();
            return Ok(ads);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Ad>> GetById(int id)
        {
            var ad = await _adService.GetAdById(id);
            if (ad == null)
                return NotFound($"Ad with id {id} not found");

            return Ok(ad);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Ad>> Create([FromBody] CreateAdDto dto, [FromQuery] string? suggestedCategoryName)
        {
            var userId = GetAuthenticatedUserId();
            if (userId == null)
                return Unauthorized(new { message = "Utilizador não autenticado" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ad = new Ad
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                Quantity = dto.Quantity,
                SellerId = userId.Value,
                CategoryId = dto.CategoryId,
                State = dto.State,
                IsTrade = dto.IsTrade,
                Restock = dto.Restock,
                SendingCost = dto.SendingCost,
                Approval = Approval.analise,
                Active = true,
                CreatedAt = DateTime.UtcNow,

                Category = null!,
                Seller = null!,
                Images = new List<ImageAd>(),
                Reports = new List<Report>(),
                FavoritedBy = new List<Favorite>(),
                AdRatings = new List<AdRating>(),
                Transactions = new List<Transaction>()
            };

            var newAd = await _adService.AddAd(ad, suggestedCategoryName);
            return CreatedAtAction(nameof(GetById), new { id = newAd.AdId }, newAd);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAdDTO dto)
        {
            if (id != dto.AdId)
                return BadRequest("Ad ID mismatch");

            var userId = GetAuthenticatedUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            var existingAd = await _adService.GetAdById(id);
            if (existingAd == null)
                return NotFound(new { message = $"Ad with id {id} not found" });

            if (!CanModifyAd(existingAd, userId.Value))
                return Unauthorized(new { message = "Unauthorized access: You are not logged as a owner of this ad." });

            existingAd.Title = dto.Title;
            existingAd.Description = dto.Description;
            existingAd.Price = dto.Price;
            existingAd.CategoryId = dto.CategoryId;

            await _adService.UpdateAd(existingAd);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetAuthenticatedUserId();
            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            var existingAd = await _adService.GetAdById(id);
            if (existingAd == null)
                return NotFound(new { message = $"Ad with id {id} not found" });

            if (!CanModifyAd(existingAd, userId.Value))
                return Unauthorized(new { message = "Unauthorized access: You are not logged as a owner of this ad." });

            await _adService.DeleteAd(id);

            return NoContent();
        }

        /// <summary>
        /// Search with filters and ordering
        /// </summary>
        /// <param name="searchDto">Search parameters</param>
        /// <returns>Paginated results</returns>
        [HttpGet("search")]
        public async Task<ActionResult<SearchAdResultDTO>> Search([FromQuery] SearchAdDTO searchDto)
        {
            try
            {
                var result = await _adService.SearchAds(searchDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao pesquisar anúncios", error = ex.Message });
            }
        }
    }
}