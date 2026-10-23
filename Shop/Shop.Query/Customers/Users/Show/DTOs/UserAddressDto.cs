namespace Shop.Query.Customers.Users.Show.DTOs
{
    public sealed record UserAddressDto(
        long Id,
        long CityId,
        string PostalCode,
        string PostalAddress,
        string PhoneNumber,
        string Name,
        string Family,
        string NationalCode,
        bool ActiveAddress);
}