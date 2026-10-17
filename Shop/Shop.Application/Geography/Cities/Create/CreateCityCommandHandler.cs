using Common.Application;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Domain.Geography.Cities.Services;

namespace Shop.Application.Geography.Cities.Create
{
    public class CreateCityCommandHandler : IBaseCommandHandler<CreateCityCommand>
    {
        private readonly ICityRepository _cityRepository;
        private readonly ICityDomainService _cityDomainService;

        public CreateCityCommandHandler(ICityRepository cityRepository, ICityDomainService cityDomainService)
        {
            _cityRepository = cityRepository;
            _cityDomainService = cityDomainService;
        }

        public async Task<OperationResult> Handle(CreateCityCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var city = new City(request.Name, request.StateId, _cityDomainService);

            _cityRepository.Add(city);

            cancellationToken.ThrowIfCancellationRequested();

            await _cityRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}