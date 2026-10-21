using Shop.Application.Shared.Validation;
using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Books.Edit
{
    public class EditBookCommandValidator : AbstractValidator<EditBookCommand>
    {
        public EditBookCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.AuthorIds).NotNull().NotEmpty();
            RuleForEach(x => x.AuthorIds).GreaterThan(0);
            RuleFor(x => x.AuthorIds).Must(ids => ids == null || ids.Distinct().Count() == ids.Count);
            RuleFor(x => x.Title).MaximumLength(200);
            RuleFor(x => x.Description).MaximumLength(20000);
            RuleFor(x => x.CategoryId).GreaterThan(0);
            RuleFor(x => x.SubCategoryId).GreaterThan(0);
            RuleFor(x => x.SecondarySubCategoryId).GreaterThan(0);
            RuleFor(x => x.Slug).ValidSlug();
            RuleFor(x => x.SeoData).NotNull();
            RuleFor(x => x.Specifications).NotNull().Must(x => x == null || x.All(pair =>
                !string.IsNullOrWhiteSpace(pair.Key) && pair.Key.Length <= 50 &&
                !string.IsNullOrWhiteSpace(pair.Value) && pair.Value.Length <= 100));

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("توضیحات"));

            RuleFor(x => x.ImageName)
                .ValidImageFile(fileContentValidator);
        }
    }
}