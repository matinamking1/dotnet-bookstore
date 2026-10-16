using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Categories.Create
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.Title).MaximumLength(200);
            RuleFor(x => x.Slug).MaximumLength(200);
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