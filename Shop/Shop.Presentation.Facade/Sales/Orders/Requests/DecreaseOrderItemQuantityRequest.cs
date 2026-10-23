
namespace Shop.Presentation.Facade.Sales.Orders.Requests
{
    public sealed record DecreaseOrderItemQuantityRequest(int Count)
    {
        public override string ToString() => "DecreaseOrderItemQuantityRequest { [redacted] }";
    }
}
