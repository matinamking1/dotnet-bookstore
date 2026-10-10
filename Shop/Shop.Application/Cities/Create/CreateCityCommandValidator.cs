using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Cities.Create;

public class CreateCityCommandValidator : AbstractValidator<CreateCityCommand>
{
    public CreateCityCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .NotNull()
            .WithMessage(ValidationMessages.required("نام استان"));
    }
}