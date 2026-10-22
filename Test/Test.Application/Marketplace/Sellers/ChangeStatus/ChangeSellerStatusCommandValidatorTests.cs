using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Marketplace.Sellers.ChangeStatus;
using Shop.Domain.Marketplace.Sellers.Enums;
using Test.Application.Marketplace.Sellers.Support;

namespace Test.Application.Marketplace.Sellers.ChangeStatus
{
    public class ChangeSellerStatusCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            foreach (var value in Enum.GetValues<SellerStatus>())
                yield return new object[] { new SellerCommandInput { Status = value }.ChangeStatus() };
            yield return new object[] { new SellerCommandInput { SellerId = long.MaxValue }.ChangeStatus() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new SellerCommandInput { SellerId = id }.ChangeStatus(), "SellerId" };
            }

            foreach (var value in new[] { (SellerStatus)(-1), (SellerStatus)int.MaxValue })
                yield return new object[] { new SellerCommandInput { Status = value }.ChangeStatus(), "Status" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutMutatingCommand(ChangeSellerStatusCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new ChangeSellerStatusCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(ChangeSellerStatusCommand command, string property)
        {
            //Arrange
            var validator = new ChangeSellerStatusCommandValidator();

            //Acct
            var result = validator.TestValidate(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenMultiplePropertiesInvalid_ReportsAll()
        {
            //Arrange
            var command = new SellerCommandInput
                    { UserId = 0, SellerId = 0, ShopName = "", NationalCode = "", Status = (SellerStatus)(-1) }
                .ChangeStatus();

            //Acct
            var result = new ChangeSellerStatusCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "SellerId", "Status" });
        }
    }
}