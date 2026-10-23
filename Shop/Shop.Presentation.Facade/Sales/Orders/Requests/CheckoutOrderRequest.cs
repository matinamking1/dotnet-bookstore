
namespace Shop.Presentation.Facade.Sales.Orders.Requests
{
    public sealed record CheckoutOrderRequest(long CityId, string PostalCode, string PostalAddress, string PhoneNumber, string Name, string Family, string NationalCode)
    {
        public override string ToString() => "CheckoutOrderRequest { [redacted] }";
    }
}
