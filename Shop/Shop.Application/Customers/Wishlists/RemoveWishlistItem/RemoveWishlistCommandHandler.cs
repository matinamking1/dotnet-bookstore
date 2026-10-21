using Common.Application;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Wishlists.Repository;

namespace Shop.Application.Customers.Wishlists.RemoveWishlistItem
{
    public class RemoveWishlistCommandHandler :
        IBaseCommandHandler<RemoveWishlistItemCommand>
    {
        private readonly IWishlistRepository _wishlists;

        public RemoveWishlistCommandHandler(IWishlistRepository wishlists, IUserRepository users,
            IBookRepository books, IBookEditionRepository editions)
        {
            _wishlists = wishlists;
        }

        public async Task<OperationResult> Handle(RemoveWishlistItemCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var wishlist = await _wishlists.GetByUser(request.UserId, cancellationToken);
            if (wishlist == null) return OperationResult.NotFound();
            wishlist.Remove(request.ItemId);
            cancellationToken.ThrowIfCancellationRequested();
            await _wishlists.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}