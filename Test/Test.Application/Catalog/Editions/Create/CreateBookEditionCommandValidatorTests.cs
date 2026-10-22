using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Catalog.Editions.Create;
using Test.Application.Catalog.Editions.Support;

namespace Test.Application.Catalog.Editions.Create
{
    public class CreateBookEditionCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => EditionCommandInput.ValidInputs()
            .Select(input => new object[] { input.Create() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in EditionCommandInput.InvalidInputs())
                yield return new object[] { input.Create(), property };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new EditionCommandInput { BookId = id }.Create(), "BookId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(CreateBookEditionCommand command)
        {
            //Arrange
            var validator = new CreateBookEditionCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(CreateBookEditionCommand command,
            string property)
        {
            //Arrange
            var validator = new CreateBookEditionCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
            result.Errors.Should().OnlyContain(error => !string.IsNullOrWhiteSpace(error.ErrorMessage));
        }

        [Fact]
        public async Task Validate_WhenMultiplePropertiesAreInvalid_ReportsAllErrors()
        {
            //Arrange
            var validator = new CreateBookEditionCommandValidator();
            var command = new EditionCommandInput
            {
                BookId = 0, Publisher = "", Language = " ", Translator = "", Isbn = "invalid", PublicationYear = 0,
                EditionNumber = 0, PageCount = 0, Format = (Shop.Domain.Catalog.Editions.Enums.BookFormat)(-1)
            }.Create();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().BeEquivalentTo(
                "BookId", "Publisher", "Language", "Translator", "Isbn", "PublicationYear", "EditionNumber",
                "PageCount", "Format");
        }

        [Fact]
        public async Task Validate_WhenIsbnCanBeNormalized_DoesNotMutateCommand()
        {
            //Arrange
            var validator = new CreateBookEditionCommandValidator();
            var command = new EditionCommandInput
                { Isbn = " 0-8044-2957-x ", Publisher = " Publisher ", Translator = null }.Create();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Isbn.Should().Be(" 0-8044-2957-x ");
            command.Publisher.Should().Be(" Publisher ");
            command.Translator.Should().BeNull();
        }

        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public async Task Validate_WhenIdIsPositive_HasNoErrors(long id)
        {
            //Arrange
            var validator = new CreateBookEditionCommandValidator();
            var command = new EditionCommandInput { BookId = id }.Create();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}