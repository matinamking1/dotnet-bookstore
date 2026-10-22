using Common.Application;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wallets.Enums;
using Shop.Domain.Customers.Wallets.Repository;

namespace Shop.Application.Customers.Wallets.RequestDeposit
{
    public class RequestWalletDepositCommandHandler : IBaseCommandHandler<RequestWalletDepositCommand>
    {
        private readonly IWalletAccountRepository _wallets;
        private readonly IUserRepository _users;

        public RequestWalletDepositCommandHandler(IWalletAccountRepository wallets, IUserRepository users)
        {
            _wallets = wallets;
            _users = users;
        }

        public async Task<OperationResult> Handle(RequestWalletDepositCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (request.IsFinally || request.WalletType != WalletType.Deposit)
                return OperationResult.Error("این فرمان فقط درخواست شارژ ثبت می‌کند؛ تأیید از سمت پرداخت انجام می‌شود");
            var user = await _users.GetAsync(request.UserId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null) return OperationResult.NotFound();
            var account = await _wallets.GetByUser(request.UserId, cancellationToken);
            var isNew = account == null;
            if (account == null)
            {
                account = new WalletAccount(request.UserId);
            }

            cancellationToken.ThrowIfCancellationRequested();
            var transactionId = account.RequestDeposit(request.Price, request.Description);
            if (isNew) await _wallets.AddAsync(account, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _wallets.Save(cancellationToken);
            return OperationResult.Success(transactionId.ToString());
        }
    }
}