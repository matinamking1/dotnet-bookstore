using NSubstitute;
using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Customers.Users.Edit;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.Edit
{
    public class EditUserCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => UserCommandInput.ValidProfiles()
            .Select(input => new object[] { input.Edit() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in UserCommandInput.InvalidProfiles())
                yield return new object[] { input.Edit(), property };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new UserCommandInput { UserId = id }.Edit(), "UserId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(EditUserCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new EditUserCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(EditUserCommand command,
            string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new EditUserCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
        }

        [Fact]
        public async Task Validate_WhenAvatarIsInvalid_ReportsAvatarErrorWithRequestToken()
        {
            //Arrange
            var context = new UserCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Content.IsImageAsync(context.Image, source.Token).Returns(false);
            var validator = new EditUserCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(context.Edit(true), cancellationToken: source.Token);

            //Assert
            result.ShouldHaveValidationErrorFor(command => command.AvatarName).Only();
            await context.Content.Received(1).IsImageAsync(context.Image, source.Token);
        }

        [Fact]
        public async Task Validate_WhenAvatarIsOmitted_DoesNotValidateFileContent()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new EditUserCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(context.Edit());

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }


        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public async Task Validate_WhenIdentifiersArePositive_HasNoErrors(long id)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var validator = new EditUserCommandValidator(context.Content);
            var command = new UserCommandInput { UserId = id }.Edit();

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
            var validator = new EditUserCommandValidator(context.Content);
            var command = new UserCommandInput
                { Name = " ", Family = " ", Email = "invalid", Phone = "invalid", Password = "short" }.Edit();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Distinct().Should()
                .BeEquivalentTo("Name", "Family", "Email", "PhoneNumber");
        }
    }
}