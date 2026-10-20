using Common.Domain.Exceptions;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Shared.ValueObject;
using Test.Domain.Domain.Sales.Orders.Builder;
using Test.Domain.Domain.Sales.Orders.Builder.ValueObject;

namespace Test.Domain.Domain.Sales.Orders.ValueObject
{
    public class OrderAddressTests
    {
        [Fact]
        public void Constructor_ShouldCopyEveryFieldFromAddressDetails()
        {
            //Arrange
            var details = new AddressDetails(42, "0987654321", "Book Street 12", "09987654321",
                "Ali", "Ahmadi", "9876543210");

            //Acct
            var address = new OrderAddressBuilder().Build(details);

            //Assert
            Assert.Equal(details.CityId, address.CityId);
            Assert.Equal(details.PostalCode, address.PostalCode);
            Assert.Equal(details.PostalAddress, address.PostalAddress);
            Assert.Equal(details.PhoneNumber, address.PhoneNumber);
            Assert.Equal(details.Name, address.Name);
            Assert.Equal(details.Family, address.Family);
            Assert.Equal(details.NationalCode, address.NationalCode);
        }

        [Fact]
        public void Constructor_ShouldRejectNullDetails()
        {
            //Arrange
            var builder = new OrderAddressBuilder();

            //Acct
            Action action = () => builder.Build(null!);

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldPreserveNormalizedDetailsAndLeadingZeroes()
        {
            //Arrange
            var details = new AddressDetails(1, "0123456789", "  Test Address  ", " 09123456789 ",
                "  Ali  ", "  Ahmadi  ", "1234567891");

            //Acct
            var address = new OrderAddressBuilder().Build(details);

            //Assert
            Assert.Equal("0123456789", address.PostalCode);
            Assert.Equal("Test Address", address.PostalAddress);
            Assert.Equal("09123456789", address.PhoneNumber);
            Assert.Equal("Ali", address.Name);
            Assert.Equal("Ahmadi", address.Family);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(500, 50)]
        public void Constructor_ShouldPreserveValidTextLengthBoundaries(int addressLength, int nameLength)
        {
            //Arrange
            var details = new AddressDetails(1, "1234567890", new string('a', addressLength),
                "09123456789", new string('b', nameLength), new string('c', nameLength), "1234567891");

            //Acct
            var address = new OrderAddressBuilder().Build(details);

            //Assert
            Assert.Equal(details.PostalAddress, address.PostalAddress);
            Assert.Equal(details.Name, address.Name);
            Assert.Equal(details.Family, address.Family);
        }

        [Fact]
        public void Equality_ShouldCompareValuesAcrossIndependentDetails()
        {
            //Arrange
            var first = new OrderAddressBuilder().Build();
            var second = new OrderAddressBuilder().Build();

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
        public void Equality_ShouldDistinguishDifferenceInEveryAddressField(int field)
        {
            //Arrange
            var first = new OrderAddressBuilder().Build();
            var builder = new OrderAddressBuilder();
            switch (field)
            {
                case 0: builder.SetCityId(2); break;
                case 1: builder.SetPostalCode("0987654321"); break;
                case 2: builder.SetPostalAddress("Different Address"); break;
                case 3: builder.SetPhoneNumber("09987654321"); break;
                case 4: builder.SetName("Different Name"); break;
                case 5: builder.SetFamily("Different Family"); break;
                default: builder.SetNationalCode("9876543210"); break;
            }

            var second = builder.Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.False(equal);
            Assert.NotEqual(first, second);
        }

        [Fact]
        public void Checkout_ShouldStoreIndependentValueEqualAddressCopy()
        {
            //Arrange
            var address = new OrderAddressBuilder().Build();
            var order = new OrderBuilder().Build();
            var book = new PurchasedBook(1, 1, 1, "Book", null, "Publisher", null, "Shop",
                new Slug("book"), "book.jpg", BookCondition.New, "New");
            order.AddItem(1, 100m, 1, book);
            var now = new DateTime(2026, 10, 20, 12, 0, 0, DateTimeKind.Utc);

            //Acct
            order.Checkout(address, new ShippingMethod("Post", 10m), now, now.AddMinutes(10));

            //Assert
            Assert.NotNull(order.Address);
            Assert.NotSame(address, order.Address);
            Assert.Equal(address, order.Address);
            Assert.Equal(address.GetHashCode(), order.Address.GetHashCode());
        }
    }
}