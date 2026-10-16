using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Content.Sliders.Create
{
    public class CreateSliderCommandValidator : AbstractValidator<CreateSliderCommand>
    {
        public CreateSliderCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.Title).MaximumLength(120);

            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));

            RuleFor(x => x.Link)
                .MaximumLength(500)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("لینک"));

            RuleFor(x => x.ImageName)
                .NotNull()
                .ValidImageFile(fileContentValidator);
        }
    }
}