using NSubstitute;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Services;

namespace Test.Domain.Domain.Geography.Cities.Builder
{
    internal sealed class CityBuilder
    {
        private readonly ICityDomainService _service = Substitute.For<ICityDomainService>();
        private string _name = "Test City";
        private long _stateId = 1;

        public CityBuilder()
        {
            _service.CityIsValidForState(Arg.Any<long>(), Arg.Any<string>(), Arg.Any<long>()).Returns(true);
        }

        public CityBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public CityBuilder SetStateId(long stateId)
        {
            _stateId = stateId;
            return this;
        }

        public CityBuilder SetServiceCityIsValidForState(bool isValid)
        {
            _service.CityIsValidForState(Arg.Any<long>(), Arg.Any<string>(), Arg.Any<long>()).Returns(isValid);
            return this;
        }

        public City Build()
        {
            return new City(_name, _stateId, _service);
        }
    }
}