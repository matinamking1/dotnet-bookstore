using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Domain.Customers.Wallets.Enums;

namespace Test.Application.Customers.Wallets.Support
{
    internal sealed class WalletCommandInput
    {
        public long UserId { get; set; } = 42;
        public decimal Price { get; set; } = 10000m;
        public string Description { get; set; } = "Deposit request";
        public bool IsFinally { get; set; }
        public WalletType WalletType { get; set; } = WalletType.Deposit;
        public RequestWalletDepositCommand Build() => new(UserId, Price, Description, IsFinally, WalletType);
    }
}