using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Shared.Builder.ValueObject
{
    internal sealed class AddressDetailsBuilder
    {
        private long _cityId = 1;
        private string _postalCode = "1234567890";
        private string _postalAddress = "Test postal address";
        private string _phoneNumber = "09123456789";
        private string _name = "Test";
        private string _family = "User";
        private string _nationalCode = "1234567891";

        public AddressDetailsBuilder SetCityId(long cityId)
        {
            _cityId = cityId;
            return this;
        }

        public AddressDetailsBuilder SetPostalCode(string postalCode)
        {
            _postalCode = postalCode;
            return this;
        }

        public AddressDetailsBuilder SetPostalAddress(string postalAddress)
        {
            _postalAddress = postalAddress;
            return this;
        }

        public AddressDetailsBuilder SetPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        public AddressDetailsBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public AddressDetailsBuilder SetFamily(string family)
        {
            _family = family;
            return this;
        }

        public AddressDetailsBuilder SetNationalCode(string nationalCode)
        {
            _nationalCode = nationalCode;
            return this;
        }

        public AddressDetails Build()
        {
            return new AddressDetails(_cityId, _postalCode, _postalAddress, _phoneNumber,
                _name, _family, _nationalCode);
        }
    }
}