using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Marketplace.Sellers.Requests;
using Shop.Query.Marketplace.Sellers.Profile.Show.DTOs;
using Shop.Query.Marketplace.Sellers.Shared.DTOs;

namespace Shop.Presentation.Facade.Marketplace.Sellers
{
    public interface ISellerFacade
    {
        Task<OperationResult> ChangeSellerStatusAsync(long sellerId, ChangeSellerStatusRequest request, CancellationToken cancellationToken);
        Task<OperationResult> CreateSellerAsync(CreateSellerRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditSellerAsync(EditSellerRequest request, CancellationToken cancellationToken);
        Task<PagedResult<SellerSummaryDto>> GetSellersAsync(int page, int take, CancellationToken cancellationToken);
        Task<SellerSummaryDto?> GetSellerByIdAsync(long sellerId, CancellationToken cancellationToken);
        Task<SellerProfileDto?> GetSellerProfileAsync(CancellationToken cancellationToken);
    }
}
