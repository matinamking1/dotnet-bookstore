using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.States.Create
{
    public class CreateStateCommandValidator : AbstractValidator<CreateStateCommand>
    {
        public CreateStateCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("نام استان"));
        }
    }
}