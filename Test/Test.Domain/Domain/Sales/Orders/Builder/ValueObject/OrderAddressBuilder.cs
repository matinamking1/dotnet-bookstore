using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Domain.Sales.Orders.Builder.ValueObject
{
    internal sealed class OrderAddressBuilder
    {
        private long _cityId = 1;
        private string _postalCode = "1234567890";
        private string _postalAddress = "Test postal address";
        private string _phoneNumber = "09123456789";
        private string _name = "Test";
        private string _family = "User";
        private string _nationalCode = "1234567891";

        public OrderAddressBuilder SetCityId(long cityId)
        {
            _cityId = cityId;
            return this;
        }

        public OrderAddressBuilder SetPostalCode(string postalCode)
        {
            _postalCode = postalCode;
            return this;
        }

        public OrderAddressBuilder SetPostalAddress(string postalAddress)
        {
            _postalAddress = postalAddress;
            return this;
        }

        public OrderAddressBuilder SetPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        public OrderAddressBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public OrderAddressBuilder SetFamily(string family)
        {
            _family = family;
            return this;
        }

        public OrderAddressBuilder SetNationalCode(string nationalCode)
        {
            _nationalCode = nationalCode;
            return this;
        }

        public OrderAddress Build()
        {
            var details = new AddressDetails(_cityId, _postalCode, _postalAddress, _phoneNumber,
                _name, _family, _nationalCode);
            return Build(details);
        }

        public OrderAddress Build(AddressDetails details)
        {
            return new OrderAddress(details);
        }
    }
}