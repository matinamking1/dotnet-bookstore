using Common.Application;
using Shop.Presentation.Facade.Customers.Wallets.Requests;
using Shop.Query.Customers.Wallets.Show.DTOs;

namespace Shop.Presentation.Facade.Customers.Wallets
{
    public interface IWalletFacade
    {
        Task<OperationResult> RequestWalletDepositAsync(RequestWalletDepositRequest request, CancellationToken cancellationToken);
        Task<WalletDto?> GetWalletAsync(int page, int take, CancellationToken cancellationToken);
    }
}
