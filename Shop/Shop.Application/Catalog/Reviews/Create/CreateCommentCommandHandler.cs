using Common.Application;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Repository;

namespace Shop.Application.Catalog.Reviews.Create
{
    public class CreateCommentCommandHandler : IBaseCommandHandler<CreateCommentCommand>
    {
        private readonly ICommentRepository _commentRepository;

        public CreateCommentCommandHandler(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<OperationResult> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var comment = new Comment(request.UserId, request.BookId, request.Text);

            await _commentRepository.AddAsync(comment, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _commentRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}