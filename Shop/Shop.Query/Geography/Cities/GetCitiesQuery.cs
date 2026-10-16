using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Geography.Cities
{
    public sealed record CityDto(long Id,long StateId,string Name);
    public sealed record GetCitiesQuery(long? StateId=null,int Page=1,int Take=20) : IQuery<PagedResult<CityDto>>;
    public sealed record GetCityByIdQuery(long Id) : IQuery<CityDto?>;
    public sealed class GetCitiesQueryHandler : IQueryHandler<GetCitiesQuery, PagedResult<CityDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetCitiesQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<PagedResult<CityDto>> Handle(GetCitiesQuery request, CancellationToken cancellationToken)
        {
            var query=_context.Cities.AsQueryable();
            if (request.StateId.HasValue) { QueryInput.Id(request.StateId.Value); query=query.Where(x => x.StateId==request.StateId); }
            return await ReadPaging.Read(query.OrderBy(x => x.Id).Select(x => new CityDto(x.Id,x.StateId,x.Name)),request.Page,request.Take,cancellationToken);
        }
    }
    public sealed class GetCityByIdQueryHandler : IQueryHandler<GetCityByIdQuery, CityDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetCityByIdQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<CityDto?> Handle(GetCityByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.Id); cancellationToken.ThrowIfCancellationRequested();
            return await _context.Cities.Where(x => x.Id==request.Id).Select(x => new CityDto(x.Id,x.StateId,x.Name)).SingleOrDefaultAsync(cancellationToken);
        }
    }
}
