using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Content.Repository;

namespace Shop.Application.Content.Banners.Create
{
    public class CreateBannerCommandHandler : IBaseCommandHandler<CreateBannerCommand>
    {
        private readonly IBannerRepository _bannerRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public CreateBannerCommandHandler(IBannerRepository bannerRepository, IFileStorage fileStorage,
            IFileContentValidator fileContentValidator)
        {
            _bannerRepository = bannerRepository;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(CreateBannerCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.ImageName,
                StorageAreas.Banners,
                async name =>
                {
                    var entity = new Shop.Domain.Content.Banner(request.Link, name, request.BannerPosition);
                    _bannerRepository.Add(entity);
                    cancellationToken.ThrowIfCancellationRequested();
                    await _bannerRepository.Save(cancellationToken);
                }, null, cancellationToken);
            return OperationResult.Success();
        }
    }
}