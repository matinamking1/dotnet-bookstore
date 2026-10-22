using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Geography.States.Edit
{
    public class EditStateCommandValidator : AbstractValidator<EditStateCommand>
    {
        public EditStateCommandValidator()
        {
            RuleFor(x => x.StateId).GreaterThan(0);
            RuleFor(x => x.Name).Must(name => name == null || name.Trim().Length <= 100)
                .WithMessage("حداکثر طول نام استان ۱۰۰ نویسه است");

            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("نام استان"));
        }
    }
}