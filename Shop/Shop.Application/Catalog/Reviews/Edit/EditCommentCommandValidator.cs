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
            RuleFor(x => x.Text).MaximumLength(4000);

            RuleFor(x => x.Text)
                .NotEmpty()
                .NotNull()
                .MinimumLength(5)
                .WithMessage(ValidationMessages.MinimumLength("متن مورد نظر", 5));
        }
    }
}