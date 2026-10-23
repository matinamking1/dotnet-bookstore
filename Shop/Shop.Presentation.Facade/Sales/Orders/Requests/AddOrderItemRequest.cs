
namespace Shop.Presentation.Facade.Sales.Orders.Requests
{
    public sealed record AddOrderItemRequest(long ListingId, int Count)
    {
        public override string ToString() => "AddOrderItemRequest { [redacted] }";
    }
}
