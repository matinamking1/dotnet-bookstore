using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Customers.Users.Register;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.Register
{
    public class RegisterUserCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => UserCommandInput.ValidRegistrations()
            .Select(input => new object[] { input.Register() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in UserCommandInput.InvalidEmails()
                         .Concat(UserCommandInput.InvalidPasswords()))
                yield return new object[] { input.Register(), property };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(RegisterUserCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new RegisterUserCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(RegisterUserCommand command,
            string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new RegisterUserCommandValidator();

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
            var validator = new RegisterUserCommandValidator();
            var command = new UserCommandInput
                { Name = " ", Family = " ", Email = "invalid", Phone = "invalid", Password = "short" }.Register();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Distinct().Should().BeEquivalentTo("Email", "Password");
        }
    }
}