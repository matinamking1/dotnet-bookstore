using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Content.Sliders.Edit
{
    public class EditSliderCommandValidator : AbstractValidator<EditSliderCommand>
    {
        public EditSliderCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.SliderId).GreaterThan(0);
            RuleFor(x => x.Title).Must(title => title == null || title.Trim().Length <= 120)
                .WithMessage(ValidationMessages.MaximumLength("عنوان", 120));

            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));

            RuleFor(x => x.Link)
                .Must(link => link == null || link.Trim().Length <= 500)
                .WithMessage(ValidationMessages.MaximumLength("لینک", 500))
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("لینک"));

            RuleFor(x => x.ImageName)
                .ValidImageFile(fileContentValidator);
        }
    }
}