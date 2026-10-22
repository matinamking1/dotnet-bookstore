using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Customers.Users.Create;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.Create
{
    public class CreateUserCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => UserCommandInput.ValidProfiles()
            .Select(input => new object[] { input.Create() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in UserCommandInput.InvalidProfiles()
                         .Concat(UserCommandInput.InvalidPasswords()))
                yield return new object[] { input.Create(), property };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(CreateUserCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new CreateUserCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(CreateUserCommand command,
            string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new CreateUserCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
        }

        [Fact]
        public async Task Validate_WhenSeveralFieldsAreInvalid_ReportsAllAffectedProperties()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new CreateUserCommandValidator();
            var command = new UserCommandInput
                { Name = " ", Family = " ", Email = "invalid", Phone = "invalid", Password = "short" }.Create();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Distinct().Should()
                .BeEquivalentTo("Name", "Family", "Email", "PhoneNumber", "Password");
        }
    }
}