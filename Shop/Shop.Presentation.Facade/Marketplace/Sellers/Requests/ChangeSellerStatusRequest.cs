using Shop.Domain.Marketplace.Sellers.Enums;

namespace Shop.Presentation.Facade.Marketplace.Sellers.Requests
{
    public sealed record ChangeSellerStatusRequest(SellerStatus Status)
    {
        public override string ToString() => "ChangeSellerStatusRequest { [redacted] }";
    }
}
