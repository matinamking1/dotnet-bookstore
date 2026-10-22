using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Sales.Orders.AddItem;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.AddItem
{
    public class AddOrderItemCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new OrderCommandInput().AddItem() };
            yield return new object[] { new OrderCommandInput { UserId = long.MaxValue }.AddItem() };
            yield return new object[] { new OrderCommandInput { ListingId = long.MaxValue }.AddItem() };
            yield return new object[] { new OrderCommandInput { Count = int.MaxValue }.AddItem() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { UserId = value }.AddItem(), "UserId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { ListingId = value }.AddItem(), "ListingId" };
            foreach (var value in new[] { (int)0, -1, int.MinValue })
                yield return new object[] { new OrderCommandInput { Count = value }.AddItem(), "Count" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(AddOrderItemCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new AddOrderItemCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(AddOrderItemCommand command, string property)
        {
            //Arrange
            var validator = new AddOrderItemCommandValidator();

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
            }.AddItem();

            //Acct
            var result = new AddOrderItemCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should()
                .Contain(new[] { "UserId", "ListingId", "Count" });
        }
    }
}