using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Cities.Edit
{
    public class EditCityCommandValidator : AbstractValidator<EditCityCommand>
    {
        public EditCityCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("نام استان"));
        }
    }
}