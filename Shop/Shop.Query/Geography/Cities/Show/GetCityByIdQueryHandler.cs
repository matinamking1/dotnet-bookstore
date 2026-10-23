using Shop.Query.Geography.Cities.Shared.DTOs;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Geography.Cities.Show
{
    public sealed class GetCityByIdQueryHandler : IQueryHandler<GetCityByIdQuery, CityDto?>
    {
        private readonly ShopContext _context;


        public GetCityByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<CityDto?> Handle(GetCityByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.Id);
            cancellationToken.ThrowIfCancellationRequested();
            return await _context.Cities.Where(x => x.Id == request.Id)
                .Select(x => new CityDto(x.Id, x.StateId, x.Name)).SingleOrDefaultAsync(cancellationToken);
        }
    }
}