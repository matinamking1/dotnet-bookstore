using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Sales.Orders.AddItem
{
    public class AddOrderItemCommandValidator : AbstractValidator<AddOrderItemCommand>
    {
        public AddOrderItemCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.ListingId).GreaterThan(0);

            RuleFor(x => x.Count)
                .NotEmpty()
                .NotNull()
                .GreaterThanOrEqualTo(1)
                .WithMessage(ValidationMessages.MinimumValue("تعداد", 1));
        }
    }
}