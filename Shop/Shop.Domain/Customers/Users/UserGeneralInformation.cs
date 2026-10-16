using Common.Domain;
using Shop.Domain.Shared;

namespace Shop.Domain.Customers.Users
{
    public class UserGeneralInformation : BaseEntity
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
        private UserGeneralInformation() { }

        public UserGeneralInformation(long city, string postalCode, string postalAddress, string phoneNumber,
            string name, string family, string nationalCode) =>
            Edit(city, postalCode, postalAddress, phoneNumber, name, family, nationalCode);

        internal void Edit(long city, string postalCode, string postalAddress, string phoneNumber,
            string name, string family, string nationalCode)
        {
            var validated = new AddressDetails(city, postalCode, postalAddress, phoneNumber, name, family, nationalCode);
            CityId = validated.CityId;
            PostalCode = validated.PostalCode;
            PostalAddress = validated.PostalAddress;
            PhoneNumber = validated.PhoneNumber;
            Name = validated.Name;
            Family = validated.Family;
            NationalCode = validated.NationalCode;
        }

        internal void SetActive(bool active) => ActiveAddress = active;
        internal UserGeneralInformation CopyFor(long userId) =>
            new(CityId, PostalCode, PostalAddress, PhoneNumber, Name, Family, NationalCode) { UserId = userId };
    }
}
