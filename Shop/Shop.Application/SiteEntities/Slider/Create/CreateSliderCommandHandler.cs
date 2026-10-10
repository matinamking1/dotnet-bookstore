using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.SiteEntity.Repository;

namespace Shop.Application.SiteEntities.Slider.Create
{
    public class CreateSliderCommandHandler : IBaseCommandHandler<CreateSliderCommand>
    {
        private readonly ISliderRepository _sliderRepository;
        private readonly ILocalFileService _localFileService;

        public CreateSliderCommandHandler(ISliderRepository sliderRepository, ILocalFileService localFileService)
        {
            _sliderRepository = sliderRepository;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(CreateSliderCommand request, CancellationToken cancellationToken)
        {
            var imageName =
                await _localFileService.SaveFileAndGenerateName(request.ImageName, Directories.SliderImages);

            var slider = new Domain.SiteEntity.Slider(request.Title, request.Link, imageName);

            _sliderRepository.Add(slider);
            await _sliderRepository.Save();

            return OperationResult.Success();
        }
    }
}