using Backend.Data;
using Backend.Extensions;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Backend.Services
{
    /// <summary>
    /// Service responsible for managing shopping cart operations.
    /// The cart is stored in the user's session and persists during the session lifetime.
    /// </summary>
    public class CartService : ICartService
    {
        /// <summary>
        /// Accessor for the current HTTP context to manage session data.
        /// </summary>
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// The session key used to store and retrieve the cart data from session storage
        /// </summary>
        private const string CartSessionKey = "ShoppingCart";

        /// <summary>
        /// The database context for accessing application data.
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// The constructor for CartService.
        /// </summary>
        /// <param name="context">The database context</param>
        /// <param name="httpContextAccessor">The accessor for the current HTTP context</param>
        public CartService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Gets the current HTTP session.
        /// </summary>
        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        /// <summary>
        /// Saves the cart to the session storage.
        /// </summary>
        /// <param name="cart">The cart object to save.</param>
        /// <remarks>
        /// The cart is serialized to JSON and stored in the session with the key "ShoppingCart".
        /// </remarks>
        private void SaveCart(CartDto cart)
        {
            Session.SetObject(CartSessionKey, cart);
        }

        /// <summary>
        /// Retrieves the shopping cart from the session.
        /// </summary>
        /// <returns>
        /// Returns the CartDto object from session,
        /// or a new empty CartDto if no cart exists in the session.
        /// </returns>
        public CartDto GetCart()
        {
            var json = Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(json))
                return new CartDto();

            return JsonSerializer.Deserialize<CartDto>(json)!;
        }

        /// <summary>
        /// Adds an item to the cart or increments its quantity if it already exists.
        /// </summary>
        /// <param name="item">The item to add containing AdId, Title, Price, and Quantity.</param>
        public void AddToCart(AddToCartDto item)
        {
            var cart = GetCart();

            var existingItem = cart.Items.FirstOrDefault(i => i.AdId == item.AdId);
            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                cart.Items.Add(new CartItemDto
                {
                    AdId = item.AdId,
                    Title = item.Title,
                    Price = item.Price,
                    Quantity = item.Quantity,
                });
            }

            SaveCart(cart);
        }

        /// <summary>
        /// Increments the quantity of an item in the cart by 1.
        /// </summary>
        /// <param name="adId">The ID of the ad to increment.</param>
        public void IncrementQuantity(int adId)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.AdId == adId);

            if (item == null) return;

            item.Quantity++;
            SaveCart(cart);
        }

        /// <summary>
        /// Decrements the quantity of an item in the cart by 1 removing it if it reaches 0.
        /// </summary>
        /// <param name="adId">The ID of the ad to decrement.</param>
        public void DecrementQuantity(int adId)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.AdId == adId);

            if (item == null) return;

            item.Quantity--;
            if (item.Quantity <= 0)
                cart.Items.Remove(item);

            SaveCart(cart);
        }

        /// <summary>
        /// Removes an item from the cart regardless of its quantity.
        /// </summary>
        /// <param name="adId">The ID of the ad to remove.</param>
        public void RemoveFromCart(int adId)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.AdId == adId);

            if (item != null)
            {
                cart.Items.Remove(item);
                SaveCart(cart);
            }
        }

        /// <summary>
        /// Clears the entire shopping cart by removing it from the session.
        /// </summary>
        public void ClearCart()
        {
            Session.Remove(CartSessionKey);
        }

        /// <summary>
        /// Processes the checkout of cart items and creates transactions in the database.
        /// </summary>
        /// <param name="buyerId">The ID of the buyer making the purchase.</param>
        /// <param name="paymentMethod">The payment method used for the transaction.</param>
        /// <returns>
        /// Returns a CheckoutResultDto with success status and details if the checkout was processed,
        /// or failure status with an error message if the cart is empty, buyer doesn't exist,
        /// or there are unavailable products in the cart.
        /// </returns>
        public async Task<CheckoutResultDto> ProcessCheckout(int buyerId, PaymentMethod paymentMethod)
        {
            var cart = GetCart();
            var result = new CheckoutResultDto();

            if (cart.Items.Count == 0)
            {
                result.Success = false;
                result.Message = "Cart is empty.";
                return result;
            }

            var buyer = await _context.Users.FindAsync(buyerId);
            if (buyer == null)
            {
                result.Success = false;
                result.Message = "Buyer not found.";
                return result;
            }

            var adIds = cart.Items.Select(i => i.AdId).ToList();
            var ads = await _context.Ads
                .Where(a => adIds.Contains(a.AdId))
                .ToDictionaryAsync(a => a.AdId);

            if (ads.Count != cart.Items.Count)
            {
                result.Success = false;
                result.Message = "The cart contains unavailable products.";
                return result;
            }

            foreach (var item in cart.Items)
            {
                var ad = ads[item.AdId];
                if (item.Quantity > ad.Quantity)
                {
                    result.Success = false;
                    result.Message = $" Error: '{item.Title}' -  Stock: {ad.Quantity}, In Cart: {item.Quantity}.";
                    return result;
                }
            }

            var transactions = new List<Transaction>();
            foreach (var item in cart.Items)
            {
                var ad = ads[item.AdId];
                var newTransaction = new Transaction
                {
                    BuyerId = buyerId,
                    AdId = item.AdId,
                    CreatedAt = DateTime.UtcNow,
                    Value = item.Subtotal,
                    Quantity = item.Quantity,
                    State = TransactionState.pendente,
                    PaymentMethod = paymentMethod,
                    Buyer = buyer,
                    Ad = ad
                };
                transactions.Add(newTransaction);
            }

            try
            {
                await _context.Transactions.AddRangeAsync(transactions);

                foreach (var item in cart.Items)
                {
                    var ad = ads[item.AdId];
                    ad.Quantity -= item.Quantity;

                    if (ad.Quantity == 0 && ad.OutOfStockAt == null)
                    {
                        ad.OutOfStockAt = DateTime.UtcNow;
                    }
                }

                await _context.SaveChangesAsync();

                ClearCart();

                result.Success = true;
                result.Message = "Checkout was successful!";
                result.TotalItems = cart.TotalItems;
                result.TotalValue = cart.Total;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error:" + ex.Message;
            }

            return result;
        }
    }
}