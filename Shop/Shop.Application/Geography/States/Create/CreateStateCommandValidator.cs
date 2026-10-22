using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Geography.States.Create
{
    public class CreateStateCommandValidator : AbstractValidator<CreateStateCommand>
    {
        public CreateStateCommandValidator()
        {
            RuleFor(x => x.Name).Must(name => name == null || name.Trim().Length <= 100)
                .WithMessage("حداکثر طول نام استان ۱۰۰ نویسه است");

            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("نام استان"));
        }
    }
}