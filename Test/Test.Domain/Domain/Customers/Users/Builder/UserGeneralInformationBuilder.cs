using Shop.Domain.Customers.Users;
using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Domain.Customers.Users.Builder
{
    internal sealed class UserGeneralInformationBuilder
    {
        private long _cityId = 1;
        private string _postalCode = "1234567890";
        private string _postalAddress = "Test postal address";
        private string _phoneNumber = "09123456789";
        private string _name = "Test";
        private string _family = "User";
        private string _nationalCode = "1234567891";

        public UserGeneralInformationBuilder SetCityId(long cityId)
        {
            _cityId = cityId;
            return this;
        }

        public UserGeneralInformationBuilder SetPostalCode(string postalCode)
        {
            _postalCode = postalCode;
            return this;
        }

        public UserGeneralInformationBuilder SetPostalAddress(string postalAddress)
        {
            _postalAddress = postalAddress;
            return this;
        }

        public UserGeneralInformationBuilder SetPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        public UserGeneralInformationBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public UserGeneralInformationBuilder SetFamily(string family)
        {
            _family = family;
            return this;
        }

        public UserGeneralInformationBuilder SetNationalCode(string nationalCode)
        {
            _nationalCode = nationalCode;
            return this;
        }

        public UserGeneralInformation Build()
        {
            return Build(new UserBuilder().BuildRegistered());
        }

        public UserGeneralInformation Build(User owner)
        {
            ArgumentNullException.ThrowIfNull(owner);
            var details = new AddressDetails(_cityId, _postalCode, _postalAddress, _phoneNumber,
                _name, _family, _nationalCode);
            owner.AddAddress(details);
            return owner.Addresses.Last();
        }
    }
}