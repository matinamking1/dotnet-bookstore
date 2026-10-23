using Microsoft.Extensions.DependencyInjection;
using Shop.Application;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Domain.Sales.Orders.Policies;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Infrastructure;
using Shop.Infrastructure.Files;

namespace Test.Infrastructure.DependencyInjection
{
    public class DomainServiceCompositionTests
    {
        private static readonly Type[] Contracts =
        {
            typeof(IAuthorDomainService), typeof(IBookDomainService), typeof(ICategoryDomainService),
            typeof(IUserDomainService), typeof(ICityDomainService), typeof(IRoleDomainService),
            typeof(ISellerDomainService)
        };

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Init_InEitherOrder_ResolvesOnlyScopedApplicationServices(bool applicationFirst)
        {
            //Arrange
            var services = new ServiceCollection();

            //Acct
            if (applicationFirst) ApplicationBootstrapper.InitDomainServices(services);
            RegisterInfrastructure(services);
            if (!applicationFirst) ApplicationBootstrapper.InitDomainServices(services);
            ApplicationBootstrapper.InitDomainServices(services);
            using var provider = services.BuildServiceProvider(new ServiceProviderOptions
                { ValidateScopes = true, ValidateOnBuild = true });
            using var first = provider.CreateScope();
            using var second = provider.CreateScope();

            //Assert
            foreach (var contract in Contracts)
            {
                var descriptor = Assert.Single(services, item => item.ServiceType == contract);
                Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
                var instance = first.ServiceProvider.GetRequiredService(contract);
                Assert.Same(typeof(ApplicationBootstrapper).Assembly, instance.GetType().Assembly);
                Assert.Same(instance, first.ServiceProvider.GetRequiredService(contract));
                Assert.NotSame(instance, second.ServiceProvider.GetRequiredService(contract));
            }
        }

        [Fact]
        public void Init_InfrastructureAlone_DoesNotRegisterDomainServices()
        {
            //Arrange
            var services = new ServiceCollection();

            //Acct
            RegisterInfrastructure(services);

            //Assert
            Assert.DoesNotContain(services, descriptor => Contracts.Contains(descriptor.ServiceType));
        }

        private static void RegisterInfrastructure(IServiceCollection services) =>
            InfrastructureBootstrapper.Init(services,
                "Server=(localdb)\\MSSQLLocalDB;Database=RegistrationOnly;Integrated Security=true",
                new CheckoutPolicy(new ShippingMethod("Post", 100), TimeSpan.FromMinutes(15)),
                new LocalFileStorageOptions(Path.GetTempPath(),
                    new Dictionary<string, string> { ["files"] = "registration-files" }));
    }
}
