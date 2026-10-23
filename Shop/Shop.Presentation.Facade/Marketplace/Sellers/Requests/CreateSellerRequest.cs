
namespace Shop.Presentation.Facade.Marketplace.Sellers.Requests
{
    public sealed record CreateSellerRequest(string ShopName, string NationalCode)
    {
        public override string ToString() => "CreateSellerRequest { [redacted] }";
    }
}
