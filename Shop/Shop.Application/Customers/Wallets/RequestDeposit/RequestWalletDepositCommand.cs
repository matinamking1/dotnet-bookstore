using Common.Application;
using Shop.Domain.Customers.Wallets.Enums;

namespace Shop.Application.Customers.Wallets.RequestDeposit
{
    public record RequestWalletDepositCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public decimal Price { get; private set; }
        public string Description { get; private set; }
        public bool IsFinally { get; private set; }
        public WalletType WalletType { get; private set; }

        public RequestWalletDepositCommand(long userId, decimal price, string description, bool isFinally,
            WalletType walletType)
        {
            UserId = userId;
            Price = price;
            Description = description;
            IsFinally = isFinally;
            WalletType = walletType;
        }
    }
}