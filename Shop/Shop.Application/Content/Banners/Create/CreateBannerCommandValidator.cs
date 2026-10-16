using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Content.Banners.Create
{
    public class CreateBannerCommandValidator : AbstractValidator<CreateBannerCommand>
    {
        public CreateBannerCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.BannerPosition).IsInEnum();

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