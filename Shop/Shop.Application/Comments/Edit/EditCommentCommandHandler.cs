using Common.Application;
using Shop.Domain.Catalog.Reviews.Repository;

namespace Shop.Application.Comments.Edit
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
            var comment = await _commentRepository.GetTracking(request.Id);

            if (comment == null)
            {
                return OperationResult.NotFound();
            }

            comment.Edit(request.Text);

            await _commentRepository.Save();

            return OperationResult.Success();
        }
    }
}