using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{

    /// <summary>
    /// Service responsible for handling sales and purchases.
    /// </summary>
    public class TransactionService : ITransactionService
    {
        /// <summary>
        /// The context of the aplication's database
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Constructor method for the transaction service
        /// </summary>
        /// <param name="context">The database context to work with</param>
        public TransactionService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Async method to get the purchase history of a user.
        /// </summary>
        /// <param name="buyerId">The id of the user</param>
        /// <returns>The user purchase history</returns>
        public async Task<List<TransactionDTO>> GetPurchaseHistoryAsync(int buyerId)
        {
            return await _context.Transactions
                .Where(t => t.BuyerId == buyerId)
                .Include(t => t.Ad)
                    .ThenInclude(a => a.Seller)
                .Include(t => t.Ad)
                    .ThenInclude(a => a.Images)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TransactionDTO
                {
                    TransactionId = t.TransactionId,
                    CreatedAt = t.CreatedAt,
                    Value = t.Value,
                    Quantity = t.Quantity,
                    State = t.State,
                    PaymentMethod = t.PaymentMethod,
                    Ad = new AdSummaryDTO
                    {
                        AdId = t.Ad.AdId,
                        Title = t.Ad.Title,
                        Price = t.Ad.Price,
                        ImageUrl = t.Ad.Images.FirstOrDefault() != null ? t.Ad.Images.First().ImageURL : null,
                        SellerName = t.Ad.Seller != null ? t.Ad.Seller.Name : "Unknown",
                        SellerId = t.Ad.SellerId
                    }
                })
                .ToListAsync();
        }

        /// <summary>
        /// Async method to get all the sales of a user.
        /// </summary>
        /// <param name="sellerId">The id of the user</param>
        /// <returns>A list of all the sales of a user</returns>
        public async Task<List<TransactionDTO>> GetSalesHistoryAsync(int sellerId)
        {
            return await _context.Transactions
                .Where(t => t.Ad.SellerId == sellerId)
                .Include(t => t.Ad)
                    .ThenInclude(a => a.Images)
                .Include(t => t.Buyer)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TransactionDTO
                {
                    TransactionId = t.TransactionId,
                    CreatedAt = t.CreatedAt,
                    Value = t.Value,
                    Quantity = t.Quantity,
                    State = t.State,
                    PaymentMethod = t.PaymentMethod,
                    Ad = new AdSummaryDTO
                    {
                        AdId = t.Ad.AdId,
                        Title = t.Ad.Title,
                        Price = t.Ad.Price,
                        ImageUrl = t.Ad.Images.FirstOrDefault() != null ? t.Ad.Images.First().ImageURL : null,
                        SellerName = t.Ad.Seller != null ? t.Ad.Seller.Name : "Unknown",
                        SellerId = t.Ad.SellerId
                    },
                    Buyer = new PublicUserDTO
                    {
                        UserId = t.Buyer.UserId,
                        Name = t.Buyer.Name,
                        Location = t.Buyer.Location,
                        ProfileImage = t.Buyer.ProfileImage,
                        AvgRating = t.Buyer.AvgRating
                    }
                })
                .ToListAsync();
        }

        /// <summary>
        /// Async method that allows a buyer to update the state of a purchase to indicate it has been recieved.
        /// </summary>
        /// <param name="transactionId">The id of the transaction</param>
        /// <param name="buyerId">The id of the buyer</param>
        /// <returns>DTO of the updated transaction, or null if the transaction does not exist.</returns>
        public async Task<TransactionDTO?> UpdateTransactionStateAsBuyerAsync(
            int transactionId,
            int buyerId)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Ad)
                    .ThenInclude(a => a.Seller)
                .Include(t => t.Ad)
                    .ThenInclude(a => a.Images)
                .Include(t => t.Buyer)
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

            if (transaction == null)
                return null;

            if (transaction.BuyerId != buyerId)
                throw new UnauthorizedAccessException("Only the buyer can update the state of the transaction in this stage.");

            if (transaction.Ad.Seller == null)
                throw new InvalidOperationException("The ad does not have an associated Seller.");

            if (transaction.State == TransactionState.enviado)
            {
                transaction.State = TransactionState.recebido;
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid state change: from '{transaction.State}' to '{TransactionState.recebido}'. " +
                    "You can only change to 'Revieved' if the state was 'Sent'."
                );
            }

            return new TransactionDTO
            {
                TransactionId = transaction.TransactionId,
                CreatedAt = transaction.CreatedAt,
                Value = transaction.Value,
                Quantity = transaction.Quantity,
                State = transaction.State,
                PaymentMethod = transaction.PaymentMethod,
                Ad = new AdSummaryDTO
                {
                    AdId = transaction.Ad.AdId,
                    Title = transaction.Ad.Title,
                    Price = transaction.Ad.Price,
                    ImageUrl = transaction.Ad.Images.FirstOrDefault()?.ImageURL,
                    SellerName = transaction.Ad.Seller.Name,
                    SellerId = transaction.Ad.SellerId
                }
            };
        }

        /// <summary>
        /// Async method that allows a seller to update the state of a sale to indicate it has been sent.
        /// </summary>
        /// <param name="transactionId">The id of the transaction</param>
        /// <param name="sellerId">The id of the seller</param>
        /// <returns>DTO of the updated transaction, or null if the transaction does not exist.</returns>
        public async Task<TransactionDTO?> UpdateTransactionStateAsSellerAsync(
            int transactionId,
            int sellerId)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Ad)
                    .ThenInclude(a => a.Seller)
                .Include(t => t.Ad)
                    .ThenInclude(a => a.Images)
                .Include(t => t.Buyer)
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

            if (transaction == null)
                return null;

            if (transaction.Ad.SellerId != sellerId)
                throw new UnauthorizedAccessException("Only the seller can update the state of the transaction in this stage.");

            if (transaction.Ad.Seller == null)
                throw new InvalidOperationException("The ad does not have an associated Seller.");

            if (transaction.State == TransactionState.pendente)
            {
                transaction.State = TransactionState.enviado;
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid state change: from '{transaction.State}' to '{TransactionState.enviado}'. " +
                    "You can only change to 'Sent' if the state was 'Pending'."
                );
            }

            return new TransactionDTO
            {
                TransactionId = transaction.TransactionId,
                CreatedAt = transaction.CreatedAt,
                Value = transaction.Value,
                Quantity = transaction.Quantity,
                State = transaction.State,
                PaymentMethod = transaction.PaymentMethod,
                Ad = new AdSummaryDTO
                {
                    AdId = transaction.Ad.AdId,
                    Title = transaction.Ad.Title,
                    Price = transaction.Ad.Price,
                    ImageUrl = transaction.Ad.Images.FirstOrDefault()?.ImageURL,
                    SellerName = transaction.Ad.Seller.Name,
                    SellerId = transaction.Ad.SellerId
                }
            };
        }

        /// <summary>
        /// Async method to get a specific transaction.
        /// </summary>
        /// <param name="transactionId">The id of the transaction</param>
        /// <param name="userId">The id of a user that is involved in the transaction</param>
        /// <returns>DTO of the transaction or null if the transaction does not exist or if the user is not involved</returns>
        public async Task<TransactionDTO?> GetTransactionByIdAsync(int transactionId, int userId)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Ad)
                    .ThenInclude(a => a.Seller)
                .Include(t => t.Ad)
                    .ThenInclude(a => a.Images)
                .Include(t => t.Buyer)
                .Where(t => t.TransactionId == transactionId)
                .Where(t => t.BuyerId == userId || t.Ad.SellerId == userId)
                .Select(t => new TransactionDTO
                {
                    TransactionId = t.TransactionId,
                    CreatedAt = t.CreatedAt,
                    Value = t.Value,
                    Quantity = t.Quantity,
                    State = t.State,
                    PaymentMethod = t.PaymentMethod,
                    Ad = new AdSummaryDTO
                    {
                        AdId = t.Ad.AdId,
                        Title = t.Ad.Title,
                        Price = t.Ad.Price,
                        ImageUrl = t.Ad.Images.FirstOrDefault() != null ? t.Ad.Images.First().ImageURL : null,
                        SellerName = t.Ad.Seller != null ? t.Ad.Seller.Name : "Unknown",
                        SellerId = t.Ad.SellerId
                    },
                    Buyer = new PublicUserDTO
                    {
                        UserId = t.Buyer.UserId,
                        Name = t.Buyer.Name,
                        Location = t.Buyer.Location,
                        ProfileImage = t.Buyer.ProfileImage,
                        AvgRating = t.Buyer.AvgRating
                    }
                })
                .FirstOrDefaultAsync();

            return transaction;
        }
    }
}