using Common.Domain.Exceptions;
using FluentAssertions;
using FluentValidation;
using FluentValidation.TestHelper;
using Shop.Application.Shared.Validation;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Shared.Validation
{
    public class SlugValidationExtensionsTests
    {
        public static IEnumerable<object[]> ValidValues()
        {
            foreach (var value in new[]
                     {
                         "a", "Book Title", "کتاب فارسی", "book/edition", "Book.Title", "A---B",
                         "  book  ", "café", "cafe\u0301", "کتاب\u200cنو", "123", new string('a', 200),
                         "  " + new string('a', 200) + "  "
                     })
                yield return new object[] { value };
        }

        public static IEnumerable<object?[]> InvalidValues()
        {
            foreach (var value in new[]
                     {
                         null, "", " ", "\t", "book\nname", "book\0name", "book\rname",
                         new string('a', 201), " " + new string('a', 201) + " ", "---", "...", "///", "😀"
                     })
                yield return new object?[] { value };
        }

        [Theory]
        [MemberData(nameof(ValidValues))]
        public void Validate_WhenDomainAcceptsSlug_AcceptsWithoutNormalizingInput(string value)
        {
            //Arrange
            var input = new SlugInput(value);
            var validator = new InlineValidator<SlugInput>();
            validator.RuleFor(item => item.Slug).ValidSlug();

            //Acct
            var result = validator.TestValidate(input);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            input.Slug.Should().Be(value);
        }

        [Theory]
        [MemberData(nameof(InvalidValues))]
        public void Validate_WhenDomainRejectsSlug_ReportsErrorOnProperty(string? value)
        {
            //Arrange
            var input = new SlugInput(value);
            var validator = new InlineValidator<SlugInput>();
            validator.RuleFor(item => item.Slug).ValidSlug();
            var domainError = Record.Exception(() => new Slug(value));

            //Acct
            var result = validator.TestValidate(input);

            //Assert
            domainError.Should().BeAssignableTo<InvalidDomainException>();
            result.ShouldHaveValidationErrorFor(item => item.Slug);
            var failure = result.Errors.Should().ContainSingle().Which;
            failure.PropertyName.Should().Be(nameof(SlugInput.Slug));
            failure.ErrorMessage.Should().Be(domainError?.Message);
            input.Slug.Should().Be(value);
        }

        [Fact]
        public async Task ValidateAsync_WhenNestedSlugInvalid_PreservesPropertyPath()
        {
            //Arrange
            var validator = new InlineValidator<NestedInput>();
            validator.RuleFor(item => item.Child.Slug).ValidSlug();
            var input = new NestedInput(new SlugInput("---"));

            //Acct
            var result = await validator.ValidateAsync(input);

            //Assert
            result.Errors.Should().ContainSingle().Which.PropertyName.Should().Be("Child.Slug");
        }

        [Fact]
        public void Validate_WhenUnexpectedNormalizationErrorOccurs_DoesNotHideItAsValidationFailure()
        {
            //Arrange
            var validator = new InlineValidator<SlugInput>();
            validator.RuleFor(item => item.Slug).ValidSlug();
            var input = new SlugInput("\ud800");

            //Acct
            Action action = () => validator.Validate(input);

            //Assert
            action.Should().Throw<ArgumentException>();
        }

        private sealed record SlugInput(string? Slug);

        private sealed record NestedInput(SlugInput Child);
    }
}