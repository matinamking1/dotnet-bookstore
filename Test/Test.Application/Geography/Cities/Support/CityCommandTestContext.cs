using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Geography.Cities.Create;
using Shop.Application.Geography.Cities.Edit;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Domain.Geography.Cities.Services;

namespace Test.Application.Geography.Cities.Support
{
    internal sealed class CityCommandTestContext
    {
        public ICityRepository Cities { get; } = Substitute.For<ICityRepository>();
        public ICityDomainService Domain { get; } = Substitute.For<ICityDomainService>();

        public CityCommandTestContext() =>
            Domain.CityIsValidForState(Arg.Any<long>(), Arg.Any<string>(), Arg.Any<long>()).Returns(true);

        public CreateCityCommandHandler CreateHandler() => new(Cities, Domain);
        public EditCityCommandHandler EditHandler() => new(Cities, Domain);

        public City ExistingCity(long id = 42)
        {
            var city = new City("Original", 1, Domain);
            var identity = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Identity is missing.");
            identity.SetValue(city, id);
            Cities.GetTracking(id, Arg.Any<CancellationToken>()).Returns(city);
            Domain.ClearReceivedCalls();
            return city;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Cities);
            services.AddSingleton(Domain);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}