using Common.Domain.Exceptions;
using FluentValidation;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Application.Shared.Validation
{
    public static class SlugValidationExtensions
    {
        public static IRuleBuilderOptionsConditions<T, string?> ValidSlug<T>(this IRuleBuilder<T, string?> rule)
        {
            return rule.Custom((value, context) =>
            {
                try
                {
                    _ = new Slug(value);
                }
                catch (InvalidDomainException error)
                {
                    context.AddFailure(error.Message);
                }
            });
        }
    }
}
