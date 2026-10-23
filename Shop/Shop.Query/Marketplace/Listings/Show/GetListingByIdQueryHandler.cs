using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Catalog.Books.Index.Search.DTOs;
using Shop.Query.Shared;

namespace Shop.Query.Marketplace.Listings.Show
{
    public sealed class GetListingByIdQueryHandler : IQueryHandler<GetListingByIdQuery, BookOfferDto?>
    {
        private readonly ShopContext _context;
        private readonly TimeProvider _time;

        public GetListingByIdQueryHandler(ShopContext context, TimeProvider time)
        {
            _context = context;
            _time = time;
        }

        public Task<BookOfferDto?> Handle(GetListingByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.ListingId);
            cancellationToken.ThrowIfCancellationRequested();
            return Shop.Query.Catalog.Books.OfferRead.Query(_context, _time.GetUtcNow().UtcDateTime, false)
                .SingleOrDefaultAsync(x => x.ListingId == request.ListingId, cancellationToken);
        }
    }
}