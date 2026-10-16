using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Content.Banners.Edit
{
    public class EditBannerCommandValidator : AbstractValidator<EditBannerCommand>
    {
        public EditBannerCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.BannerId).GreaterThan(0);
            RuleFor(x => x.BannerPosition).IsInEnum();

            RuleFor(x => x.Link)
                .MaximumLength(500)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("لینک"));

            RuleFor(x => x.ImageName)
                .ValidImageFile(fileContentValidator);
        }
    }
}