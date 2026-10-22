using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Sales.Orders.Ship;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.Ship
{
    public class ShipOrderCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new OrderCommandInput().Ship() };
            yield return new object[] { new OrderCommandInput { UserId = long.MaxValue }.Ship() };
            yield return new object[] { new OrderCommandInput { OrderId = long.MaxValue }.Ship() };
            yield return new object[] { new OrderCommandInput { SellerId = long.MaxValue }.Ship() };
            yield return new object[] { new OrderCommandInput { TrackingCode = new string('x', 100) }.Ship() };
            yield return new object[]
                { new OrderCommandInput { TrackingCode = " " + new string('x', 100) + " " }.Ship() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { UserId = value }.Ship(), "UserId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { OrderId = value }.Ship(), "OrderId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { SellerId = value }.Ship(), "SellerId" };
            foreach (var value in new[] { null, "", " ", new string('x', 101) })
                yield return new object[] { new OrderCommandInput { TrackingCode = value! }.Ship(), "TrackingCode" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(ShipOrderCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new ShipOrderCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(ShipOrderCommand command, string property)
        {
            //Arrange
            var validator = new ShipOrderCommandValidator();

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
            }.Ship();

            //Acct
            var result = new ShipOrderCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should()
                .Contain(new[] { "UserId", "OrderId", "SellerId", "TrackingCode" });
        }
    }
}