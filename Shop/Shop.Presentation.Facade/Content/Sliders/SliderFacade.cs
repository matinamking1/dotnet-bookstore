using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Content.Sliders.Create;
using Shop.Application.Content.Sliders.Edit;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Content.Sliders.Requests;
using Shop.Presentation.Facade.Files;
using Shop.Presentation.Facade.Security;
using Shop.Query.Content.Sliders.Index;
using Shop.Query.Content.Sliders.Shared.DTOs;
using Shop.Query.Content.Sliders.Show;

namespace Shop.Presentation.Facade.Content.Sliders
{
    internal sealed class SliderFacade : ISliderFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public SliderFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> CreateSliderAsync(CreateSliderRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageContent);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateSliderCommand(request.Title, request.Link, new FormFileAdapter(request.ImageName)), cancellationToken);
        }

        public async Task<OperationResult> EditSliderAsync(long sliderId, EditSliderRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageContent);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditSliderCommand(request.Title, request.Link, request.ImageName == null ? null : new FormFileAdapter(request.ImageName), sliderId), cancellationToken);
        }

        public async Task<PagedResult<SliderDto>> GetSlidersAsync(int page, int take, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetSlidersQuery(page, take), cancellationToken);
        }

        public async Task<SliderDto?> GetSliderByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetSliderByIdQuery(id), cancellationToken);
        }

    }
}
