using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Customers.Users.EditAddress;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.EditAddress
{
    public class EditUserAddressCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => AddressCommandInput.ValidInputs()
            .Select(input => new object[] { input.EditAddress() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in AddressCommandInput.InvalidInputs())
                yield return new object[] { input.EditAddress(), property };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new AddressCommandInput { UserId = id }.EditAddress(), "UserId" };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[]
                    { new AddressCommandInput { Id = id }.EditAddress(), "UserGeneralInformationId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(EditUserAddressCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new EditUserAddressCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(EditUserAddressCommand command,
            string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new EditUserAddressCommandValidator();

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
            var validator = new EditUserAddressCommandValidator();
            var command = new AddressCommandInput { UserId = id, Id = id }.EditAddress();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }


        [Fact]
        public async Task Validate_WhenSeveralFieldsAreInvalid_ReportsAllAffectedProperties()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new EditUserAddressCommandValidator();
            var command = new AddressCommandInput
                { Name = " ", Family = " ", PostalCode = "invalid", NationalCode = "invalid" }.EditAddress();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Distinct().Should()
                .BeEquivalentTo("Name", "Family", "PostalCode", "NationalCode");
        }
    }
}