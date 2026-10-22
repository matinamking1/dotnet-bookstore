using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Reviews.Edit
{
    public class EditCommentCommandValidator : AbstractValidator<EditCommentCommand>
    {
        public EditCommentCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.Text).Must(text => text == null || text.Trim().Length <= 4000)
                .WithMessage("متن نظر نباید بیش از ۴۰۰۰ نویسه باشد");

            RuleFor(x => x.Text)
                .NotEmpty()
                .NotNull()
                .Must(text => text == null || text.Trim().Length >= 5)
                .WithMessage(ValidationMessages.MinimumLength("متن مورد نظر", 5));
        }
    }
}