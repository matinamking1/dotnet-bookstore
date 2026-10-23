using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Content.Sliders.Requests;
using Shop.Query.Content.Sliders.Shared.DTOs;

namespace Shop.Presentation.Facade.Content.Sliders
{
    public interface ISliderFacade
    {
        Task<OperationResult> CreateSliderAsync(CreateSliderRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditSliderAsync(long sliderId, EditSliderRequest request, CancellationToken cancellationToken);
        Task<PagedResult<SliderDto>> GetSlidersAsync(int page, int take, CancellationToken cancellationToken);
        Task<SliderDto?> GetSliderByIdAsync(long id, CancellationToken cancellationToken);
    }
}
