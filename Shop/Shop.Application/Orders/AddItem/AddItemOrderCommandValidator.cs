using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Orders.AddItem
{
    public class AddItemOrderCommandValidator : AbstractValidator<AddItemOrderCommand>
    {
        public AddItemOrderCommandValidator()
        {
            RuleFor(x => x.OrderItem)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("ایتم"));
        }
    }
}