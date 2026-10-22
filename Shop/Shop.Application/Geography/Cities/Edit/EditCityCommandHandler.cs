using Common.Application;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Domain.Geography.Cities.Services;

namespace Shop.Application.Geography.Cities.Edit
{
    public class EditCityCommandHandler : IBaseCommandHandler<EditCityCommand>
    {
        private readonly ICityRepository _cityRepository;
        private readonly ICityDomainService _cityDomainService;

        public EditCityCommandHandler(ICityRepository cityRepository, ICityDomainService cityDomainService)
        {
            _cityRepository = cityRepository;
            _cityDomainService = cityDomainService;
        }

        public async Task<OperationResult> Handle(EditCityCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var city = await _cityRepository.GetTracking(request.CityId, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            if (city == null)
            {
                return OperationResult.NotFound();
            }

            city.Edit(request.Name, request.StateId, _cityDomainService);

            cancellationToken.ThrowIfCancellationRequested();

            await _cityRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}