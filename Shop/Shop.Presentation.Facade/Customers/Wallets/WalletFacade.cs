using Common.Application;
using MediatR;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Domain.Customers.Wallets.Enums;
using Shop.Presentation.Facade.Customers.Wallets.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Customers.Wallets.Show;
using Shop.Query.Customers.Wallets.Show.DTOs;

namespace Shop.Presentation.Facade.Customers.Wallets
{
    internal sealed class WalletFacade : IWalletFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public WalletFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> RequestWalletDepositAsync(RequestWalletDepositRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new RequestWalletDepositCommand(_actor.RequireUserId(), request.Price, request.Description, false, WalletType.Deposit), cancellationToken);
        }

        public async Task<WalletDto?> GetWalletAsync(int page, int take, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new GetWalletQuery(_actor.RequireUserId(), page, take), cancellationToken);
        }

    }
}
