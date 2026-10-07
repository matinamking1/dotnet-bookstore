using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Orders.AddItem
{
    public class AddItemOrderCommandValidator : AbstractValidator<AddItemOrderCommand>
    {
        public AddItemOrderCommandValidator()
        {
            RuleFor(x => x.Count)
                .NotEmpty()
                .NotNull()
                .GreaterThanOrEqualTo(1)
                .WithMessage(ValidationMessages.minLength("تعداد", 1));
        }
    }
}