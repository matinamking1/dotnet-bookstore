using Common.Domain;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Domain.Customers.Users
{
    public sealed class UserGeneralInformation : BaseEntity
    {
        public long UserId { get; internal set; }
        public long CityId { get; private set; }
        public string PostalCode { get; private set; } = string.Empty;
        public string PostalAddress { get; private set; } = string.Empty;
        public string PhoneNumber { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string Family { get; private set; } = string.Empty;
        public string NationalCode { get; private set; } = string.Empty;
        public bool ActiveAddress { get; private set; }

        private UserGeneralInformation()
        {
        }

        internal UserGeneralInformation(AddressDetails details) => Edit(details);

        internal void Edit(AddressDetails details)
        {
            var validated = DomainGuard.Required(details, nameof(details));
            CityId = validated.CityId;
            PostalCode = validated.PostalCode;
            PostalAddress = validated.PostalAddress;
            PhoneNumber = validated.PhoneNumber;
            Name = validated.Name;
            Family = validated.Family;
            NationalCode = validated.NationalCode;
        }

        internal void SetActive(bool active) => ActiveAddress = active;
    }
}