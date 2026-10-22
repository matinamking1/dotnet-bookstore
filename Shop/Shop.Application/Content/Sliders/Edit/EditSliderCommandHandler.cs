using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Content.Repository;

namespace Shop.Application.Content.Sliders.Edit
{
    public class EditSliderCommandHandler : IBaseCommandHandler<EditSliderCommand>
    {
        private readonly ISliderRepository _sliderRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public EditSliderCommandHandler(ISliderRepository sliderRepository, IFileStorage fileStorage,
            IFileContentValidator fileContentValidator)
        {
            _sliderRepository = sliderRepository;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(EditSliderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var entity = await _sliderRepository.GetTracking(request.SliderId, cancellationToken);
            if (entity == null) return OperationResult.NotFound();

            cancellationToken.ThrowIfCancellationRequested();

            async Task Persist(string imageName)
            {
                cancellationToken.ThrowIfCancellationRequested();
                entity.Edit(request.Title, request.Link, imageName);
                cancellationToken.ThrowIfCancellationRequested();
                await _sliderRepository.Save(cancellationToken);
            }

            if (request.ImageName == null) await Persist(entity.ImageName);
            else
                await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.ImageName,
                    StorageAreas.Sliders,
                    Persist, entity.ImageName, cancellationToken);
            return OperationResult.Success();
        }
    }
}