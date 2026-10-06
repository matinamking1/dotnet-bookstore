using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Categories.Edit
{
    public class EditCategoryCommandValidation : AbstractValidator<EditCategoryCommand>
    {
        public EditCategoryCommandValidation()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("عنوان"));

            RuleFor(x => x.Slug)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("Slug"));
        }
    }
}