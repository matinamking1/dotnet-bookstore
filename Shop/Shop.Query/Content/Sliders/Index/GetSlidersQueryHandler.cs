using Shop.Query.Content.Sliders.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Content.Sliders.Index
{
    public sealed class GetSlidersQueryHandler : IQueryHandler<GetSlidersQuery, PagedResult<SliderDto>>
    {
        private readonly ShopContext _context;


        public GetSlidersQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<SliderDto>> Handle(GetSlidersQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Sliders.AsQueryable();
            return await ReadPaging.Read(
                query.OrderBy(x => x.Id).Select(x => new SliderDto(x.Id, x.Title, x.ImageName, x.Link)), request.Page,
                request.Take, cancellationToken);
        }
    }
}