using Common.Application;

namespace Shop.Application.Customers.Users.EditAddress
{
    public record EditUserAddressCommand : IBaseCommand
    {
        public long UserGeneralInformationId { get; private set; }
        public long UserId { get; private set; }
        public long CityId { get; private set; }
        public string PostalCode { get; private set; }
        public string PostalAddress { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Name { get; private set; }
        public string Family { get; private set; }
        public string NationalCode { get; private set; }

        public EditUserAddressCommand(
            long userId,
            long cityId,
            string postalCode,
            string postalAddress,
            string phoneNumber,
            string name,
            string family,
            string nationalCode,
            long userGeneralInformationId
        )
        {
            UserId = userId;
            CityId = cityId;
            PostalCode = postalCode;
            PostalAddress = postalAddress;
            PhoneNumber = phoneNumber;
            Name = name;
            Family = family;
            NationalCode = nationalCode;
            UserGeneralInformationId = userGeneralInformationId;
        }
    }
}