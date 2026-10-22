using Common.Domain.Exceptions;
using FluentValidation;
using Shop.Domain.Catalog.Editions;

namespace Shop.Application.Catalog.Editions.Validation
{
    public static class IsbnValidationExtensions
    {
        public static IRuleBuilderOptionsConditions<T, string?> ValidIsbn<T>(this IRuleBuilder<T, string?> rule)
        {
            return rule.Custom((value, context) =>
            {
                try
                {
                    _ = BookEdition.NormalizeIsbn(value);
                }
                catch (InvalidDomainException error)
                {
                    context.AddFailure(error.Message);
                }
            });
        }
    }
}
