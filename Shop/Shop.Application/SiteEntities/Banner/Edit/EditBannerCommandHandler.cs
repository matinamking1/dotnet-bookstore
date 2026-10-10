using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.SiteEntity.Repository;

namespace Shop.Application.SiteEntities.Banner.Edit
{
    public class EditBannerCommandHandler : IBaseCommandHandler<EditBannerCommand>
    {
        private readonly IBannerRepository _bannerRepository;
        private readonly ILocalFileService _localFileService;

        public EditBannerCommandHandler(IBannerRepository bannerRepository, ILocalFileService localFileService)
        {
            _bannerRepository = bannerRepository;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(EditBannerCommand request, CancellationToken cancellationToken)
        {
            var banner = await _bannerRepository.GetTracking(request.BannerId);

            if (banner == null)
            {
                return OperationResult.NotFound();
            }

            var imageName = banner.ImageName;
            var oldImage = "";

            if (request.ImageName != null)
            {
                oldImage = imageName;
                imageName = await _localFileService.SaveFileAndGenerateName(request.ImageName,
                    Directories.BannerImages);
            }

            banner.Edit(request.Link, imageName, request.BannerPosition);

            await _bannerRepository.Save();

            if (!string.IsNullOrWhiteSpace(oldImage))
            {
                _localFileService.DeleteFile(Directories.BannerImages, oldImage);
            }

            return OperationResult.Success();
        }
    }
}