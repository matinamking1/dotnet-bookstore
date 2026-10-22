using Shop.Application.Shared.Validation;
using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Categories.CreateChild
{
    public class CreateChildCategoryCommandValidator : AbstractValidator<CreateChildCategoryCommand>
    {
        public CreateChildCategoryCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Title).Must(title => title == null || title.Trim().Length <= 200)
                .WithMessage("عنوان دسته‌بندی نباید بیش از ۲۰۰ نویسه باشد");
            RuleFor(x => x.SeoData).NotNull()
                .Must(seo => seo == null || (!string.IsNullOrWhiteSpace(seo.Canonical) && seo.Canonical.Trim().Length <= 500))
                .WithMessage("SEO دسته‌بندی باید Canonical معتبر با حداکثر ۵۰۰ نویسه داشته باشد");

            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));

            RuleFor(x => x.Slug).ValidSlug();
        }
    }
}