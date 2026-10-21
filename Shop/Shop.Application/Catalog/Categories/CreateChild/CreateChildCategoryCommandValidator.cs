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
            RuleFor(x => x.Title).MaximumLength(200);
            RuleFor(x => x.SeoData).NotNull();

            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));

            RuleFor(x => x.Slug).ValidSlug();
        }
    }
}