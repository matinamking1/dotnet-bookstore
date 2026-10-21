using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Content.Repository;

namespace Shop.Application.Content.Sliders.Create
{
    public class CreateSliderCommandHandler : IBaseCommandHandler<CreateSliderCommand>
    {
        private readonly ISliderRepository _sliderRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public CreateSliderCommandHandler(ISliderRepository sliderRepository, IFileStorage fileStorage,
            IFileContentValidator fileContentValidator)
        {
            _sliderRepository = sliderRepository;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(CreateSliderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.ImageName,
                StorageAreas.Sliders,
                async name =>
                {
                    var entity = new Shop.Domain.Content.Slider(request.Title, request.Link, name);
                    _sliderRepository.Add(entity);
                    cancellationToken.ThrowIfCancellationRequested();
                    await _sliderRepository.Save(cancellationToken);
                }, null, cancellationToken);
            return OperationResult.Success();
        }
    }
}