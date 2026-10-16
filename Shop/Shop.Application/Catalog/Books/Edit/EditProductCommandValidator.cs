using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Books.Edit
{
    public class EditProductCommandValidator : AbstractValidator<EditProductCommand>
    {
        public EditProductCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.Authors).NotNull().NotEmpty();
            RuleForEach(x => x.Authors).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Title).MaximumLength(200);
            RuleFor(x => x.Description).MaximumLength(20000);
            RuleFor(x => x.CategoryId).GreaterThan(0);
            RuleFor(x => x.SubCategoryId).GreaterThan(0);
            RuleFor(x => x.SecondarySubCategoryId).GreaterThan(0);
            RuleFor(x => x.Slug).MaximumLength(200);
            RuleFor(x => x.SeoData).NotNull();
            RuleFor(x => x.BookSpecification).NotNull().Must(x => x == null || x.All(pair => !string.IsNullOrWhiteSpace(pair.Key) && pair.Key.Length <= 50 && !string.IsNullOrWhiteSpace(pair.Value) && pair.Value.Length <= 100));

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("توضیحات"));

            RuleFor(x => x.ImageName)
                .ValidImageFile(fileContentValidator);

            RuleFor(x => x.Slug)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("Slug"));
        }
    }
}