using Common.Application;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Customers.Wishlists.Repository;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Application.Customers.Wishlists
{
    public record AddWishlistItemCommand(long UserId, long BookId, long? BookEditionId,
        decimal? MaximumPrice, BookCondition? WorstAcceptableCondition) : IBaseCommand<long>;
    public record RemoveWishlistItemCommand(long UserId, long ItemId) : IBaseCommand;
    public class WishlistCommandHandler : IBaseCommandHandler<AddWishlistItemCommand, long>, IBaseCommandHandler<RemoveWishlistItemCommand>
    {
        private readonly IWishlistRepository _wishlists;
        private readonly IUserRepository _users;
        private readonly IBookRepository _books;
        private readonly IBookEditionRepository _editions;
        public WishlistCommandHandler(IWishlistRepository wishlists, IUserRepository users,
            IBookRepository books, IBookEditionRepository editions)
        { _wishlists = wishlists; _users = users; _books = books; _editions = editions; }

        public async Task<OperationResult<long>> Handle(AddWishlistItemCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (await _users.GetAsync(request.UserId, cancellationToken) == null || await _books.GetAsync(request.BookId, cancellationToken) == null)
                return OperationResult<long>.NotFound();
            if (request.BookEditionId.HasValue)
            {
                var edition = await _editions.GetAsync(request.BookEditionId.Value, cancellationToken);
                if (edition?.BookId != request.BookId) return OperationResult<long>.Error("نسخه متعلق به کتاب انتخابی نیست");
            }
            var wishlist = await _wishlists.GetByUser(request.UserId, cancellationToken);
            var isNew = wishlist == null;
            wishlist ??= new Wishlist(request.UserId);
            cancellationToken.ThrowIfCancellationRequested();
            var item = wishlist.Add(request.BookId, request.BookEditionId, request.MaximumPrice, request.WorstAcceptableCondition);
            if (isNew) await _wishlists.AddAsync(wishlist, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _wishlists.Save(cancellationToken);
            return OperationResult<long>.Success(item.Id);
        }

        public async Task<OperationResult> Handle(RemoveWishlistItemCommand request, CancellationToken cancellationToken)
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
