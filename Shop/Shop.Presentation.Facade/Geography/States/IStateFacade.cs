using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Geography.States.Requests;
using Shop.Query.Geography.States.Shared.DTOs;

namespace Shop.Presentation.Facade.Geography.States
{
    public interface IStateFacade
    {
        Task<OperationResult> CreateStateAsync(CreateStateRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditStateAsync(long stateId, EditStateRequest request, CancellationToken cancellationToken);
        Task<PagedResult<StateDto>> GetStatesAsync(int page, int take, CancellationToken cancellationToken);
        Task<StateDto?> GetStateByIdAsync(long id, CancellationToken cancellationToken);
    }
}
