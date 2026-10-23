using Shop.Query.Customers.Wishlists.Index.DTOs;
using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Customers.Wishlists.Index
{
    public sealed class GetWishlistQueryHandler : IQueryHandler<GetWishlistQuery, PagedResult<WishlistItemDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;

        public GetWishlistQueryHandler(ShopContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public Task<PagedResult<WishlistItemDto>> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
        {
            _access.RequireUser(request.UserId);
            var query = from wishlist in _context.Wishlists
                from item in wishlist.Items
                join book in _context.Books on item.BookId equals book.Id
                where wishlist.UserId == request.UserId
                orderby item.Id
                select new WishlistItemDto(item.Id, item.BookId, item.BookEditionId, book.Title, item.MaximumPrice,
                    item.WorstAcceptableCondition);
            return ReadPaging.Read(query, request.Page, request.Take, cancellationToken);
        }
    }
}