using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentValidation;
using Shop.Domain.Shared;

namespace Shop.Application.Sales.Orders.Checkout
{
    public class CheckoutOrderCommandValidator : AbstractValidator<CheckoutOrderCommand>
    {
        public CheckoutOrderCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.OrderId).GreaterThan(0);
            RuleFor(x => x.CityId).GreaterThan(0);
            RuleFor(x => x.PostalAddress).NotEmpty()
                .Must(value => value == null || value.Trim().Length <= 500)
                .WithMessage("حداکثر طول آدرس ۵۰۰ نویسه است");
            RuleFor(x => x.Name).NotEmpty()
                .Must(value => value == null || value.Trim().Length is >= 2 and <= 50)
                .WithMessage("نام باید بین ۲ تا ۵۰ نویسه باشد");
            RuleFor(x => x.Family).NotEmpty()
                .Must(value => value == null || value.Trim().Length is >= 2 and <= 50)
                .WithMessage("نام خانوادگی باید بین ۲ تا ۵۰ نویسه باشد");
            RuleFor(x => x.PostalCode).NotEmpty()
                .Must(value => value != null && value.Length == 10 && value.All(char.IsAsciiDigit))
                .WithMessage("کد پستی باید دقیقاً ۱۰ رقم باشد");
            RuleFor(x => x.PhoneNumber).NotEmpty().Custom((value, context) =>
            {
                if (value == null) return;
                try { _ = DomainGuard.Phone(value); }
                catch (InvalidDomainException error) { context.AddFailure(error.Message); }
            });
            RuleFor(x => x.NationalCode).NotEmpty().ValidNationalId();
        }
    }
}
