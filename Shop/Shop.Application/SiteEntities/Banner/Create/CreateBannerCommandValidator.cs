using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.SiteEntities.Banner.Create
{
    public class CreateBannerCommandValidator : AbstractValidator<CreateBannerCommand>
    {
        public CreateBannerCommandValidator()
        {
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