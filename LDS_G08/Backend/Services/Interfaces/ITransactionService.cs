using Backend.Models.DTOs;
using Backend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Interfaces
{
    public interface ITransactionService
    {

        /// <summary>
        /// Async method to get the purchase history of a user.
        /// </summary>
        /// <param name="buyerId">The id of the user</param>
        /// <returns>The user purchase history</returns>
        Task<List<TransactionDTO>> GetPurchaseHistoryAsync(int buyerId);

        /// <summary>
        /// Async method to get all the sales of a user.
        /// </summary>
        /// <param name="sellerId">The id of the user</param>
        /// <returns>A list of all the sales of a user</returns>
        Task<List<TransactionDTO>> GetSalesHistoryAsync(int sellerId);

        /// <summary>
        /// Async method that allows a buyer to update the state of a purchase to indicate it has been recieved.
        /// </summary>
        /// <param name="transactionId">The id of the transaction</param>
        /// <param name="buyerId">The id of the buyer</param>
        /// <returns>DTO of the updated transaction, or null if the transaction does not exist.</returns>
        Task<TransactionDTO?> UpdateTransactionStateAsBuyerAsync(int transactionId, int buyerId);

        /// <summary>
        /// Async method that allows a seller to update the state of a sale to indicate it has been sent.
        /// </summary>
        /// <param name="transactionId">The id of the transaction</param>
        /// <param name="sellerId">The id of the seller</param>
        /// <returns>DTO of the updated transaction, or null if the transaction does not exist.</returns>
        Task<TransactionDTO?> UpdateTransactionStateAsSellerAsync(int transactionId, int sellerId);

        /// <summary>
        /// Async method to get a specific transaction.
        /// </summary>
        /// <param name="transactionId">The id of the transaction</param>
        /// <param name="userId">The id of a user that is involved in the transaction</param>
        /// <returns>DTO of the transaction or null if the transaction does not exist or if the user is not involved</returns>
        Task<TransactionDTO?> GetTransactionByIdAsync(int transactionId, int userId);
    }
}