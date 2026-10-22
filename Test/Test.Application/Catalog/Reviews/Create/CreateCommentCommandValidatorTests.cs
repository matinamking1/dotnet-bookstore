using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Catalog.Reviews.Create;
using Test.Application.Catalog.Reviews.Support;

namespace Test.Application.Catalog.Reviews.Create
{
    public class CreateCommentCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => ReviewCommandInput.ValidTextInputs()
            .Select(input => new object[] { input.Create() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in ReviewCommandInput.InvalidTextInputs())
                yield return new object[] { input.Create(), property };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(CreateCommentCommand command)
        {
            //Arrange
            var validator = new CreateCommentCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(CreateCommentCommand command,
            string property)
        {
            //Arrange
            var validator = new CreateCommentCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
            result.Errors.Should().OnlyContain(error => !string.IsNullOrWhiteSpace(error.ErrorMessage));
        }

        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public async Task Validate_WhenIdentifiersArePositive_HasNoErrors(long id)
        {
            //Arrange
            var validator = new CreateCommentCommandValidator();
            var command = new ReviewCommandInput { UserId = id, BookId = id }.Create();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Validate_WhenMultiplePropertiesAreInvalid_ReportsAllErrors()
        {
            //Arrange
            var validator = new CreateCommentCommandValidator();
            var command = new ReviewCommandInput { Id = 0, UserId = 0, BookId = 0, Text = " " }.Create();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Distinct().Should()
                .BeEquivalentTo("UserId", "BookId", "Text");
        }

        [Fact]
        public async Task Validate_WhenTextHasSurroundingWhitespace_DoesNotMutateCommand()
        {
            //Arrange
            var validator = new CreateCommentCommandValidator();
            var command = new ReviewCommandInput { Text = "  Valid review  " }.Create();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Text.Should().Be("  Valid review  ");
        }
    }
}