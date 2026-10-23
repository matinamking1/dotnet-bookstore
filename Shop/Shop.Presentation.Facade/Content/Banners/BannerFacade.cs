using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Content.Banners.Create;
using Shop.Application.Content.Banners.Edit;
using Shop.Domain.Content.Enums;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Content.Banners.Requests;
using Shop.Presentation.Facade.Files;
using Shop.Presentation.Facade.Security;
using Shop.Query.Content.Banners.Index;
using Shop.Query.Content.Banners.Shared.DTOs;
using Shop.Query.Content.Banners.Show;

namespace Shop.Presentation.Facade.Content.Banners
{
    internal sealed class BannerFacade : IBannerFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public BannerFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> CreateBannerAsync(CreateBannerRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageContent);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateBannerCommand(request.Link, new FormFileAdapter(request.ImageName), request.BannerPosition), cancellationToken);
        }

        public async Task<OperationResult> EditBannerAsync(long bannerId, EditBannerRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageContent);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditBannerCommand(bannerId, request.Link, request.ImageName == null ? null : new FormFileAdapter(request.ImageName), request.BannerPosition), cancellationToken);
        }

        public async Task<PagedResult<BannerDto>> GetBannersAsync(int page, int take, Shop.Domain.Content.Enums.BannerPosition? position, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetBannersQuery(page, take, position), cancellationToken);
        }

        public async Task<BannerDto?> GetBannerByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetBannerByIdQuery(id), cancellationToken);
        }

    }
}
