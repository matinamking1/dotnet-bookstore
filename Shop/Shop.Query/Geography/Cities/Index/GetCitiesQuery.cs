using Shop.Query.Geography.Cities.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Geography.Cities.Index
{
    public sealed record GetCitiesQuery(long? StateId = null, int Page = 1, int Take = 20)
        : IQuery<PagedResult<CityDto>>;
}