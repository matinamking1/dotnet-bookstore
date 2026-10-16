using Common.Application;
namespace Shop.Application.Sales.Orders.Checkout
{
    public record CheckoutOrderCommand(long UserId, long OrderId, long CityId, string PostalCode, string PostalAddress,
        string PhoneNumber, string Name, string Family, string NationalCode) : IBaseCommand;
}
