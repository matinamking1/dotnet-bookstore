
namespace Shop.Presentation.Facade.Sales.Orders.Requests
{
    public sealed record ShipOrderRequest(string TrackingCode)
    {
        public override string ToString() => "ShipOrderRequest { [redacted] }";
    }
}
