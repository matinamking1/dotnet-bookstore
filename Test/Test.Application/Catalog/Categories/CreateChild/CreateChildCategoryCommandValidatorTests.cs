using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Catalog.Categories.CreateChild;
using Test.Application.Catalog.Categories.Support;

namespace Test.Application.Catalog.Categories.CreateChild
{
    public class CreateChildCategoryCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => CategoryCommandInput.ValidInputs()
            .Select(input => new object[] { input.CreateChild() });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in CategoryCommandInput.InvalidInputs())
                yield return new object[] { input.CreateChild(), property };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new CategoryCommandInput { Id = id }.CreateChild(), "Id" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(CreateChildCategoryCommand command)
        {
            //Arrange
            var validator = new CreateChildCategoryCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(CreateChildCategoryCommand command,
            string property)
        {
            //Arrange
            var validator = new CreateChildCategoryCommandValidator();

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
            var validator = new CreateChildCategoryCommandValidator();
            var command = new CategoryCommandInput { Title = " ", Slug = "---", Seo = null }.CreateChild();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "Title", "Slug", "SeoData" });
        }

        [Fact]
        public async Task Validate_WhenSlugCanBeNormalized_DoesNotMutateInput()
        {
            //Arrange
            var validator = new CreateChildCategoryCommandValidator();
            var command = new CategoryCommandInput { Title = "  Title  ", Slug = "  Category/Books  " }.CreateChild();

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
            var validator = new CreateChildCategoryCommandValidator();
            var command = new CategoryCommandInput { Id = id }.CreateChild();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}