using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Orders.IncreaseCountItem
{
    public class IncreaseCountItemOrderCommandValidator : AbstractValidator<IncreaseCountItemOrderCommand>
    {
        public IncreaseCountItemOrderCommandValidator()
        {
            RuleFor(x => x.Count)
                .NotEmpty()
                .NotNull()
                .GreaterThanOrEqualTo(1)
                .WithMessage(ValidationMessages.minLength("تعداد", 1));
        }
    }
}