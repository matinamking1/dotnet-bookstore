using Shop.Query.Geography.Cities.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Geography.Cities.Index
{
    public sealed class GetCitiesQueryHandler : IQueryHandler<GetCitiesQuery, PagedResult<CityDto>>
    {
        private readonly ShopContext _context;


        public GetCitiesQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<CityDto>> Handle(GetCitiesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Cities.AsQueryable();
            if (request.StateId.HasValue)
            {
                QueryInput.Id(request.StateId.Value);
                query = query.Where(x => x.StateId == request.StateId);
            }

            return await ReadPaging.Read(query.OrderBy(x => x.Id).Select(x => new CityDto(x.Id, x.StateId, x.Name)),
                request.Page, request.Take, cancellationToken);
        }
    }
}