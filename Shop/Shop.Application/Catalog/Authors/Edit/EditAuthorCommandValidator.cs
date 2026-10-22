using Shop.Application.Shared.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Authors.Edit
{
    public class EditAuthorCommandValidator : AbstractValidator<EditAuthorCommand>
    {
        public EditAuthorCommandValidator()
        {
            RuleFor(x => x.AuthorId).GreaterThan(0);
            RuleFor(x => x.Name)
                .NotEmpty()
                .Must(name => name == null || name.Trim().Length <= 200)
                .WithMessage("نام نویسنده نباید بیش از ۲۰۰ نویسه باشد");
            RuleFor(x => x.Slug).ValidSlug();
            RuleFor(x => x.Biography)
                .NotEmpty()
                .Must(biography => biography == null || biography.Trim().Length <= 20000)
                .WithMessage("بیوگرافی نباید بیش از ۲۰۰۰۰ نویسه باشد")
                .When(x => x.Biography != null);
        }
    }
}