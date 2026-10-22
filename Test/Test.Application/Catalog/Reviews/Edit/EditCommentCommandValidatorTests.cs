using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Catalog.Reviews.Edit;
using Test.Application.Catalog.Reviews.Support;

namespace Test.Application.Catalog.Reviews.Edit
{
    public class EditCommentCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => ReviewCommandInput.ValidTextInputs()
            .Select(input => new object[] { input.Edit() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in ReviewCommandInput.InvalidTextInputs())
                yield return new object[] { input.Edit(), property };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new ReviewCommandInput { Id = id }.Edit(), "Id" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(EditCommentCommand command)
        {
            //Arrange
            var validator = new EditCommentCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(EditCommentCommand command,
            string property)
        {
            //Arrange
            var validator = new EditCommentCommandValidator();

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
            var validator = new EditCommentCommandValidator();
            var command = new ReviewCommandInput { Id = id, UserId = id, BookId = id }.Edit();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Validate_WhenMultiplePropertiesAreInvalid_ReportsAllErrors()
        {
            //Arrange
            var validator = new EditCommentCommandValidator();
            var command = new ReviewCommandInput { Id = 0, UserId = 0, BookId = 0, Text = " " }.Edit();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Distinct().Should()
                .BeEquivalentTo("Id", "UserId", "BookId", "Text");
        }

        [Fact]
        public async Task Validate_WhenTextHasSurroundingWhitespace_DoesNotMutateCommand()
        {
            //Arrange
            var validator = new EditCommentCommandValidator();
            var command = new ReviewCommandInput { Text = "  Valid review  " }.Edit();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Text.Should().Be("  Valid review  ");
        }
    }
}