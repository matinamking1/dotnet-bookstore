using Shop.Application.Shared.Validation;
using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Categories.Create
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.Title).MaximumLength(200);
            RuleFor(x => x.Slug).ValidSlug();
            RuleFor(x => x.SeoData).NotNull();

            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));
        }
    }
}