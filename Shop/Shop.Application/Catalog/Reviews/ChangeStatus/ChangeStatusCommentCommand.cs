using Common.Application;
using Common.Application.Validation;
using FluentValidation;
using Shop.Domain.Catalog.Reviews.Enums;
using Shop.Domain.Catalog.Reviews.Repository;

namespace Shop.Application.Catalog.Reviews.ChangeStatus
{
    public record ChangeStatusCommentCommand : IBaseCommand
    {
        public long Id { get; set; }
        public CommentStatus CommentStatus { get; set; }
    }

    public class ChangeStatusCommentCommandHandler : IBaseCommandHandler<ChangeStatusCommentCommand>
    {
        private readonly ICommentRepository _commentRepository;

        public ChangeStatusCommentCommandHandler(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<OperationResult> Handle(ChangeStatusCommentCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var comment = await _commentRepository.GetTracking(request.Id, cancellationToken);

            if (comment == null)
            {
                return OperationResult.NotFound();
            }

            comment.ChangeStatus(request.CommentStatus);

            cancellationToken.ThrowIfCancellationRequested();

            await _commentRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }

    public class ChangeStatusCommentCommandValidator : AbstractValidator<ChangeStatusCommentCommand>
    {
        public ChangeStatusCommentCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);

            RuleFor(x => x.CommentStatus)
                .IsInEnum()
                .WithMessage(ValidationMessages.RequiredField("وضعیت"));
        }
    }
}