using FluentValidation.TestHelper;
using Shop.Application.Customers.Users.RemoveAddress;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.RemoveAddress
{
    public class RemoveUserAddressCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => new[] { new AddressCommandInput() }
            .Select(input => new object[] { input.RemoveAddress() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new AddressCommandInput { UserId = id }.RemoveAddress(), "UserId" };
                yield return new object[]
                    { new AddressCommandInput { Id = id }.RemoveAddress(), "GeneralInformationId" };
            }
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(RemoveUserAddressCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new RemoveUserAddressCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(RemoveUserAddressCommand command,
            string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new RemoveUserAddressCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
        }

        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public async Task Validate_WhenIdentifiersArePositive_HasNoErrors(long id)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new RemoveUserAddressCommandValidator();
            var command = new AddressCommandInput { UserId = id, Id = id }.RemoveAddress();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}