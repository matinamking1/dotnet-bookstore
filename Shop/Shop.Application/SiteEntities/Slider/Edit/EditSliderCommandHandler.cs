using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.SiteEntity.Repository;

namespace Shop.Application.SiteEntities.Slider.Edit
{
    public class EditSliderCommandHandler : IBaseCommandHandler<EditSliderCommand>
    {
        private readonly ISliderRepository _sliderRepository;
        private readonly ILocalFileService _localFileService;

        public EditSliderCommandHandler(ISliderRepository sliderRepository, ILocalFileService localFileService)
        {
            _sliderRepository = sliderRepository;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(EditSliderCommand request, CancellationToken cancellationToken)
        {
            var slider = await _sliderRepository.GetTracking(request.SliderId);

            if (slider == null)
            {
                return OperationResult.NotFound();
            }

            var imageName = slider.ImageName;
            var oldImage = "";

            if (request.ImageName != null)
            {
                oldImage = imageName;
                imageName = await _localFileService.SaveFileAndGenerateName(request.ImageName,
                    Directories.SliderImages);
            }

            slider.Edit(request.Title, request.Link, imageName);

            await _sliderRepository.Save();

            if (string.IsNullOrWhiteSpace(oldImage))
            {
                _localFileService.DeleteFile(Directories.SliderImages, oldImage);
            }

            return OperationResult.Success();
        }
    }
}