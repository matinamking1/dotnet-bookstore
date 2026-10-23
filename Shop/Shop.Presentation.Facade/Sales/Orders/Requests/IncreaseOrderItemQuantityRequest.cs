
namespace Shop.Presentation.Facade.Sales.Orders.Requests
{
    public sealed record IncreaseOrderItemQuantityRequest(int Count)
    {
        public override string ToString() => "IncreaseOrderItemQuantityRequest { [redacted] }";
    }
}
