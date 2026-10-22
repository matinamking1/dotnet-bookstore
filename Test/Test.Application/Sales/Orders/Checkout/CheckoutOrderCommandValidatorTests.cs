using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Sales.Orders.Checkout;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.Checkout
{
    public class CheckoutOrderCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new OrderCommandInput().Checkout() };
            yield return new object[] { new OrderCommandInput { UserId = long.MaxValue }.Checkout() };
            yield return new object[] { new OrderCommandInput { OrderId = long.MaxValue }.Checkout() };
            yield return new object[] { new OrderCommandInput { CityId = long.MaxValue }.Checkout() };
            yield return new object[] { new OrderCommandInput { Name = "  " + new string('x', 50) + "  " }.Checkout() };
            yield return new object[]
                { new OrderCommandInput { Family = "  " + new string('x', 50) + "  " }.Checkout() };
            yield return new object[]
                { new OrderCommandInput { PostalAddress = "  " + new string('x', 500) + "  " }.Checkout() };
            yield return new object[]
                { new OrderCommandInput { PhoneNumber = " 09123456789 ", Name = "  Ab ", Family = " Cd " }.Checkout() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { UserId = value }.Checkout(), "UserId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { OrderId = value }.Checkout(), "OrderId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { CityId = value }.Checkout(), "CityId" };
            foreach (var value in new[]
                         { null, "", " ", new string('x', 51), " " + new string('x', 51) + " ", "x", " x " })
                yield return new object[] { new OrderCommandInput { Name = value! }.Checkout(), "Name" };
            foreach (var value in new[]
                         { null, "", " ", new string('x', 51), " " + new string('x', 51) + " ", "x", " x " })
                yield return new object[] { new OrderCommandInput { Family = value! }.Checkout(), "Family" };
            foreach (var value in new[] { null, "", " ", new string('x', 501), " " + new string('x', 501) + " " })
                yield return new object[]
                    { new OrderCommandInput { PostalAddress = value! }.Checkout(), "PostalAddress" };
            foreach (var value in new[]
                     {
                         null, "", " ", "123456789", "12345678901", "۱۲۳۴۵۶۷۸۹۰", "123456789a", " 1234567890",
                         "1234567890\n"
                     })
                yield return new object[] { new OrderCommandInput { PostalCode = value! }.Checkout(), "PostalCode" };
            foreach (var value in new[]
                     {
                         null, "", " ", "1234567890", "1111111111", "0000000000", "۱۲۳۴۵۶۷۸۹۱", " 1234567891",
                         "123456789"
                     })
                yield return new object[]
                    { new OrderCommandInput { NationalCode = value! }.Checkout(), "NationalCode" };
            foreach (var value in new[]
                         { null, "", " ", "0912345678", "08123456789", "۰۹۱۲۳۴۵۶۷۸۹", "0912345678a", "091234567890" })
                yield return new object[] { new OrderCommandInput { PhoneNumber = value! }.Checkout(), "PhoneNumber" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(CheckoutOrderCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new CheckoutOrderCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(CheckoutOrderCommand command, string property)
        {
            //Arrange
            var validator = new CheckoutOrderCommandValidator();

            //Acct
            var result = validator.TestValidate(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenSeveralPropertiesInvalid_ReportsAll()
        {
            //Arrange
            var command = new OrderCommandInput
            {
                UserId = 0, OrderId = 0, CityId = 0, SellerId = 0,
                ItemId = 0, ListingId = 0, Count = 0, PostalCode = "", Name = "", Family = "", NationalCode = "",
                PhoneNumber = "", PostalAddress = "", PaymentReference = "", TrackingCode = ""
            }.Checkout();

            //Acct
            var result = new CheckoutOrderCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[]
            {
                "UserId", "OrderId", "CityId", "PostalCode", "Name", "Family", "NationalCode", "PhoneNumber",
                "PostalAddress"
            });
        }
    }
}