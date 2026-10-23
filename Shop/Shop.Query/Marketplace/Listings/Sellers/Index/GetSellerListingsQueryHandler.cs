using Shop.Query.Marketplace.Listings.Sellers.Index.DTOs;
using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Marketplace.Listings.Sellers.Index
{
    public sealed class
        GetSellerListingsQueryHandler : IQueryHandler<GetSellerListingsQuery, PagedResult<SellerListingDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;

        public GetSellerListingsQueryHandler(ShopContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public async Task<PagedResult<SellerListingDto>> Handle(GetSellerListingsQuery request,
            CancellationToken cancellationToken)
        {
            _access.RequireSeller(request.SellerId);
            return await ReadPaging.Read(_context.Listings.Where(x => x.SellerId == request.SellerId).OrderBy(x => x.Id)
                    .Select(x => new SellerListingDto(x.Id, x.BookEditionId, x.Price, x.Count, x.DiscountPercentage,
                        x.IsActive, x.Condition, x.ConditionDescription, x.ActualImageName)), request.Page,
                request.Take,
                cancellationToken);
        }
    }
}