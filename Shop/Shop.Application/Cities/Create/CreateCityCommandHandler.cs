using Common.Application;
using Shop.Domain.CityAgg;
using Shop.Domain.CityAgg.Repository;
using Shop.Domain.CityAgg.Services;

namespace Shop.Application.Cities.Create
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
            var city = new City(request.Name, request.StateId, _cityDomainService);

            _cityRepository.Add(city);

            await _cityRepository.Save();

            return OperationResult.Success();
        }
    }
}