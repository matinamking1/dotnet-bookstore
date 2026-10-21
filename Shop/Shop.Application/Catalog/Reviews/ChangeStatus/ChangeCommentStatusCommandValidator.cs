using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Reviews.ChangeStatus
{
    public class ChangeCommentStatusCommandValidator : AbstractValidator<ChangeCommentStatusCommand>
    {
        public ChangeCommentStatusCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);

            RuleFor(x => x.CommentStatus)
                .IsInEnum()
                .WithMessage(ValidationMessages.RequiredField("وضعیت"));
        }
    }
}