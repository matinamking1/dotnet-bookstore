using Shop.Query.Geography.Cities.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Geography.Cities.Show
{
    public sealed record GetCityByIdQuery(long Id) : IQuery<CityDto?>;
}