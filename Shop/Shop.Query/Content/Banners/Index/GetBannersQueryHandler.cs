using Shop.Query.Content.Banners.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Content.Banners.Index
{
    public sealed class GetBannersQueryHandler : IQueryHandler<GetBannersQuery, PagedResult<BannerDto>>
    {
        private readonly ShopContext _context;


        public GetBannersQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<BannerDto>> Handle(GetBannersQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Banners.AsQueryable();
            QueryInput.Enum(request.Position);
            if (request.Position.HasValue) query = query.Where(x => x.BannerPosition == request.Position);
            return await ReadPaging.Read(
                query.OrderBy(x => x.Id).Select(x => new BannerDto(x.Id, x.ImageName, x.Link, x.BannerPosition)),
                request.Page, request.Take, cancellationToken);
        }
    }
}