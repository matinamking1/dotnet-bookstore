using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Geography.States.Edit
{
    public class EditStateCommandValidator : AbstractValidator<EditStateCommand>
    {
        public EditStateCommandValidator()
        {
            RuleFor(x => x.StateId).GreaterThan(0);
            RuleFor(x => x.Name).MaximumLength(100);

            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("نام استان"));
        }
    }
}