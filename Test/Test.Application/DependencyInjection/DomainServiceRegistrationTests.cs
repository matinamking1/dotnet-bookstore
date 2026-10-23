using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application;
using Shop.Domain.Geography.States.Repository;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Test.Application.DependencyInjection
{
    public class DomainServiceRegistrationTests
    {
        [Theory]
        [InlineData(typeof(IAuthorDomainService))]
        [InlineData(typeof(IBookDomainService))]
        [InlineData(typeof(ICategoryDomainService))]
        [InlineData(typeof(IUserDomainService))]
        [InlineData(typeof(ICityDomainService))]
        [InlineData(typeof(IRoleDomainService))]
        [InlineData(typeof(ISellerDomainService))]
        public void Init_WhenCustomServiceAlreadyRegistered_PreservesRegistration(Type contract)
        {
            //Arrange
            var services = new ServiceCollection();
            var custom = Substitute.For(new[] { contract }, Array.Empty<object>());
            services.AddSingleton(contract, custom);

            //Acct
            ApplicationBootstrapper.Init(services);
            using var provider = services.BuildServiceProvider();

            //Assert
            provider.GetRequiredService(contract).Should().BeSameAs(custom);
            services.Count(descriptor => descriptor.ServiceType == contract).Should().Be(1);
        }

        [Theory]
        [InlineData(typeof(IAuthorDomainService))]
        [InlineData(typeof(IBookDomainService))]
        [InlineData(typeof(ICategoryDomainService))]
        [InlineData(typeof(IUserDomainService))]
        [InlineData(typeof(ICityDomainService))]
        [InlineData(typeof(IRoleDomainService))]
        [InlineData(typeof(ISellerDomainService))]
        public void Init_WhenCalledTwice_RegistersOneScopedApplicationService(Type contract)
        {
            //Arrange
            var services = new ServiceCollection();
            services.AddScoped(_ => Substitute.For<IAuthorRepository>());
            services.AddScoped(_ => Substitute.For<IBookRepository>());
            services.AddScoped(_ => Substitute.For<ICategoryRepository>());
            services.AddScoped(_ => Substitute.For<IUserRepository>());
            services.AddScoped(_ => Substitute.For<ICityRepository>());
            services.AddScoped(_ => Substitute.For<IRoleRepository>());
            services.AddScoped(_ => Substitute.For<ISellerRepository>());
            services.AddScoped(_ => Substitute.For<IStateRepository>());

            //Acct
            ApplicationBootstrapper.Init(services);
            ApplicationBootstrapper.Init(services);
            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var first = provider.CreateScope();
            using var second = provider.CreateScope();
            var instance = first.ServiceProvider.GetRequiredService(contract);

            //Assert
            services.Where(descriptor => descriptor.ServiceType == contract).Should().ContainSingle()
                .Which.Lifetime.Should().Be(ServiceLifetime.Scoped);
            instance.GetType().Assembly.Should().BeSameAs(typeof(ApplicationBootstrapper).Assembly);
            instance.Should().BeSameAs(first.ServiceProvider.GetRequiredService(contract));
            instance.Should().NotBeSameAs(second.ServiceProvider.GetRequiredService(contract));
        }
    }
}