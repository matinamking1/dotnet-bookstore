using Common.Application;
using Shop.Domain.Catalog.Reviews.Repository;

namespace Shop.Application.Catalog.Reviews.Edit
{
    public class EditCommentCommandHandler : IBaseCommandHandler<EditCommentCommand>
    {
        private readonly ICommentRepository _commentRepository;

        public EditCommentCommandHandler(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<OperationResult> Handle(EditCommentCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var comment = await _commentRepository.GetTracking(request.Id, cancellationToken);

            if (comment == null || comment.UserId != request.UserId || comment.BookId != request.BookId)
            {
                return OperationResult.NotFound();
            }

            cancellationToken.ThrowIfCancellationRequested();
            comment.Edit(request.Text);

            cancellationToken.ThrowIfCancellationRequested();

            await _commentRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}