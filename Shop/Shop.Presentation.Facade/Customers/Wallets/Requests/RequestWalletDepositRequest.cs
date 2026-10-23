
namespace Shop.Presentation.Facade.Customers.Wallets.Requests
{
    public sealed record RequestWalletDepositRequest(decimal Price, string Description)
    {
        public override string ToString() => "RequestWalletDepositRequest { [redacted] }";
    }
}
