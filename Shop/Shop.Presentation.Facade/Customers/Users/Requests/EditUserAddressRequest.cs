
namespace Shop.Presentation.Facade.Customers.Users.Requests
{
    public sealed record EditUserAddressRequest(long CityId, string PostalCode, string PostalAddress, string PhoneNumber, string Name, string Family, string NationalCode)
    {
        public override string ToString() => "EditUserAddressRequest { [redacted] }";
    }
}
