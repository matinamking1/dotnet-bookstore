using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Marketplace.Sellers.ChangeStatus;
using Shop.Application.Marketplace.Sellers.Create;
using Shop.Application.Marketplace.Sellers.Edit;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Marketplace.Sellers.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Marketplace.Sellers.Index;
using Shop.Query.Marketplace.Sellers.Profile.Show;
using Shop.Query.Marketplace.Sellers.Profile.Show.DTOs;
using Shop.Query.Marketplace.Sellers.Shared.DTOs;
using Shop.Query.Marketplace.Sellers.Show;

namespace Shop.Presentation.Facade.Marketplace.Sellers
{
    internal sealed class SellerFacade : ISellerFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public SellerFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> ChangeSellerStatusAsync(long sellerId, ChangeSellerStatusRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageSellers);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new ChangeSellerStatusCommand(sellerId, request.Status), cancellationToken);
        }

        public async Task<OperationResult> CreateSellerAsync(CreateSellerRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateSellerCommand(_actor.RequireUserId(), request.ShopName, request.NationalCode), cancellationToken);
        }

        public async Task<OperationResult> EditSellerAsync(EditSellerRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireSellerId();
            ArgumentNullException.ThrowIfNull(request);
            var profile = await _sender.Send(new Shop.Query.Marketplace.Sellers.Profile.Show.GetSellerProfileQuery(_actor.RequireSellerId()), cancellationToken);
            if (profile == null) return OperationResult.NotFound();
            return await _sender.Send(new EditSellerCommand(_actor.RequireSellerId(), _actor.RequireUserId(), request.ShopName, request.NationalCode, profile.Status), cancellationToken);
        }

        public async Task<PagedResult<SellerSummaryDto>> GetSellersAsync(int page, int take, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetSellersQuery(page, take), cancellationToken);
        }

        public async Task<SellerSummaryDto?> GetSellerByIdAsync(long sellerId, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetSellerByIdQuery(sellerId), cancellationToken);
        }

        public async Task<SellerProfileDto?> GetSellerProfileAsync(CancellationToken cancellationToken)
        {
            _actor.RequireSellerId();
            return await _sender.Send(new GetSellerProfileQuery(_actor.RequireSellerId()), cancellationToken);
        }

    }
}
