using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.SiteEntities.Slider.Create
{
    public class CreateSliderCommandValidator : AbstractValidator<CreateSliderCommand>
    {
        public CreateSliderCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("عنوان"));

            RuleFor(x => x.Link)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("لینک"));

            RuleFor(x => x.ImageName)
                .NotNull()
                .JustImageFile();
        }
    }
}