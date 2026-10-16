using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Sales.Orders.AddItem
{
    public class AddItemOrderCommandValidator : AbstractValidator<AddItemOrderCommand>
    {
        public AddItemOrderCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.InventoryId).GreaterThan(0);

            RuleFor(x => x.Count)
                .NotEmpty()
                .NotNull()
                .GreaterThanOrEqualTo(1)
                .WithMessage(ValidationMessages.MinimumValue("تعداد", 1));
        }
    }
}