namespace Shop.Query.Sales.Orders.Show.DTOs
{
    public sealed record OrderAddressDto(
        long CityId,
        string PostalCode,
        string PostalAddress,
        string PhoneNumber,
        string Name,
        string Family,
        string NationalCode);
}