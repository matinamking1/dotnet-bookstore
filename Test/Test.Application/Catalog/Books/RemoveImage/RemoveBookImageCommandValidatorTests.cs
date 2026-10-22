using Common.Application.Files;
using FluentValidation.TestHelper;
using NSubstitute;
using Shop.Application.Catalog.Books.RemoveImage;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.RemoveImage
{
    public class RemoveBookImageCommandValidatorTests
    {
        public static IEnumerable<object[]> InvalidCommands()
        {
            var image = Substitute.For<IUploadedFile>();
            yield return new object[] { new RemoveBookImageCommand(0, 7), "BookId" };
            yield return new object[] { new RemoveBookImageCommand(-1, 7), "BookId" };
            yield return new object[] { new RemoveBookImageCommand(42, 0), "BookImageId" };
            yield return new object[] { new RemoveBookImageCommand(42, -1), "BookImageId" };
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenInputIsInvalid_ReportsAffectedProperty(RemoveBookImageCommand command,
            string property)
        {
            //Arrange
            var context = new BookCommandTestContext();
            var validator = new RemoveBookImageCommandValidator();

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
            var validator = new RemoveBookImageCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(new RemoveBookImageCommand(42, 7));

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Validate_WhenIdsAreMaximumPositiveValues_HasNoErrors()
        {
            //Arrange
            var validator = new RemoveBookImageCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(new RemoveBookImageCommand(long.MaxValue, long.MaxValue));

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}