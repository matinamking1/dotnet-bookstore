using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Geography.States.Create
{
    public class CreateStateCommandValidator : AbstractValidator<CreateStateCommand>
    {
        public CreateStateCommandValidator()
        {
            RuleFor(x => x.Name).MaximumLength(100);

            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("نام استان"));
        }
    }
}