using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Geography.States.Create;
using Shop.Application.Geography.States.Edit;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Geography.States.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Geography.States.Index;
using Shop.Query.Geography.States.Shared.DTOs;
using Shop.Query.Geography.States.Show;

namespace Shop.Presentation.Facade.Geography.States
{
    internal sealed class StateFacade : IStateFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public StateFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> CreateStateAsync(CreateStateRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateStateCommand(request.Name), cancellationToken);
        }

        public async Task<OperationResult> EditStateAsync(long stateId, EditStateRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditStateCommand(request.Name, stateId), cancellationToken);
        }

        public async Task<PagedResult<StateDto>> GetStatesAsync(int page, int take, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetStatesQuery(page, take), cancellationToken);
        }

        public async Task<StateDto?> GetStateByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetStateByIdQuery(id), cancellationToken);
        }

    }
}
