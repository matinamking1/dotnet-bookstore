using Common.Domain;

namespace Shop.Domain.Sales.Orders
{
    // Immutable delivery snapshot; changing a saved user address cannot change an order.
    public record OrderAddress
    {
        public long CityId { get; private set; }
        public string PostalCode { get; private set; } = string.Empty;
        public string PostalAddress { get; private set; } = string.Empty;
        public string PhoneNumber { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string Family { get; private set; } = string.Empty;
        public string NationalCode { get; private set; } = string.Empty;
        private OrderAddress() { }

        public OrderAddress(long city, string postalCode, string postalAddress, string phoneNumber,
            string name, string family, string nationalCode)
        {
            var details = new AddressDetails(city, postalCode, postalAddress, phoneNumber, name, family, nationalCode);
            CityId = details.CityId;
            PostalCode = details.PostalCode;
            PostalAddress = details.PostalAddress;
            PhoneNumber = details.PhoneNumber;
            Name = details.Name;
            Family = details.Family;
            NationalCode = details.NationalCode;
        }

        internal OrderAddress Copy() => new(CityId, PostalCode, PostalAddress, PhoneNumber, Name, Family, NationalCode);
    }
}
