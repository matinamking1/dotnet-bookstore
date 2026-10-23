using Microsoft.Extensions.DependencyInjection;
using Shop.Application;
using Shop.Domain.Sales.Orders.Policies;
using Shop.Infrastructure;
using Shop.Infrastructure.Files;
using Shop.Presentation.Facade;
using Shop.Query;

namespace Shop.Config
{
    public static class ShopBootstrapper
    {
        public static void RegisterShopDependency(this IServiceCollection services, string connectionString,
            CheckoutPolicy checkoutPolicy, LocalFileStorageOptions files)
        {
            ApplicationBootstrapper.Init(services);
            InfrastructureBootstrapper.Init(services, connectionString, checkoutPolicy, files);
            QueryBootstrapper.Init(services);
            FacadeBootstrapper.Init(services);
        }
    }
}
