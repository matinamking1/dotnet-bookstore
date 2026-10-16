using Common.Application;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Wallets;

namespace Shop.Application.Users.ChargeWallet
{
    public class ChargeWalletUserCommandHandler : IBaseCommandHandler<ChargeWalletUserCommand>
    {
        private readonly IWalletAccountRepository _wallets;
        private readonly IUserRepository _users;
        public ChargeWalletUserCommandHandler(IWalletAccountRepository wallets, IUserRepository users)
        { _wallets = wallets; _users = users; }
        public async Task<OperationResult> Handle(ChargeWalletUserCommand request, CancellationToken cancellationToken)
        {
            if (request.IsFinally || request.WalletType != WalletType.Deposit)
                return OperationResult.Error("این فرمان فقط درخواست شارژ ثبت می‌کند؛ تأیید از سمت پرداخت انجام می‌شود");
            if (await _users.GetAsync(request.UserId) == null) return OperationResult.NotFound();
            var account = await _wallets.GetByUser(request.UserId);
            if (account == null)
            {
                account = new WalletAccount(request.UserId);
                await _wallets.AddAsync(account);
            }
            var transactionId = account.RequestDeposit(request.Price, request.Description);
            await _wallets.Save();
            return OperationResult.Success(transactionId.ToString());
        }
    }
}
