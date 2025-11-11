using Backend.Models.DTOs;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    /// <summary>
    /// Controller responsible for the transactions endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransactionController : ControllerBase
    {

        /// <summary>
        /// The transaction service
        /// </summary>
        private readonly ITransactionService _transactionService;

        /// <summary>
        /// Constructor method for the transaction controller
        /// </summary>
        /// <param name="transactionService"></param>
        /// <param name="authService">The transaction service instance</param>
        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        /// <summary>
        /// Async method to get the purchase history of an authenticated user.
        /// </summary>
        /// <returns>The list of transactions where the user is the buyer</returns>
        [HttpGet("my-purchases")]
        [ProducesResponseType(typeof(List<TransactionDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyPurchases()
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            var purchases = await _transactionService.GetPurchaseHistoryAsync(userId.Value);

            return Ok(purchases);
        }

        /// <summary>
        /// Async method to get the sales history of an authenticated user.
        /// </summary>
        /// <returns>The list of transactions where the user is the seller</returns>
        [HttpGet("my-sales")]
        [ProducesResponseType(typeof(List<TransactionDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMySales()
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            var sales = await _transactionService.GetSalesHistoryAsync(userId.Value);

            return Ok(sales);
        }

        /// <summary>
        /// Async method to get a transaction by its id.
        /// </summary>
        /// <remarks>Only accessible if the user is either the seller or the buyer.</remarks>
        /// <param name="id">The id of the transaction</param>
        /// <returns>A DTO that holds the details of the transaction</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TransactionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTransaction(int id)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            var transaction = await _transactionService.GetTransactionByIdAsync(id, userId.Value);

            if (transaction == null)
                return NotFound(new { message = "The transaction was not found or the user does not have permission to access it." });

            return Ok(transaction);
        }

        /// <summary>
        /// Async method that enables the buyer to update the transaction's state
        /// </summary>
        /// <param name="id">The transaction's id</param>
        /// <returns>The updated transaction</returns>
        [HttpPatch("{id}/order-buyer-confirmation")]
        [ProducesResponseType(typeof(TransactionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateTransactionStateAsBuyer(
            int id)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            try
            {
                var updatedTransaction = await _transactionService.UpdateTransactionStateAsBuyerAsync(
                    id,
                    userId.Value
                );

                if (updatedTransaction == null)
                    return NotFound(new { message = "Transaction not found" });

                return Ok(updatedTransaction);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Async method that enables the seller to update the transaction's state
        /// </summary>
        /// <param name="id">The transaction's id</param>
        /// <returns>The updated transaction</returns>
        [HttpPatch("{id}/order-seller-confirmation")]
        [ProducesResponseType(typeof(TransactionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateTransactionStateAsSeller(
            int id)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized(new { message = "Unauthorized access: The user is not authenticated." });

            try
            {
                var updatedTransaction = await _transactionService.UpdateTransactionStateAsSellerAsync(
                    id,
                    userId.Value
                );

                if (updatedTransaction == null)
                    return NotFound(new { message = "Transaction not found" });

                return Ok(updatedTransaction);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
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