using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Catalog.Books.Index.Search.DTOs;
using Shop.Query.Shared;

namespace Shop.Query.Marketplace.Listings.Books.Index
{
    public sealed class GetBookOffersQueryHandler : IQueryHandler<GetBookOffersQuery, PagedResult<BookOfferDto>>
    {
        private readonly ShopContext _context;
        private readonly TimeProvider _time;

        public GetBookOffersQueryHandler(ShopContext context, TimeProvider time)
        {
            _context = context;
            _time = time;
        }

        public Task<PagedResult<BookOfferDto>> Handle(GetBookOffersQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.BookId);
            return ReadPaging.Read(Shop.Query.Catalog.Books.OfferRead.Query(_context, _time.GetUtcNow().UtcDateTime)
                .Where(x => x.BookId == request.BookId)
                .OrderBy(x => x.Price).ThenBy(x => x.ListingId), request.Page, request.Take, cancellationToken);
        }
    }
}