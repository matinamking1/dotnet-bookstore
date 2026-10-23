using Shop.Query.Security;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Query.Customers
{
    public record GetWishlistMatchesQuery(long UserId, int Page = 1, int Take = 20) : IQuery<WishlistMatchesResult>;
    public class WishlistMatchesResult
    {
        public int TotalCount { get; set; }
        public List<WishlistMatchDto> Items { get; set; } = new();
    }
    public record WishlistMatchDto(long WishlistItemId, long ListingId, long BookEditionId, string Title, decimal Price);

    public class GetWishlistMatchesQueryHandler : IQueryHandler<GetWishlistMatchesQuery, WishlistMatchesResult>
    {
        private readonly ShopContext _context;
        private readonly TimeProvider _time;
        private readonly QueryAccess _access;
        public GetWishlistMatchesQueryHandler(ShopContext context, TimeProvider time, QueryAccess access) { _context = context; _time = time; _access = access; }
        public async Task<WishlistMatchesResult> Handle(GetWishlistMatchesQuery request, CancellationToken cancellationToken)
        {
            var skip = Common.Query.Pagination.PageRequest.CalculateOffset(request.Page, request.Take);
            _access.RequireUser(request.UserId);
            cancellationToken.ThrowIfCancellationRequested();
            var now = _time.GetUtcNow().UtcDateTime;
            var query = from wishlist in _context.Wishlists
                        from wish in wishlist.Items
                        join edition in _context.BookEditions on wish.BookId equals edition.BookId
                        join book in _context.Books on wish.BookId equals book.Id
                        join listing in _context.Listings on edition.Id equals listing.BookEditionId
                        join seller in _context.Sellers on listing.SellerId equals seller.Id
                        let price = Math.Round(listing.Price * (100 - (listing.DiscountPercentage ?? 0)) / 100m, 2)
                        where wishlist.UserId == request.UserId && listing.IsActive &&
                            seller.SellerStatus == SellerStatus.Accepted &&
                            (!wish.BookEditionId.HasValue || wish.BookEditionId == edition.Id) &&
                            (!wish.MaximumPrice.HasValue || price <= wish.MaximumPrice) &&
                            (!wish.WorstAcceptableCondition.HasValue || listing.Condition <= wish.WorstAcceptableCondition) &&
                            listing.Count > listing.Reservations.Where(r => r.ExpiresAt > now).Sum(r => r.Quantity)
                        select new { WishlistItemId = wish.Id, ListingId = listing.Id, BookEditionId = edition.Id, book.Title, Price = price };
            var count = await query.CountAsync(cancellationToken);
            var items = await query.OrderBy(x => x.ListingId).ThenBy(x => x.WishlistItemId)
                .Skip(skip).Take(request.Take)
                .Select(x => new WishlistMatchDto(x.WishlistItemId, x.ListingId, x.BookEditionId, x.Title, x.Price))
                .ToListAsync(cancellationToken);
            return new WishlistMatchesResult { TotalCount = count, Items = items };
        }
    }
}
