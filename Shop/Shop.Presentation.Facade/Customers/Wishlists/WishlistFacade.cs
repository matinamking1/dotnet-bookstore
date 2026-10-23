using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Customers.Wishlists.AddItem;
using Shop.Application.Customers.Wishlists.RemoveItem;
using Shop.Presentation.Facade.Customers.Wishlists.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Customers.Wishlists.Index;
using Shop.Query.Customers.Wishlists.Index.DTOs;
using Shop.Query.Customers.Wishlists.Matches.Index;
using Shop.Query.Customers.Wishlists.Matches.Index.DTOs;

namespace Shop.Presentation.Facade.Customers.Wishlists
{
    internal sealed class WishlistFacade : IWishlistFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public WishlistFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult<long>> AddWishlistItemAsync(AddWishlistItemRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new AddWishlistItemCommand(_actor.RequireUserId(), request.BookId, request.BookEditionId, request.MaximumPrice, request.WorstAcceptableCondition), cancellationToken);
        }

        public async Task<OperationResult> RemoveWishlistItemAsync(long itemId, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new RemoveWishlistItemCommand(_actor.RequireUserId(), itemId), cancellationToken);
        }

        public async Task<PagedResult<WishlistItemDto>> GetWishlistAsync(int page, int take, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new GetWishlistQuery(_actor.RequireUserId(), page, take), cancellationToken);
        }

        public async Task<PagedResult<WishlistMatchDto>> GetWishlistMatchesAsync(int page, int take, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new GetWishlistMatchesQuery(_actor.RequireUserId(), page, take), cancellationToken);
        }

    }
}
