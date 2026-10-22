using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Catalog.Authors.Edit;

namespace Test.Application.Catalog.Authors.Edit
{
    public class EditAuthorCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new EditAuthorCommand(42, "Author", "author", null) };
            yield return new object[] { new EditAuthorCommand(42, "نویسنده", "نام نویسنده", "زندگینامه نویسنده") };
            yield return new object[] { new EditAuthorCommand(42, "A", "a", "B") };
            yield return new object[]
                { new EditAuthorCommand(42, new string('a', 200), new string('s', 200), new string('b', 20000)) };
            yield return new object[]
            {
                new EditAuthorCommand(42, "  " + new string('a', 200) + "  ", "  " + new string('s', 200) + "  ",
                    "  " + new string('b', 20000) + "  ")
            };
            yield return new object[] { new EditAuthorCommand(42, "Author", "Author/Book.Title", null) };
            yield return new object[] { new EditAuthorCommand(42, "Author", "علی‌اکبر", null) };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[]
                    { new EditAuthorCommand(id, "Author", "author", null), nameof(EditAuthorCommand.AuthorId) };
            foreach (var name in new string?[]
                         { null, "", " ", "\t\r\n", new string('a', 201), "  " + new string('a', 201) + "  " })
                yield return new object[]
                    { new EditAuthorCommand(42, name!, "author", null), nameof(EditAuthorCommand.Name) };
            foreach (var slug in new string?[]
                     {
                         null, "", " ", "---", ".../!!!", "author\nname", "author\0name", new string('s', 201),
                         "  " + new string('s', 201) + "  "
                     })
                yield return new object[]
                    { new EditAuthorCommand(42, "Author", slug!, null), nameof(EditAuthorCommand.Slug) };
            foreach (var biography in new[]
                         { "", " ", "\t\r\n", new string('b', 20001), "  " + new string('b', 20001) + "  " })
                yield return new object[]
                    { new EditAuthorCommand(42, "Author", "author", biography), nameof(EditAuthorCommand.Biography) };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoValidationErrors(EditAuthorCommand command)
        {
            //Arrange
            var validator = new EditAuthorCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(EditAuthorCommand command,
            string property)
        {
            //Arrange
            var validator = new EditAuthorCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
            result.Errors.Should().OnlyContain(error => !string.IsNullOrWhiteSpace(error.ErrorMessage));
        }

        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public async Task Validate_WhenAuthorIdIsPositive_HasNoValidationErrors(long authorId)
        {
            //Arrange
            var validator = new EditAuthorCommandValidator();
            var command = new EditAuthorCommand(authorId, "Author", "author", null);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Validate_WhenMultiplePropertiesAreInvalid_ReportsAllProperties()
        {
            //Arrange
            var validator = new EditAuthorCommandValidator();
            var command = new EditAuthorCommand(0, " ", "---", "");

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().BeEquivalentTo(
                nameof(command.AuthorId), nameof(command.Name), nameof(command.Slug), nameof(command.Biography));
        }

        [Fact]
        public async Task Validate_WhenSlugCanBeNormalized_DoesNotMutateTheCommand()
        {
            //Arrange
            var validator = new EditAuthorCommandValidator();
            var command = new EditAuthorCommand(42, "  Author  ", "  Author/Name  ", "  Biography  ");

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Name.Should().Be("  Author  ");
            command.Slug.Should().Be("  Author/Name  ");
            command.Biography.Should().Be("  Biography  ");
        }
    }
}