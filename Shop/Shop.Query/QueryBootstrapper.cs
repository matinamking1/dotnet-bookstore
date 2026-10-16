using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shop.Query.Security;

namespace Shop.Query
{
    public static class QueryBootstrapper
    {
        public static void Init(IServiceCollection services)
        {
            services.AddLogging();
            services.TryAddSingleton(TimeProvider.System);
            services.TryAddScoped<IQueryIdentity, AnonymousQueryIdentity>();
            services.TryAddScoped<QueryAccess>();
            services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(QueryBootstrapper).Assembly));
        }
    }
}
