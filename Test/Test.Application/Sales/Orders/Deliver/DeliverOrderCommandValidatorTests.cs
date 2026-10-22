using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Sales.Orders.Deliver;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.Deliver
{
    public class DeliverOrderCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new OrderCommandInput().Deliver() };
            yield return new object[] { new OrderCommandInput { UserId = long.MaxValue }.Deliver() };
            yield return new object[] { new OrderCommandInput { OrderId = long.MaxValue }.Deliver() };
            yield return new object[] { new OrderCommandInput { SellerId = long.MaxValue }.Deliver() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { UserId = value }.Deliver(), "UserId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { OrderId = value }.Deliver(), "OrderId" };
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { SellerId = value }.Deliver(), "SellerId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(DeliverOrderCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new DeliverOrderCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(DeliverOrderCommand command, string property)
        {
            //Arrange
            var validator = new DeliverOrderCommandValidator();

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
            }.Deliver();

            //Acct
            var result = new DeliverOrderCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should()
                .Contain(new[] { "UserId", "OrderId", "SellerId" });
        }
    }
}