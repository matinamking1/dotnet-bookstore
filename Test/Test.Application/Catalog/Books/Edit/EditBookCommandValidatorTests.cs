using Common.Application.Files;
using FluentAssertions;
using FluentValidation.TestHelper;
using NSubstitute;
using Shop.Application.Catalog.Books.Edit;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.Edit
{
    public class EditBookCommandValidatorTests
    {
        public static IEnumerable<object[]> InvalidCommands()
        {
            var image = Substitute.For<IUploadedFile>();
            foreach (var (input, property) in BookCommandInput.InvalidInputs())
                yield return new object[] { input.Edit(image), property };
            foreach (var id in new[] { 0L, -1L })
                yield return new object[] { new BookCommandInput().Edit(null, id), "BookId" };
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenInputIsInvalid_ReportsTheAffectedProperty(EditBookCommand command,
            string property)
        {
            //Arrange
            var context = new BookCommandTestContext();
            var validator = new EditBookCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(error => error.PropertyName.StartsWith(property, StringComparison.Ordinal));
        }

        [Fact]
        public async Task Validate_WhenInputsAreAtValidBoundaries_HasNoErrors()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var validator = new EditBookCommandValidator(context.Content);

            foreach (var input in BookCommandInput.ValidInputs())
            {
                //Acct
                var result = await validator.TestValidateAsync(input.Edit(context.Image));

                //Assert
                result.ShouldNotHaveAnyValidationErrors();
            }
        }

        [Fact]
        public async Task Validate_WhenImageContentIsInvalid_ReportsImageErrorAndPassesToken()
        {
            //Arrange
            var context = new BookCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Content.IsImageAsync(context.Image, source.Token).Returns(false);
            var validator = new EditBookCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(context.Edit(), cancellationToken: source.Token);

            //Assert
            result.ShouldHaveValidationErrorFor(command => command.ImageName).Only();
            await context.Content.Received(1).IsImageAsync(context.Image, source.Token);
        }

        [Fact]
        public async Task Validate_WhenMultipleInputsAreInvalid_ReportsAllAffectedProperties()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var validator = new EditBookCommandValidator(context.Content);
            var input = new BookCommandInput
                { Title = " ", Description = "", Slug = "---", AuthorIds = Array.Empty<long>(), Specifications = null };

            //Acct
            var result = await validator.TestValidateAsync(input.Edit(context.Image));

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[]
                { "Title", "Description", "Slug", "AuthorIds", "Specifications" });
        }

        [Fact]
        public async Task Validate_WhenNoReplacementImageIsProvided_DoesNotValidateFileContent()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var validator = new EditBookCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(context.Edit(false));

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }
    }
}