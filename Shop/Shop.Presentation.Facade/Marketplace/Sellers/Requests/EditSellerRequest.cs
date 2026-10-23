
namespace Shop.Presentation.Facade.Marketplace.Sellers.Requests
{
    public sealed record EditSellerRequest(string ShopName, string NationalCode)
    {
        public override string ToString() => "EditSellerRequest { [redacted] }";
    }
}
