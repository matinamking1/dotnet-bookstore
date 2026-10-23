
namespace Shop.Presentation.Facade.Customers.Users.Requests
{
    public sealed record AddUserAddressRequest(long CityId, string PostalCode, string PostalAddress, string PhoneNumber, string Name, string Family, string NationalCode)
    {
        public override string ToString() => "AddUserAddressRequest { [redacted] }";
    }
}
