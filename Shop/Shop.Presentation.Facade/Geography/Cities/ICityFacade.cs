using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Geography.Cities.Requests;
using Shop.Query.Geography.Cities.Shared.DTOs;

namespace Shop.Presentation.Facade.Geography.Cities
{
    public interface ICityFacade
    {
        Task<OperationResult> CreateCityAsync(CreateCityRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditCityAsync(long cityId, EditCityRequest request, CancellationToken cancellationToken);
        Task<PagedResult<CityDto>> GetCitiesAsync(long? stateId, int page, int take, CancellationToken cancellationToken);
        Task<CityDto?> GetCityByIdAsync(long id, CancellationToken cancellationToken);
    }
}
