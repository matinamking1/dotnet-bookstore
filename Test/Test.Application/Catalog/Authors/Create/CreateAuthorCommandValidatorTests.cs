using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Catalog.Authors.Create;

namespace Test.Application.Catalog.Authors.Create
{
    public class CreateAuthorCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new CreateAuthorCommand("Author", "author", null) };
            yield return new object[] { new CreateAuthorCommand("نویسنده", "نام نویسنده", "زندگینامه نویسنده") };
            yield return new object[] { new CreateAuthorCommand("A", "a", "B") };
            yield return new object[]
                { new CreateAuthorCommand(new string('a', 200), new string('s', 200), new string('b', 20000)) };
            yield return new object[]
            {
                new CreateAuthorCommand("  " + new string('a', 200) + "  ", "  " + new string('s', 200) + "  ",
                    "  " + new string('b', 20000) + "  ")
            };
            yield return new object[] { new CreateAuthorCommand("Author", "Author/Book.Title", null) };
            yield return new object[] { new CreateAuthorCommand("Author", "علی‌اکبر", null) };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var name in new string?[]
                         { null, "", " ", "\t\r\n", new string('a', 201), "  " + new string('a', 201) + "  " })
                yield return new object[]
                    { new CreateAuthorCommand(name!, "author", null), nameof(CreateAuthorCommand.Name) };
            foreach (var slug in new string?[]
                     {
                         null, "", " ", "---", ".../!!!", "author\nname", "author\0name", new string('s', 201),
                         "  " + new string('s', 201) + "  "
                     })
                yield return new object[]
                    { new CreateAuthorCommand("Author", slug!, null), nameof(CreateAuthorCommand.Slug) };
            foreach (var biography in new[]
                         { "", " ", "\t\r\n", new string('b', 20001), "  " + new string('b', 20001) + "  " })
                yield return new object[]
                    { new CreateAuthorCommand("Author", "author", biography), nameof(CreateAuthorCommand.Biography) };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoValidationErrors(CreateAuthorCommand command)
        {
            //Arrange
            var validator = new CreateAuthorCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(CreateAuthorCommand command,
            string property)
        {
            //Arrange
            var validator = new CreateAuthorCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
            result.Errors.Should().OnlyContain(error => !string.IsNullOrWhiteSpace(error.ErrorMessage));
        }

        [Fact]
        public async Task Validate_WhenMultiplePropertiesAreInvalid_ReportsAllProperties()
        {
            //Arrange
            var validator = new CreateAuthorCommandValidator();
            var command = new CreateAuthorCommand(" ", "---", "");

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().BeEquivalentTo(
                nameof(command.Name), nameof(command.Slug), nameof(command.Biography));
        }

        [Fact]
        public async Task Validate_WhenSlugCanBeNormalized_DoesNotMutateTheCommand()
        {
            //Arrange
            var validator = new CreateAuthorCommandValidator();
            var command = new CreateAuthorCommand("  Author  ", "  Author/Name  ", "  Biography  ");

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