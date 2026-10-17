using Microsoft.Extensions.DependencyInjection;
using Shop.Application;
using Shop.Infrastructure;

namespace Shop.Config
{
    public static class ShopBootstrapper
    {
        public static void RegisterShopDependency(this IServiceCollection services, string connectionString)
        {
            //InfrastructureBootstrapper.Init(services, connectionString);
            //ApplicationBootstrapper.Init(services);
        }
    }
}