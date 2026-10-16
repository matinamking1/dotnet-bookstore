using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Sales.Orders.IncreaseCountItem
{
    public class IncreaseCountItemOrderCommandValidator : AbstractValidator<IncreaseCountItemOrderCommand>
    {
        public IncreaseCountItemOrderCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.ItemId).GreaterThan(0);

            RuleFor(x => x.Count)
                .NotEmpty()
                .NotNull()
                .GreaterThanOrEqualTo(1)
                .WithMessage(ValidationMessages.MinimumValue("تعداد", 1));
        }
    }
}