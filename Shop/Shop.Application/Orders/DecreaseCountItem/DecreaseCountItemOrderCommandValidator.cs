using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Orders.DecreaseCountItem
{
    public class DecreaseCountItemOrderCommandValidator : AbstractValidator<DecreaseCountItemOrderCommand>
    {
        public DecreaseCountItemOrderCommandValidator()
        {
            RuleFor(x => x.Count)
                .NotEmpty()
                .NotNull()
                .GreaterThanOrEqualTo(1)
                .WithMessage(ValidationMessages.minLength("تعداد", 1));
        }
    }
}