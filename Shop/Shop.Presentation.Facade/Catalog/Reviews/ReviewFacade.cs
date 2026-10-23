using Common.Application;
using MediatR;
using Shop.Application.Catalog.Reviews.ChangeStatus;
using Shop.Application.Catalog.Reviews.Create;
using Shop.Application.Catalog.Reviews.Edit;
using Shop.Domain.Catalog.Reviews.Enums;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Catalog.Reviews.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Catalog.Reviews.Index;
using Shop.Query.Catalog.Reviews.Index.DTOs;
using Shop.Query.Catalog.Reviews.Index.Filters;
using Shop.Query.Catalog.Reviews.Shared.DTOs;
using Shop.Query.Catalog.Reviews.Show;

namespace Shop.Presentation.Facade.Catalog.Reviews
{
    internal sealed class ReviewFacade : IReviewFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public ReviewFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> ChangeCommentStatusAsync(long id, ChangeCommentStatusRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new ChangeCommentStatusCommand(id, request.CommentStatus), cancellationToken);
        }

        public async Task<OperationResult> CreateCommentAsync(long bookId, CreateCommentRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateCommentCommand(_actor.RequireUserId(), bookId, request.Text), cancellationToken);
        }

        public async Task<OperationResult> EditCommentAsync(long id, EditCommentRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditCommentCommand(id, _actor.RequireUserId(), request.BookId, request.Text), cancellationToken);
        }

        public async Task<CommentFilterResult> GetCommentsAsync(CommentFilterParam filter, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(filter);
            return await _sender.Send(new GetCommentsQuery(filter), cancellationToken);
        }

        public async Task<CommentDto?> GetCommentByIdAsync(long commentId, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetCommentByIdQuery { CommentId = commentId }, cancellationToken);
        }

    }
}
