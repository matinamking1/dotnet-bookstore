using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Comments.Edit
{
    public class EditCommentCommandValidator : AbstractValidator<EditCommentCommand>
    {
        public EditCommentCommandValidator()
        {
            RuleFor(x => x.Text)
                .NotEmpty()
                .NotNull()
                .MinimumLength(5)
                .WithMessage(ValidationMessages.minLength("متن مورد نظر", 5));
        }
    }
}