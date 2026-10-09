using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Products.AddImage
{
    public class AddImageProductCommandValidator : AbstractValidator<AddImageProductCommand>
    {
        public AddImageProductCommandValidator()
        {
            RuleFor(x => x.ImageName)
                .NotNull()
                .WithMessage(ValidationMessages.required("عکس"))
                .JustImageFile();

            RuleFor(x => x.Sequence)
                .GreaterThanOrEqualTo(0)
                .WithMessage("باید بزرگتر از 0 باشد");
        }
    }
}