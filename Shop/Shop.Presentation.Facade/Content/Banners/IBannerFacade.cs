using Common.Application;
using Common.Query.Pagination;
using Shop.Domain.Content.Enums;
using Shop.Presentation.Facade.Content.Banners.Requests;
using Shop.Query.Content.Banners.Shared.DTOs;

namespace Shop.Presentation.Facade.Content.Banners
{
    public interface IBannerFacade
    {
        Task<OperationResult> CreateBannerAsync(CreateBannerRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditBannerAsync(long bannerId, EditBannerRequest request, CancellationToken cancellationToken);
        Task<PagedResult<BannerDto>> GetBannersAsync(int page, int take, Shop.Domain.Content.Enums.BannerPosition? position, CancellationToken cancellationToken);
        Task<BannerDto?> GetBannerByIdAsync(long id, CancellationToken cancellationToken);
    }
}
