using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.SiteEntities.Banner.Edit
{
    public class EditBannerCommandValidator : AbstractValidator<EditBannerCommand>
    {
        public EditBannerCommandValidator()
        {
            RuleFor(x => x.Link)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("لینک"));

            RuleFor(x => x.ImageName)
                .JustImageFile();
        }
    }
}