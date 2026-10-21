using Common.Application;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Shop.Application
{
    public static class ApplicationBootstrapper
    {
        public static void Init(IServiceCollection services)
        {
            CommonBootstrapper.Init(services);
            services.AddMediatR(config =>
                config.RegisterServicesFromAssembly(typeof(ApplicationBootstrapper).Assembly));
            foreach (var type in typeof(ApplicationBootstrapper).Assembly.GetTypes()
                         .Where(x => !x.IsAbstract && !x.IsInterface))
            {
                foreach (var contract in type.GetInterfaces().Where(x => x.IsGenericType &&
                                                                         x.GetGenericTypeDefinition() ==
                                                                         typeof(IValidator<>)))
                    services.TryAddEnumerable(ServiceDescriptor.Transient(contract, type));
            }
        }
    }
}