using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.States.Edit
{
    public class EditStateCommandValidator : AbstractValidator<EditStateCommand>
    {
        public EditStateCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("نام استان"));
        }
    }
}