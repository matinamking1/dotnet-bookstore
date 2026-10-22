using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Catalog.Categories.Edit;
using Test.Application.Catalog.Categories.Support;

namespace Test.Application.Catalog.Categories.Edit
{
    public class EditCategoryCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => CategoryCommandInput.ValidInputs()
            .Select(input => new object[] { input.Edit() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in CategoryCommandInput.InvalidInputs())
                yield return new object[] { input.Edit(), property };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new CategoryCommandInput { Id = id }.Edit(), "Id" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(EditCategoryCommand command)
        {
            //Arrange
            var validator = new EditCategoryCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(EditCategoryCommand command,
            string property)
        {
            //Arrange
            var validator = new EditCategoryCommandValidator();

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
            var validator = new EditCategoryCommandValidator();
            var command = new CategoryCommandInput { Title = " ", Slug = "---", Seo = null }.Edit();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "Title", "Slug", "SeoData" });
        }

        [Fact]
        public async Task Validate_WhenSlugCanBeNormalized_DoesNotMutateInput()
        {
            //Arrange
            var validator = new EditCategoryCommandValidator();
            var command = new CategoryCommandInput { Title = "  Title  ", Slug = "  Category/Books  " }.Edit();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Title.Should().Be("  Title  ");
            command.Slug.Should().Be("  Category/Books  ");
        }

        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public async Task Validate_WhenIdIsPositive_HasNoErrors(long id)
        {
            //Arrange
            var validator = new EditCategoryCommandValidator();
            var command = new CategoryCommandInput { Id = id }.Edit();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}