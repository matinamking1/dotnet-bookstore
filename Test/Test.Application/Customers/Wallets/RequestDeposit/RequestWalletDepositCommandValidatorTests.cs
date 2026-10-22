using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Domain.Customers.Wallets.Enums;
using Test.Application.Customers.Wallets.Support;

namespace Test.Application.Customers.Wallets.RequestDeposit
{
    public class RequestWalletDepositCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new WalletCommandInput().Build() };
            foreach (var price in new[] { 10000.01m, 9999999999999999.99m, 10000.000m, 10000.0100m })
                yield return new object[] { new WalletCommandInput { Price = price }.Build() };
            foreach (var description in new[]
                         { "x", new string('x', 500), "  " + new string('x', 500) + "  ", "شارژ کیف پول" })
                yield return new object[] { new WalletCommandInput { Description = description }.Build() };
            yield return new object[] { new WalletCommandInput { UserId = long.MaxValue }.Build() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new WalletCommandInput { UserId = id }.Build(), "UserId" };
            foreach (var price in new[]
                     {
                         0m, -1m, 9999m, 9999.99m, 10000.001m, 10000000000000000m, decimal.MaxValue, decimal.MinValue
                     })
                yield return new object[] { new WalletCommandInput { Price = price }.Build(), "Price" };
            foreach (var description in new[]
                         { null, "", "  ", new string('x', 501), " " + new string('x', 501) + " " })
                yield return new object[]
                    { new WalletCommandInput { Description = description! }.Build(), "Description" };
            yield return new object[] { new WalletCommandInput { IsFinally = true }.Build(), "IsFinally" };
            foreach (var type in new[] { WalletType.Withdrawal, (WalletType)(-1), (WalletType)int.MaxValue })
                yield return new object[] { new WalletCommandInput { WalletType = type }.Build(), "WalletType" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(RequestWalletDepositCommand command)
        {
            //Arrange
            var validator = new RequestWalletDepositCommandValidator();
            var original = command with { };
            //Acct
            var result = validator.TestValidate(command);
            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(RequestWalletDepositCommand command, string property)
        {
            //Arrange
            var validator = new RequestWalletDepositCommandValidator();
            //Acct
            var result = validator.TestValidate(command);
            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenSeveralFieldsAreInvalid_ReportsAllFields()
        {
            //Arrange
            var command = new WalletCommandInput
                    { UserId = 0, Price = 0, Description = "", IsFinally = true, WalletType = WalletType.Withdrawal }
                .Build();
            //Acct
            var result = new RequestWalletDepositCommandValidator().Validate(command);
            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[]
                { "UserId", "Price", "Description", "IsFinally", "WalletType" });
        }
    }
}