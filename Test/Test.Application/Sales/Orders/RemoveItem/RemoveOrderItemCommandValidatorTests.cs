using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Sales.Orders.RemoveItem;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.RemoveItem
{
    public class RemoveOrderItemCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new OrderCommandInput().RemoveItem() };
            yield return new object[] { new OrderCommandInput { UserId = long.MaxValue }.RemoveItem() };
            yield return new object[] { new OrderCommandInput { ItemId = long.MaxValue }.RemoveItem() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { UserId = value }.RemoveItem(), "UserId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { ItemId = value }.RemoveItem(), "OrderItemId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(RemoveOrderItemCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new RemoveOrderItemCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(RemoveOrderItemCommand command, string property)
        {
            //Arrange
            var validator = new RemoveOrderItemCommandValidator();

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
            }.RemoveItem();

            //Acct
            var result = new RemoveOrderItemCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "UserId", "OrderItemId" });
        }
    }
}