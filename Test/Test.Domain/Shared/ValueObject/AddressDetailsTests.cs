using Common.Domain.Exceptions;
using Test.Domain.Shared.Builder.ValueObject;

namespace Test.Domain.Shared.ValueObject
{
    public class AddressDetailsTests
    {
        [Fact]
        public void Constructor_ShouldPreserveAllAddressFields()
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetCityId(42).SetPostalCode("0123456789")
                .SetPostalAddress("Book Street 12").SetPhoneNumber("09987654321")
                .SetName("Ali").SetFamily("Ahmadi").SetNationalCode("9876543210");

            //Acct
            var details = builder.Build();

            //Assert
            Assert.Equal(42L, details.CityId);
            Assert.Equal("0123456789", details.PostalCode);
            Assert.Equal("Book Street 12", details.PostalAddress);
            Assert.Equal("09987654321", details.PhoneNumber);
            Assert.Equal("Ali", details.Name);
            Assert.Equal("Ahmadi", details.Family);
            Assert.Equal("9876543210", details.NationalCode);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(-1L)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectInvalidCityId(long id)
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetCityId(id);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public void Constructor_ShouldAcceptPositiveCityIdBoundaries(long id)
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetCityId(id);

            //Acct
            var details = builder.Build();

            //Assert
            Assert.Equal(id, details.CityId);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingPostalAddress(string? value)
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetPostalAddress(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(500)]
        public void Constructor_ShouldAcceptTrimmedPostalAddressLengthBoundaries(int length)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new AddressDetailsBuilder().SetPostalAddress($"  {value}  ");

            //Acct
            var details = builder.Build();

            //Assert
            Assert.Equal(value, details.PostalAddress);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongPostalAddress()
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetPostalAddress(new string('a', 501));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingName(string? value)
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetName(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(50)]
        public void Constructor_ShouldAcceptTrimmedNameLengthBoundaries(int length)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new AddressDetailsBuilder().SetName($"  {value}  ");

            //Acct
            var details = builder.Build();

            //Assert
            Assert.Equal(value, details.Name);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongName()
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetName(new string('a', 51));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingFamily(string? value)
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetFamily(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(50)]
        public void Constructor_ShouldAcceptTrimmedFamilyLengthBoundaries(int length)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new AddressDetailsBuilder().SetFamily($"  {value}  ");

            //Acct
            var details = builder.Build();

            //Assert
            Assert.Equal(value, details.Family);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongFamily()
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetFamily(new string('a', 51));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("123456789")]
        [InlineData("12345678901")]
        [InlineData("12345a7890")]
        [InlineData("۱۲۳۴۵۶۷۸۹۰")]
        [InlineData("12345 7890")]
        [InlineData(" 1234567890 ")]
        public void Constructor_ShouldRejectInvalidPostalCode(string? value)
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetPostalCode(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("0912345678")]
        [InlineData("091234567890")]
        [InlineData("08123456789")]
        [InlineData("+989123456789")]
        [InlineData("۰۹۱۲۳۴۵۶۷۸۹")]
        [InlineData("09123a56789")]
        [InlineData("09123 56789")]
        public void Constructor_ShouldRejectInvalidPhoneNumber(string? value)
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetPhoneNumber(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("123456789")]
        [InlineData("12345678901")]
        [InlineData("1234567890")]
        [InlineData("0000000000")]
        [InlineData("1111111111")]
        [InlineData("12345a7891")]
        [InlineData("۱۲۳۴۵۶۷۸۹۱")]
        [InlineData(" 1234567891 ")]
        public void Constructor_ShouldRejectInvalidNationalCode(string? value)
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetNationalCode(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldTrimPhoneNumberAndPreserveLeadingZero()
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetPhoneNumber("  09123456789  ");

            //Acct
            var details = builder.Build();

            //Assert
            Assert.Equal("09123456789", details.PhoneNumber);
        }

        [Theory]
        [InlineData("1234567891")]
        [InlineData("9876543210")]
        public void Constructor_ShouldAcceptValidNationalCodes(string code)
        {
            //Arrange
            var builder = new AddressDetailsBuilder().SetNationalCode(code);

            //Acct
            var details = builder.Build();

            //Assert
            Assert.Equal(code, details.NationalCode);
        }

        [Fact]
        public void Equality_ShouldCompareNormalizedAddressValues()
        {
            //Arrange
            var first = new AddressDetailsBuilder().SetName("  Test  ").SetPhoneNumber(" 09123456789 ").Build();
            var second = new AddressDetailsBuilder().Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.NotSame(first, second);
            Assert.True(equal);
            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(6)]
        public void Equality_ShouldDistinguishDifferenceInEveryField(int field)
        {
            //Arrange
            var first = new AddressDetailsBuilder().Build();
            var builder = new AddressDetailsBuilder();
            switch (field)
            {
                case 0: builder.SetCityId(2); break;
                case 1: builder.SetPostalCode("0987654321"); break;
                case 2: builder.SetPostalAddress("Other Address"); break;
                case 3: builder.SetPhoneNumber("09987654321"); break;
                case 4: builder.SetName("Other Name"); break;
                case 5: builder.SetFamily("Other Family"); break;
                case 6: builder.SetNationalCode("9876543210"); break;
            }

            var second = builder.Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.False(equal);
            Assert.NotEqual(first, second);
        }
    }
}