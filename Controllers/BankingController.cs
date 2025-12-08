using Microsoft.AspNetCore.Mvc;
using Services;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankingController : ControllerBase
    {
        private readonly IBtgBankingService _bankingService;

        public BankingController(IBtgBankingService bankingService)
        {
            _bankingService = bankingService;
        }

        /// <summary>
        /// Retorna todas as contas bancárias
        /// </summary>
        [HttpGet("accounts")]
        public async Task<IActionResult> GetAccounts([FromHeader(Name = "Authorization")] string authorization)
        {
            if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer "))
            {
                return BadRequest(new { error = "Access token is required. Use: Authorization: Bearer YOUR_TOKEN" });
            }

            var accessToken = authorization.Replace("Bearer ", "");
            var accounts = await _bankingService.GetAccountsAsync(accessToken);

            if (accounts == null)
            {
                return BadRequest(new { error = "Failed to retrieve accounts" });
            }

            return Ok(accounts);
        }

        /// <summary>
        /// Retorna o extrato de uma conta específica
        /// </summary>
        [HttpGet("accounts/{accountId}/transactions")]
        public async Task<IActionResult> GetTransactions(
            string accountId,
            [FromHeader(Name = "Authorization")] string authorization)
        {
            if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer "))
            {
                return BadRequest(new { error = "Access token is required. Use: Authorization: Bearer YOUR_TOKEN" });
            }

            var accessToken = authorization.Replace("Bearer ", "");
            var transactions = await _bankingService.GetTransactionsAsync(accessToken, accountId);

            if (transactions == null)
            {
                return BadRequest(new { error = "Failed to retrieve transactions" });
            }

            return Ok(transactions);
        }
    }
}
