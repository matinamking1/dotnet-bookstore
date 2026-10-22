using Common.Application;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Customers.Wishlists.Repository;

namespace Shop.Application.Customers.Wishlists.AddItem
{
    public class AddWishlistItemCommandHandler : IBaseCommandHandler<AddWishlistItemCommand, long>
    {
        private readonly IWishlistRepository _wishlists;
        private readonly IUserRepository _users;
        private readonly IBookRepository _books;
        private readonly IBookEditionRepository _editions;

        public AddWishlistItemCommandHandler(IWishlistRepository wishlists, IUserRepository users,
            IBookRepository books, IBookEditionRepository editions)
        {
            _wishlists = wishlists;
            _users = users;
            _books = books;
            _editions = editions;
        }

        public async Task<OperationResult<long>> Handle(AddWishlistItemCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var user = await _users.GetAsync(request.UserId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null) return OperationResult<long>.NotFound();
            var book = await _books.GetAsync(request.BookId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (book == null) return OperationResult<long>.NotFound();
            if (request.BookEditionId.HasValue)
            {
                var edition = await _editions.GetAsync(request.BookEditionId.Value, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                if (edition?.BookId != request.BookId)
                    return OperationResult<long>.Error("نسخه متعلق به کتاب انتخابی نیست");
            }

            var wishlist = await _wishlists.GetByUser(request.UserId, cancellationToken);
            var isNew = wishlist == null;
            wishlist ??= new Wishlist(request.UserId);
            cancellationToken.ThrowIfCancellationRequested();
            var item = wishlist.Add(request.BookId, request.BookEditionId, request.MaximumPrice,
                request.WorstAcceptableCondition);
            if (isNew) await _wishlists.AddAsync(wishlist, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _wishlists.Save(cancellationToken);
            return OperationResult<long>.Success(item.Id);
        }
    }
}