using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Orders.ChangeCountItem
{
    public class ChangeCountItemCommandValidator : AbstractValidator<ChangeCountItemCommand>
    {
        public ChangeCountItemCommandValidator()
        {
            RuleFor(x => x.Count)
                .NotNull()
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage(ValidationMessages.minLength("باید بزگتر از ", 0));
        }
    }
}