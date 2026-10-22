using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Sales.Orders.IncreaseItemQuantity;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.IncreaseItemQuantity
{
    public class IncreaseOrderItemQuantityCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new OrderCommandInput().IncreaseItemQuantity() };
            yield return new object[] { new OrderCommandInput { UserId = long.MaxValue }.IncreaseItemQuantity() };
            yield return new object[] { new OrderCommandInput { ItemId = long.MaxValue }.IncreaseItemQuantity() };
            yield return new object[] { new OrderCommandInput { Count = int.MaxValue }.IncreaseItemQuantity() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { UserId = value }.IncreaseItemQuantity(), "UserId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { ItemId = value }.IncreaseItemQuantity(), "ItemId" };
            foreach (var value in new[] { (int)0, -1, int.MinValue })
                yield return new object[] { new OrderCommandInput { Count = value }.IncreaseItemQuantity(), "Count" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(IncreaseOrderItemQuantityCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new IncreaseOrderItemQuantityCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(IncreaseOrderItemQuantityCommand command, string property)
        {
            //Arrange
            var validator = new IncreaseOrderItemQuantityCommandValidator();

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
            }.IncreaseItemQuantity();

            //Acct
            var result = new IncreaseOrderItemQuantityCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "UserId", "ItemId", "Count" });
        }
    }
}