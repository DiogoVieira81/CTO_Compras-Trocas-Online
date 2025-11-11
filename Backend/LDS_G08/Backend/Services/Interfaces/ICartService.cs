using Backend.Models.DTOs;
using Backend.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.Services.Interfaces
{
    public interface ICartService
    {
        /// <summary>
        /// Retrieves the current state of the cart.
        /// </summary>
        /// <returns>
        /// Returns a CartDto containing the cart items and relevant details.
        /// </returns>
        CartDto GetCart();

        /// <summary>
        /// Adds an item to the cart or increments its quantity if it already exists.
        /// </summary>
        /// <param name="cart"></param>
        /// <param name="item">The item to add containing AdId, Title, Price, and Quantity.</param>
        void AddToCart(AddToCartDto cart);

        /// <summary>
        /// Removes an item from the cart regardless of its quantity.
        /// </summary>
        /// <param name="adId">The ID of the ad to remove.</param>
        void RemoveFromCart(int adId);

        /// <summary>
        /// Increments the quantity of an item in the cart by 1.
        /// </summary>
        /// <param name="adId">The ID of the ad to increment.</param>
        void IncrementQuantity(int adId);

        /// <summary>
        /// Decrements the quantity of an item in the cart by 1 removing it if it reaches 0.
        /// </summary>
        /// <param name="adId">The ID of the ad to decrement.</param>
        void DecrementQuantity(int adId);

        /// <summary>
        /// Clears the entire shopping cart by removing it from the session.
        /// </summary>
        void ClearCart();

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
        Task<CheckoutResultDto> ProcessCheckout(int buyerId, PaymentMethod paymentMethod);
    }
}