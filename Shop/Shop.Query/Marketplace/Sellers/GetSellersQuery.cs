using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Marketplace.Sellers
{
    public sealed record SellerSummaryDto(long Id,string ShopName);
    public sealed record GetSellersQuery(int Page=1,int Take=20) : IQuery<PagedResult<SellerSummaryDto>>;
    public sealed record GetSellerByIdQuery(long SellerId) : IQuery<SellerSummaryDto?>;
    public sealed record GetSellerProfileQuery(long SellerId) : IQuery<SellerProfileDto?>;
    public sealed record SellerProfileDto(long Id,long UserId,string NationalCode,string ShopName,Shop.Domain.Marketplace.Sellers.Enums.SellerStatus Status);
    public sealed class GetSellersQueryHandler : IQueryHandler<GetSellersQuery, PagedResult<SellerSummaryDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetSellersQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<PagedResult<SellerSummaryDto>> Handle(GetSellersQuery request, CancellationToken cancellationToken)
        {
            return await ReadPaging.Read(_context.Sellers.Where(x => x.SellerStatus==Shop.Domain.Marketplace.Sellers.Enums.SellerStatus.Accepted)
                .OrderBy(x => x.Id).Select(x => new SellerSummaryDto(x.Id,x.ShopName)),request.Page,request.Take,cancellationToken);
        }
    }
    public sealed class GetSellerByIdQueryHandler : IQueryHandler<GetSellerByIdQuery, SellerSummaryDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetSellerByIdQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<SellerSummaryDto?> Handle(GetSellerByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.SellerId); cancellationToken.ThrowIfCancellationRequested();
            return await _context.Sellers.Where(x => x.Id==request.SellerId && x.SellerStatus==Shop.Domain.Marketplace.Sellers.Enums.SellerStatus.Accepted)
                .Select(x => new SellerSummaryDto(x.Id,x.ShopName)).SingleOrDefaultAsync(cancellationToken);
        }
    }
    public sealed class GetSellerProfileQueryHandler : IQueryHandler<GetSellerProfileQuery, SellerProfileDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetSellerProfileQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<SellerProfileDto?> Handle(GetSellerProfileQuery request, CancellationToken cancellationToken)
        {
            _access.RequireSeller(request.SellerId); cancellationToken.ThrowIfCancellationRequested();
            return await _context.Sellers.Where(x => x.Id==request.SellerId)
                .Select(x => new SellerProfileDto(x.Id,x.UserId,x.NationalCode,x.ShopName,x.SellerStatus)).SingleOrDefaultAsync(cancellationToken);
        }
    }
}
