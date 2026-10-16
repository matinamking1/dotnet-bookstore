using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Geography.Cities.Edit
{
    public class EditCityCommandValidator : AbstractValidator<EditCityCommand>
    {
        public EditCityCommandValidator()
        {
            RuleFor(x => x.CityId).GreaterThan(0);
            RuleFor(x => x.Name).MaximumLength(100);
            RuleFor(x => x.StateId).GreaterThan(0);

            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("نام استان"));
        }
    }
}