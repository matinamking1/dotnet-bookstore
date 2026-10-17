using FluentValidation;
using Shop.Application.Shared.Validation;

namespace Test.Application.Common
{
    public class SlugValidationTests
    {
        private sealed record Input(string? Slug);

        [Theory]
        [InlineData(null, false)]
        [InlineData("", false)]
        [InlineData("   ", false)]
        [InlineData("!!!", false)]
        [InlineData("book\nname", false)]
        [InlineData(" Book Title! ", true)]
        [InlineData("کتاب فارسی", true)]
        public void Application_validation_uses_the_domain_slug_rules(string? value, bool expected)
        {
            var validator = new InlineValidator<Input>();
            validator.RuleFor(x => x.Slug).ValidSlug();
            var result = validator.Validate(new Input(value));
            Assert.Equal(expected, result.IsValid);
            if (!expected) Assert.Equal("Slug", Assert.Single(result.Errors).PropertyName);
        }

        [Fact]
        public void Application_validation_reports_the_domain_length_limit()
        {
            var validator = new InlineValidator<Input>();
            validator.RuleFor(x => x.Slug).ValidSlug();
            Assert.True(validator.Validate(new Input(new string('s', 200))).IsValid);
            Assert.False(validator.Validate(new Input(new string('s', 201))).IsValid);
        }
    }
}
