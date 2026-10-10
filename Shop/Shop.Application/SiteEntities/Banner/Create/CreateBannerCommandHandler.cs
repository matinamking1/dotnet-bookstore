using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.SiteEntity.Repository;

namespace Shop.Application.SiteEntities.Banner.Create
{
    public class CreateBannerCommandHandler : IBaseCommandHandler<CreateBannerCommand>
    {
        private readonly IBannerRepository _bannerRepository;
        private readonly ILocalFileService _localFileService;

        public CreateBannerCommandHandler(IBannerRepository bannerRepository, ILocalFileService localFileService)
        {
            _bannerRepository = bannerRepository;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(CreateBannerCommand request, CancellationToken cancellationToken)
        {
            var imageName =
                await _localFileService.SaveFileAndGenerateName(request.ImageName, Directories.BannerImages);

            var banner = new Domain.SiteEntity.Banner(request.Link, imageName, request.BannerPosition);

            _bannerRepository.Add(banner);
            await _bannerRepository.Save();

            return OperationResult.Success();
        }
    }
}