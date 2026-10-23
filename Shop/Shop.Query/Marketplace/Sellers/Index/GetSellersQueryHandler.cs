using Shop.Query.Marketplace.Sellers.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Marketplace.Sellers.Index
{
    public sealed class GetSellersQueryHandler : IQueryHandler<GetSellersQuery, PagedResult<SellerSummaryDto>>
    {
        private readonly ShopContext _context;


        public GetSellersQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<SellerSummaryDto>> Handle(GetSellersQuery request,
            CancellationToken cancellationToken)
        {
            return await ReadPaging.Read(_context.Sellers
                    .Where(x => x.SellerStatus == Shop.Domain.Marketplace.Sellers.Enums.SellerStatus.Accepted)
                    .OrderBy(x => x.Id).Select(x => new SellerSummaryDto(x.Id, x.ShopName)), request.Page, request.Take,
                cancellationToken);
        }
    }
}