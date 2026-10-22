using Common.Application;
using Shop.Domain.Customers.Wishlists.Repository;

namespace Shop.Application.Customers.Wishlists.RemoveItem
{
    public class RemoveWishlistItemCommandHandler :
        IBaseCommandHandler<RemoveWishlistItemCommand>
    {
        private readonly IWishlistRepository _wishlists;

        public RemoveWishlistItemCommandHandler(IWishlistRepository wishlists)
        {
            _wishlists = wishlists;
        }

        public async Task<OperationResult> Handle(RemoveWishlistItemCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var wishlist = await _wishlists.GetByUser(request.UserId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (wishlist == null) return OperationResult.NotFound();
            wishlist.Remove(request.ItemId);
            cancellationToken.ThrowIfCancellationRequested();
            await _wishlists.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}