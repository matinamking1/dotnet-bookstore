namespace Shop.Domain.Shared.ValueObject
{
    public sealed record AddressDetails
    {
        public long CityId { get; }
        public string PostalCode { get; }
        public string PostalAddress { get; }
        public string PhoneNumber { get; }
        public string Name { get; }
        public string Family { get; }
        public string NationalCode { get; }

        public AddressDetails(long city, string postalCode, string postalAddress, string phoneNumber,
            string name, string family, string nationalCode)
        {
            CityId = DomainGuard.Id(city, nameof(CityId));
            PostalCode = DomainGuard.PostalCode(postalCode);
            PostalAddress = DomainGuard.Text(postalAddress, nameof(PostalAddress), 500);
            PhoneNumber = DomainGuard.Phone(phoneNumber);
            Name = DomainGuard.Text(name, nameof(Name), 50);
            Family = DomainGuard.Text(family, nameof(Family), 50);
            NationalCode = DomainGuard.NationalCode(nationalCode);
        }
    }
}