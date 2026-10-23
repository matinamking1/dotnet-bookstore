using Common.Application;
using Shop.Presentation.Facade.Catalog.Reviews.Requests;
using Shop.Query.Catalog.Reviews.Index.DTOs;
using Shop.Query.Catalog.Reviews.Index.Filters;
using Shop.Query.Catalog.Reviews.Shared.DTOs;

namespace Shop.Presentation.Facade.Catalog.Reviews
{
    public interface IReviewFacade
    {
        Task<OperationResult> ChangeCommentStatusAsync(long id, ChangeCommentStatusRequest request, CancellationToken cancellationToken);
        Task<OperationResult> CreateCommentAsync(long bookId, CreateCommentRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditCommentAsync(long id, EditCommentRequest request, CancellationToken cancellationToken);
        Task<CommentFilterResult> GetCommentsAsync(CommentFilterParam filter, CancellationToken cancellationToken);
        Task<CommentDto?> GetCommentByIdAsync(long commentId, CancellationToken cancellationToken);
    }
}
