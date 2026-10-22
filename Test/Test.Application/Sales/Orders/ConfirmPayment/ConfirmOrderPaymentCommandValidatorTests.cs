using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Sales.Orders.ConfirmPayment;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.ConfirmPayment
{
    public class ConfirmOrderPaymentCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new OrderCommandInput().ConfirmPayment() };
            yield return new object[] { new OrderCommandInput { OrderId = long.MaxValue }.ConfirmPayment() };
            yield return new object[]
                { new OrderCommandInput { PaymentReference = new string('x', 150) }.ConfirmPayment() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var value in new[] { (long)0, -1, long.MinValue })
                yield return new object[] { new OrderCommandInput { OrderId = value }.ConfirmPayment(), "OrderId" };
            foreach (var value in new[] { null, "", " ", new string('x', 151) })
                yield return new object[]
                    { new OrderCommandInput { PaymentReference = value! }.ConfirmPayment(), "PaymentReference" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(ConfirmOrderPaymentCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new ConfirmOrderPaymentCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(ConfirmOrderPaymentCommand command, string property)
        {
            //Arrange
            var validator = new ConfirmOrderPaymentCommandValidator();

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
            }.ConfirmPayment();

            //Acct
            var result = new ConfirmOrderPaymentCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "OrderId", "PaymentReference" });
        }
    }
}