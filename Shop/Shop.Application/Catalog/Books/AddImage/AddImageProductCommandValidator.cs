using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Books.AddImage
{
    public class AddImageProductCommandValidator : AbstractValidator<AddImageProductCommand>
    {
        public AddImageProductCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.BookId).GreaterThan(0);

            RuleFor(x => x.ImageName)
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عکس"))
                .ValidImageFile(fileContentValidator);

            RuleFor(x => x.Sequence)
                .GreaterThanOrEqualTo(0)
                .WithMessage("باید بزرگتر از 0 باشد");
        }
    }
}