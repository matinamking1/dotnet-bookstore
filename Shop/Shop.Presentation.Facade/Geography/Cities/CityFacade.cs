using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Geography.Cities.Create;
using Shop.Application.Geography.Cities.Edit;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Geography.Cities.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Geography.Cities.Index;
using Shop.Query.Geography.Cities.Shared.DTOs;
using Shop.Query.Geography.Cities.Show;

namespace Shop.Presentation.Facade.Geography.Cities
{
    internal sealed class CityFacade : ICityFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public CityFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> CreateCityAsync(CreateCityRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateCityCommand(request.Name, request.StateId), cancellationToken);
        }

        public async Task<OperationResult> EditCityAsync(long cityId, EditCityRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditCityCommand(request.Name, request.StateId, cityId), cancellationToken);
        }

        public async Task<PagedResult<CityDto>> GetCitiesAsync(long? stateId, int page, int take, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetCitiesQuery(stateId, page, take), cancellationToken);
        }

        public async Task<CityDto?> GetCityByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetCityByIdQuery(id), cancellationToken);
        }

    }
}
