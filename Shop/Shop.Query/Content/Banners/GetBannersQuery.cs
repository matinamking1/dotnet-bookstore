using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Content.Banners
{
    public sealed record BannerDto(long Id,string ImageName,string Link,Shop.Domain.Content.Enums.BannerPosition Position);
    public sealed record GetBannersQuery(int Page=1,int Take=20,Shop.Domain.Content.Enums.BannerPosition? Position=null) : IQuery<PagedResult<BannerDto>>;
    public sealed record GetBannerByIdQuery(long Id) : IQuery<BannerDto?>;
    public sealed class GetBannersQueryHandler : IQueryHandler<GetBannersQuery, PagedResult<BannerDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetBannersQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<PagedResult<BannerDto>> Handle(GetBannersQuery request, CancellationToken cancellationToken)
        {
            var query=_context.Banners.AsQueryable();
            QueryInput.Enum(request.Position);
            if (request.Position.HasValue) query=query.Where(x => x.BannerPosition==request.Position);
            return await ReadPaging.Read(query.OrderBy(x => x.Id).Select(x => new BannerDto(x.Id,x.ImageName,x.Link,x.BannerPosition)),request.Page,request.Take,cancellationToken);
        }
    }
    public sealed class GetBannerByIdQueryHandler : IQueryHandler<GetBannerByIdQuery, BannerDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetBannerByIdQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<BannerDto?> Handle(GetBannerByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.Id); cancellationToken.ThrowIfCancellationRequested();
            return await _context.Banners.Where(x => x.Id==request.Id).Select(x => new BannerDto(x.Id,x.ImageName,x.Link,x.BannerPosition)).SingleOrDefaultAsync(cancellationToken);
        }
    }
}
