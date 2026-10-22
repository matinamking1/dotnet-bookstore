using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Books.AddImage
{
    public class AddBookImageCommandValidator : AbstractValidator<AddBookImageCommand>
    {
        public AddBookImageCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.BookId).GreaterThan(0);

            RuleFor(x => x.ImageName)
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عکس"))
                .ValidImageFile(fileContentValidator);

            RuleFor(x => x.Sequence)
                .GreaterThanOrEqualTo(0)
                .WithMessage("ترتیب تصویر باید صفر یا بیشتر باشد");
        }
    }
}