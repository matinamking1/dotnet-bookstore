using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Marketplace.Listings
{
    public sealed record GetSellerListingsQuery(long SellerId,int Page=1,int Take=20) : IQuery<PagedResult<SellerListingDto>>;
    public sealed record SellerListingDto(long Id,long BookEditionId,decimal Price,int Count,int? DiscountPercentage,bool IsActive,BookCondition Condition,string ConditionDescription,string? ActualImageName);
    public sealed class GetSellerListingsQueryHandler : IQueryHandler<GetSellerListingsQuery, PagedResult<SellerListingDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetSellerListingsQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<PagedResult<SellerListingDto>> Handle(GetSellerListingsQuery request, CancellationToken cancellationToken)
        {
            _access.RequireSeller(request.SellerId);
            return await ReadPaging.Read(_context.Listings.Where(x => x.SellerId==request.SellerId).OrderBy(x => x.Id)
                .Select(x => new SellerListingDto(x.Id,x.BookEditionId,x.Price,x.Count,x.DiscountPercentage,x.IsActive,x.Condition,x.ConditionDescription,x.ActualImageName)),request.Page,request.Take,cancellationToken);
        }
    }
}
