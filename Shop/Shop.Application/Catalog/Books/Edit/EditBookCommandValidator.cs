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
            RuleFor(x => x.Title).Must(title => title == null || title.Trim().Length <= 200)
                .WithMessage("عنوان نباید بیش از ۲۰۰ نویسه باشد");
            RuleFor(x => x.Description).Must(description => description == null || description.Trim().Length <= 20000)
                .WithMessage("توضیحات نباید بیش از ۲۰۰۰۰ نویسه باشد");
            RuleFor(x => x.CategoryId).GreaterThan(0);
            RuleFor(x => x.SubCategoryId).GreaterThan(0).NotEqual(x => x.CategoryId);
            RuleFor(x => x.SecondarySubCategoryId).GreaterThan(0)
                .NotEqual(x => x.CategoryId).NotEqual(x => x.SubCategoryId);
            RuleFor(x => x.Slug).ValidSlug();
            RuleFor(x => x.SeoData).NotNull();
            RuleFor(x => x.Specifications).NotNull().Must(x => x == null || x.All(pair =>
                !string.IsNullOrWhiteSpace(pair.Key) && pair.Key.Trim().Length <= 50 &&
                !string.IsNullOrWhiteSpace(pair.Value) && pair.Value.Trim().Length <= 100));
            RuleFor(x => x.Specifications).Must(specifications => specifications == null ||
                specifications.Keys.Select(key => key.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == specifications.Count)
                .WithMessage("کلید مشخصات کتاب نباید تکراری باشد");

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