using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.SiteEntities.Slider.Edit
{
    public class EditSliderCommandValidator : AbstractValidator<EditSliderCommand>
    {
        public EditSliderCommandValidator()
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
                .JustImageFile();
        }
    }
}