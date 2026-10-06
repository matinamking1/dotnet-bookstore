using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Comments.Create
{
    public class CreateCommentCommandValidation : AbstractValidator<CreateCommentCommand>
    {
        public CreateCommentCommandValidation()
        {
            RuleFor(x => x.Text)
                .NotEmpty()
                .NotNull()
                .MinimumLength(5)
                .WithMessage(ValidationMessages.minLength("متن مورد نظر", 5));
        }
    }
}