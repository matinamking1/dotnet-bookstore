using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Catalog.Categories.Create;
using Test.Application.Catalog.Categories.Support;

namespace Test.Application.Catalog.Categories.Create
{
    public class CreateCategoryCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => CategoryCommandInput.ValidInputs()
            .Select(input => new object[] { input.Create() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in CategoryCommandInput.InvalidInputs())
                yield return new object[] { input.Create(), property };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(CreateCategoryCommand command)
        {
            //Arrange
            var validator = new CreateCategoryCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(CreateCategoryCommand command,
            string property)
        {
            //Arrange
            var validator = new CreateCategoryCommandValidator();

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
            var validator = new CreateCategoryCommandValidator();
            var command = new CategoryCommandInput { Title = " ", Slug = "---", Seo = null }.Create();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "Title", "Slug", "SeoData" });
        }

        [Fact]
        public async Task Validate_WhenSlugCanBeNormalized_DoesNotMutateInput()
        {
            //Arrange
            var validator = new CreateCategoryCommandValidator();
            var command = new CategoryCommandInput { Title = "  Title  ", Slug = "  Category/Books  " }.Create();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Title.Should().Be("  Title  ");
            command.Slug.Should().Be("  Category/Books  ");
        }
    }
}