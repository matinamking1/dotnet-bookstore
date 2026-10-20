using Common.Application.Files;
using Common.Application.Security;
using Common.Domain.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Customers.Wallets.Repository;
using Shop.Domain.Geography.States;
using Shop.Domain.Geography.States.Repository;
using Shop.Domain.Sales.Orders.Policies;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Infrastructure;
using Shop.Infrastructure.Files;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.Ef;

namespace Test.Infrastructure.DependencyInjection
{
    public class InfrastructureRegistrationTests
    {
        private const string ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=RegistrationOnly;Integrated Security=true";

        private static CheckoutPolicy Policy() => new(new ShippingMethod("Post", 100), TimeSpan.FromMinutes(15));

        [Fact]
        public async Task Every_registered_adapter_resolves_and_repository_staging_uses_the_scoped_context()
        {
            var services = new ServiceCollection();
            var clock = new TestClock();
            services.AddSingleton<TimeProvider>(clock);
            InfrastructureBootstrapper.Init(services, ConnectionString, Policy(),
                new LocalFileStorageOptions(Path.GetTempPath(), new Dictionary<string, string> { ["files"] = "registration-files" }));
            await using var provider = services.BuildServiceProvider(new ServiceProviderOptions
                { ValidateOnBuild = true, ValidateScopes = true });
            using var first = provider.CreateScope();
            using var second = provider.CreateScope();
            Assert.Same(clock, first.ServiceProvider.GetRequiredService<TimeProvider>());
            var repositoryContracts = typeof(IWalletAccountRepository).Assembly.GetTypes()
                .Where(type => type.IsInterface && type.GetInterfaces().Any(parent =>
                    parent.IsGenericType && parent.GetGenericTypeDefinition() == typeof(IBaseRepository<>)))
                .ToArray();
            Assert.NotEmpty(repositoryContracts);
            foreach (var contract in repositoryContracts)
            {
                var repository = first.ServiceProvider.GetRequiredService(contract);
                Assert.Same(repository, first.ServiceProvider.GetRequiredService(contract));
                Assert.NotSame(repository, second.ServiceProvider.GetRequiredService(contract));
            }
            foreach (var descriptor in services.Where(x => x.ServiceType.Assembly == typeof(IBookDomainService).Assembly))
                Assert.NotNull(first.ServiceProvider.GetRequiredService(descriptor.ServiceType));
            Assert.NotNull(first.ServiceProvider.GetRequiredService<IFileStorage>());
            Assert.NotNull(first.ServiceProvider.GetRequiredService<IFileContentValidator>());
            Assert.NotNull(first.ServiceProvider.GetRequiredService<IPasswordHasher>());
            using var connection = first.ServiceProvider.GetRequiredService<DapperContext>().CreateConnection();
            Assert.Equal(System.Data.ConnectionState.Closed, connection.State);

            var context = first.ServiceProvider.GetRequiredService<ShopContext>();
            var state = new State("Staged only");
            await first.ServiceProvider.GetRequiredService<IStateRepository>().AddAsync(state);
            Assert.Equal(EntityState.Added, context.Entry(state).State);
            Assert.Empty(second.ServiceProvider.GetRequiredService<ShopContext>().ChangeTracker.Entries());
            Assert.False(context.Database.HasPendingModelChanges());
        }

        [Fact]
        public void Invalid_registration_arguments_fail_before_services_are_registered()
        {
            var services = new ServiceCollection();
            Assert.Throws<ArgumentException>(() => InfrastructureBootstrapper.Init(services, "", Policy()));
            Assert.Empty(services);
        }

        private sealed class TestClock : TimeProvider { }
    }
}
