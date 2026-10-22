using Common.Domain;
using Common.Domain.Exceptions;
using FluentValidation;
using Shop.Domain.Shared;

namespace Shop.Application.Customers.Users.Validation
{
    public static class UserValidationExtensions
    {
        public static IRuleBuilderOptions<T, string?> ValidUserEmail<T>(this IRuleBuilder<T, string?> rule) =>
            rule.Must(value => value != null && value.Trim().Length <= 256 && value.Trim().ToLowerInvariant().IsValidEmail())
                .WithMessage("ایمیل نامعتبر است");

        public static IRuleBuilderOptionsConditions<T, string?> ValidUserPhone<T>(this IRuleBuilder<T, string?> rule) =>
            rule.Custom((value, context) =>
            {
                if (value == null)
                {
                    context.AddFailure("شماره موبایل نامعتبر است");
                    return;
                }
                try { _ = DomainGuard.Phone(value); }
                catch (InvalidDomainException error) { context.AddFailure(error.Message); }
            });
    }
}
