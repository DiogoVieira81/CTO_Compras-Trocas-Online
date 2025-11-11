using Backend.Models.DTOs;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    /// <summary>
    /// Controller responsible for managing the shopping cart.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        /// <summary>
        /// Gets the current shopping cart.
        /// </summary>
        /// <returns>
        /// Returns the cart with items, total and quantity with status 200 (OK).
        /// </returns>
        [HttpGet]
        public ActionResult<CartDto> GetCart()
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            var cart = _cartService.GetCart();
            return Ok(cart);
        }

        /// <summary>
        /// Adds an item to the cart or increments quantity if it already exists.
        /// </summary>
        /// <param name="item">Item data to add containing AdId, Title, Price, and Quantity.</param>
        /// <returns>
        /// Returns status 200 (OK) if the item was added successfully,
        /// or 400 (BadRequest) if the input data is invalid.
        /// </returns>
        [HttpPost("add")]
        public ActionResult AddToCart([FromBody] AddToCartDto item)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            if (userId == item.SellerId) return Conflict(new { message = "You can't buy your own Ads." });

            _cartService.AddToCart(item);
            return Ok();
        }

        /// <summary>
        /// Increments the quantity of an item in the cart by 1.
        /// </summary>
        /// <param name="adId">The ID of the ad to increment.</param>
        /// <returns>
        /// Returns status 200 (OK) after incrementing the quantity.
        /// If the item doesn't exist in the cart, no action is taken.
        /// </returns>
        [HttpPost("increment/{adId}")]
        public ActionResult IncrementQuantity(int adId)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            _cartService.IncrementQuantity(adId);
            return Ok();
        }

        /// <summary>
        /// Decrements the quantity of an item in the cart by 1.
        /// </summary>
        /// <param name="adId">The ID of the ad to decrement.</param>
        /// <returns>
        /// Returns status 200 (OK) after decrementing the quantity.
        /// If the quantity reaches 0, the item is removed from the cart.
        /// If the item doesn't exist in the cart, no action is taken.
        /// </returns>
        [HttpPost("decrement/{adId}")]
        public ActionResult DecrementQuantity(int adId)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            _cartService.DecrementQuantity(adId);
            return Ok();
        }

        /// <summary>
        /// Removes an item from the cart regardless of quantity.
        /// </summary>
        /// <param name="adId">The ID of the ad to remove.</param>
        /// <returns>
        /// Returns status 200 (OK) after removing the item.
        /// If the item doesn't exist in the cart, no action is taken.
        /// </returns>
        [HttpDelete("remove/{adId}")]
        public ActionResult RemoveFromCart(int adId)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            _cartService.RemoveFromCart(adId);
            return Ok();
        }

        /// <summary>
        /// Clears the shopping cart, removing all items.
        /// </summary>
        /// <returns>
        /// Returns status 200 (OK) after clearing the cart.
        /// </returns>
        [HttpDelete("clear")]
        public ActionResult ClearCart()
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            _cartService.ClearCart();
            return Ok();
        }

        /// <summary>
        /// Processes the checkout of the items in the shopping cart.
        /// </summary>
        /// <param name="checkoutDto">Checkout data containing the payment method.</param>
        /// <returns>
        /// Returns the checkout result with status 200 (OK) if successful,
        /// 400 (BadRequest) if the cart is empty, buyer not found, or items are unavailable,
        /// or 401 (Unauthorized) if the user is not authenticated.
        /// </returns>
        [HttpPost("checkout")]
        public async Task<ActionResult<CheckoutResultDto>> Checkout([FromBody] CheckoutDto checkoutDto)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            var result = await _cartService.ProcessCheckout(userId.Value, checkoutDto.PaymentMethod);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        /// <summary>
        /// Method to get the id of the authenticated user from the JWT.
        /// </summary>
        /// <returns>The id of the user, or null if there is no token.</returns>
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return null;

            return userId;
        }
    }
}