using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Sales.Orders.Cancel;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.Cancel
{
    public class CancelOrderCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new OrderCommandInput().Cancel() };
            yield return new object[] { new OrderCommandInput { UserId = long.MaxValue }.Cancel() };
            yield return new object[] { new OrderCommandInput { OrderId = long.MaxValue }.Cancel() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { UserId = value }.Cancel(), "UserId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { OrderId = value }.Cancel(), "OrderId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(CancelOrderCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new CancelOrderCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(CancelOrderCommand command, string property)
        {
            //Arrange
            var validator = new CancelOrderCommandValidator();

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
            }.Cancel();

            //Acct
            var result = new CancelOrderCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "UserId", "OrderId" });
        }
    }
}