using Microsoft.Extensions.DependencyInjection;

namespace Shop.Query
{
    public static class QueryBootstrapper
    {
        public static void Init(IServiceCollection services) =>
            services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(QueryBootstrapper).Assembly));
    }
}
