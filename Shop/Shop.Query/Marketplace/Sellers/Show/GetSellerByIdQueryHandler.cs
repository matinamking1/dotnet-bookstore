using Shop.Query.Marketplace.Sellers.Shared.DTOs;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Marketplace.Sellers.Show
{
    public sealed class GetSellerByIdQueryHandler : IQueryHandler<GetSellerByIdQuery, SellerSummaryDto?>
    {
        private readonly ShopContext _context;

        public GetSellerByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<SellerSummaryDto?> Handle(GetSellerByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.SellerId);
            cancellationToken.ThrowIfCancellationRequested();
            return await _context.Sellers.Where(x =>
                    x.Id == request.SellerId &&
                    x.SellerStatus == Shop.Domain.Marketplace.Sellers.Enums.SellerStatus.Accepted)
                .Select(x => new SellerSummaryDto(x.Id, x.ShopName)).SingleOrDefaultAsync(cancellationToken);
        }
    }
}