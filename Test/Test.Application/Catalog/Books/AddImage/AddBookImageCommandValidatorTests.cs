using Common.Application.Files;
using FluentValidation.TestHelper;
using NSubstitute;
using Shop.Application.Catalog.Books.AddImage;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.AddImage
{
    public class AddBookImageCommandValidatorTests
    {
        public static IEnumerable<object[]> InvalidCommands()
        {
            var image = Substitute.For<IUploadedFile>();
            yield return new object[] { new AddBookImageCommand(0, image, 0), "BookId" };
            yield return new object[] { new AddBookImageCommand(-1, image, 0), "BookId" };
            yield return new object[] { new AddBookImageCommand(42, image, -1), "Sequence" };
            yield return new object[] { new AddBookImageCommand(42, image, int.MinValue), "Sequence" };
            yield return new object[] { new AddBookImageCommand(42, null, 0), "ImageName" };
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenInputIsInvalid_ReportsAffectedProperty(AddBookImageCommand command,
            string property)
        {
            //Arrange
            var context = new BookCommandTestContext();
            var validator = new AddBookImageCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
        }

        [Fact]
        public async Task Validate_WhenCommandIsValid_HasNoErrors()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var validator = new AddBookImageCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(new AddBookImageCommand(42, context.Image, 0));

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Validate_WhenImageContentIsInvalid_ReportsImageError()
        {
            //Arrange
            var context = new BookCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Content.IsImageAsync(context.Image, source.Token).Returns(false);
            var validator = new AddBookImageCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(new AddBookImageCommand(42, context.Image, 0),
                cancellationToken: source.Token);

            //Assert
            result.ShouldHaveValidationErrorFor(command => command.ImageName).Only();
            await context.Content.Received(1).IsImageAsync(context.Image, source.Token);
        }

        [Fact]
        public async Task Validate_WhenSequenceIsMaximumInteger_HasNoErrors()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var validator = new AddBookImageCommandValidator(context.Content);

            //Acct
            var result =
                await validator.TestValidateAsync(new AddBookImageCommand(long.MaxValue, context.Image, int.MaxValue));

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}