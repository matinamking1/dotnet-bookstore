using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Content.Sliders
{
    public sealed record SliderDto(long Id,string Title,string ImageName,string Link);
    public sealed record GetSlidersQuery(int Page=1,int Take=20) : IQuery<PagedResult<SliderDto>>;
    public sealed record GetSliderByIdQuery(long Id) : IQuery<SliderDto?>;
    public sealed class GetSlidersQueryHandler : IQueryHandler<GetSlidersQuery, PagedResult<SliderDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetSlidersQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<PagedResult<SliderDto>> Handle(GetSlidersQuery request, CancellationToken cancellationToken)
        {
            var query=_context.Sliders.AsQueryable();
            return await ReadPaging.Read(query.OrderBy(x => x.Id).Select(x => new SliderDto(x.Id,x.Title,x.ImageName,x.Link)),request.Page,request.Take,cancellationToken);
        }
    }
    public sealed class GetSliderByIdQueryHandler : IQueryHandler<GetSliderByIdQuery, SliderDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetSliderByIdQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<SliderDto?> Handle(GetSliderByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.Id); cancellationToken.ThrowIfCancellationRequested();
            return await _context.Sliders.Where(x => x.Id==request.Id).Select(x => new SliderDto(x.Id,x.Title,x.ImageName,x.Link)).SingleOrDefaultAsync(cancellationToken);
        }
    }
}
