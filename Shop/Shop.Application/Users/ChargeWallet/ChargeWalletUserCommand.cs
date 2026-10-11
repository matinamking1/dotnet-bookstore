using Common.Application;
using Shop.Domain.UserAgg.Enums;

namespace Shop.Application.Users.ChargeWallet
{
    public record ChargeWalletUserCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public double Price { get; private set; }
        public string Description { get; private set; }
        public bool IsFinally { get; private set; }
        public WalletType WalletType { get; private set; }

        public ChargeWalletUserCommand(long userId, double price, string description, bool isFinally,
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