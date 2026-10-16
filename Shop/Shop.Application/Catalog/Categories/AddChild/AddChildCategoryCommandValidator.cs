using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Categories.AddChild
{
    public class AddChildCategoryCommandValidator : AbstractValidator<AddChildCategoryCommand>
    {
        public AddChildCategoryCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Title).MaximumLength(200);
            RuleFor(x => x.SeoData).NotNull();

            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));

            RuleFor(x => x.Slug)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("Slug"));
        }
    }
}