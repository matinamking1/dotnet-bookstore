using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Marketplace.Listings
{
    public sealed record GetListingByIdQuery(long ListingId) : IQuery<Shop.Query.Catalog.BookOfferDto?>;
    public sealed record GetBookOffersQuery(long BookId,int Page=1,int Take=20) : IQuery<PagedResult<Shop.Query.Catalog.BookOfferDto>>;
    public sealed class GetListingByIdQueryHandler : IQueryHandler<GetListingByIdQuery,Shop.Query.Catalog.BookOfferDto?>
    {
        private readonly ShopContext _context; private readonly TimeProvider _time;
        public GetListingByIdQueryHandler(ShopContext context,TimeProvider time) { _context=context; _time=time; }
        public Task<Shop.Query.Catalog.BookOfferDto?> Handle(GetListingByIdQuery request,CancellationToken cancellationToken)
        {
            QueryInput.Id(request.ListingId); cancellationToken.ThrowIfCancellationRequested();
            return Shop.Query.Catalog.Books.OfferRead.Query(_context,_time.GetUtcNow().UtcDateTime,false).SingleOrDefaultAsync(x => x.ListingId==request.ListingId,cancellationToken);
        }
    }
    public sealed class GetBookOffersQueryHandler : IQueryHandler<GetBookOffersQuery,PagedResult<Shop.Query.Catalog.BookOfferDto>>
    {
        private readonly ShopContext _context; private readonly TimeProvider _time;
        public GetBookOffersQueryHandler(ShopContext context,TimeProvider time) { _context=context; _time=time; }
        public Task<PagedResult<Shop.Query.Catalog.BookOfferDto>> Handle(GetBookOffersQuery request,CancellationToken cancellationToken)
        {
            QueryInput.Id(request.BookId);
            return ReadPaging.Read(Shop.Query.Catalog.Books.OfferRead.Query(_context,_time.GetUtcNow().UtcDateTime).Where(x => x.BookId==request.BookId)
                .OrderBy(x => x.Price).ThenBy(x => x.ListingId),request.Page,request.Take,cancellationToken);
        }
    }

}
