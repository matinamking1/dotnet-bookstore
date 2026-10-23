using Common.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Customers.Wallets;
using Shop.Presentation.Facade.Customers.Wallets.Requests;

namespace Shop.Api.Controllers.Customers.Wallets
{
    [Route("api/v1")]
    public sealed class WalletController : ApiControllerBase
    {
        private readonly IWalletFacade _facade;
        public WalletController(IWalletFacade facade) => _facade = facade;

        [HttpPost("users/me/wallet/deposit-requests")]
        [Authorize]
        public async Task<IActionResult> RequestWalletDeposit([FromBody] RequestWalletDepositRequest request, CancellationToken cancellationToken)
        {
            var result = await _facade.RequestWalletDepositAsync(request, cancellationToken);
            return result.Status == OperationResultStatus.Success
                ? Accepted(new { TransactionId = result.Message })
                : Write(result);
        }

        [HttpGet("users/me/wallet")]
        [Authorize]
        public async Task<IActionResult> GetWallet(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetWalletAsync(page, take, cancellationToken));
    }
}
