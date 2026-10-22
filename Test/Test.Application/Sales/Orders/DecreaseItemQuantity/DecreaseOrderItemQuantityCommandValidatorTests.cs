using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Sales.Orders.DecreaseItemQuantity;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.DecreaseItemQuantity
{
    public class DecreaseOrderItemQuantityCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new OrderCommandInput().DecreaseItemQuantity() };
            yield return new object[] { new OrderCommandInput { UserId = long.MaxValue }.DecreaseItemQuantity() };
            yield return new object[] { new OrderCommandInput { ItemId = long.MaxValue }.DecreaseItemQuantity() };
            yield return new object[] { new OrderCommandInput { Count = int.MaxValue }.DecreaseItemQuantity() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { UserId = value }.DecreaseItemQuantity(), "UserId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { ItemId = value }.DecreaseItemQuantity(), "ItemId" };
            foreach (var value in new[] { (int)0, -1, int.MinValue })
                yield return new object[] { new OrderCommandInput { Count = value }.DecreaseItemQuantity(), "Count" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(DecreaseOrderItemQuantityCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new DecreaseOrderItemQuantityCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(DecreaseOrderItemQuantityCommand command, string property)
        {
            //Arrange
            var validator = new DecreaseOrderItemQuantityCommandValidator();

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
            }.DecreaseItemQuantity();

            //Acct
            var result = new DecreaseOrderItemQuantityCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "UserId", "ItemId", "Count" });
        }
    }
}