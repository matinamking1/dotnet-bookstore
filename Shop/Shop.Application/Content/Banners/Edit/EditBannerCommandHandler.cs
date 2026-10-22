using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Content.Repository;

namespace Shop.Application.Content.Banners.Edit
{
    public class EditBannerCommandHandler : IBaseCommandHandler<EditBannerCommand>
    {
        private readonly IBannerRepository _bannerRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public EditBannerCommandHandler(IBannerRepository bannerRepository, IFileStorage fileStorage,
            IFileContentValidator fileContentValidator)
        {
            _bannerRepository = bannerRepository;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(EditBannerCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var entity = await _bannerRepository.GetTracking(request.BannerId, cancellationToken);
            if (entity == null) return OperationResult.NotFound();

            cancellationToken.ThrowIfCancellationRequested();

            async Task Persist(string imageName)
            {
                cancellationToken.ThrowIfCancellationRequested();
                entity.Edit(request.Link, imageName, request.BannerPosition);
                cancellationToken.ThrowIfCancellationRequested();
                await _bannerRepository.Save(cancellationToken);
            }

            if (request.ImageName == null) await Persist(entity.ImageName);
            else
                await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.ImageName,
                    StorageAreas.Banners,
                    Persist, entity.ImageName, cancellationToken);
            return OperationResult.Success();
        }
    }
}