using Common.Application;
using Shop.Domain.Catalog.Reviews.Repository;

namespace Shop.Application.Catalog.Reviews.ChangeStatus
{
    public class ChangeCommentStatusCommandHandler : IBaseCommandHandler<ChangeCommentStatusCommand>
    {
        private readonly ICommentRepository _commentRepository;

        public ChangeCommentStatusCommandHandler(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<OperationResult> Handle(ChangeCommentStatusCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var comment = await _commentRepository.GetTracking(request.Id, cancellationToken);

            if (comment == null)
            {
                return OperationResult.NotFound();
            }

            cancellationToken.ThrowIfCancellationRequested();
            comment.ChangeStatus(request.CommentStatus);

            cancellationToken.ThrowIfCancellationRequested();

            await _commentRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}