using Shop.Domain.Catalog.Authors.Services;
using Shop.Application.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books.Services;
using Shop.Application.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Application.Catalog.Categories.Services;
using Shop.Domain.Customers.Users.Services;
using Shop.Application.Customers.Users.Services;
using Shop.Domain.Geography.Cities.Services;
using Shop.Application.Geography.Cities.Services;
using Shop.Domain.Identity.Roles.Services;
using Shop.Application.Identity.Roles.Services;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Application.Marketplace.Sellers.Services;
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
            InitDomainServices(services);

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

        public static void InitDomainServices(IServiceCollection services)
        {
            ArgumentNullException.ThrowIfNull(services);
            services.TryAddScoped<IAuthorDomainService, AuthorDomainService>();
            services.TryAddScoped<IBookDomainService, BookDomainService>();
            services.TryAddScoped<ICategoryDomainService, CategoryDomainService>();
            services.TryAddScoped<IUserDomainService, UserDomainService>();
            services.TryAddScoped<ICityDomainService, CityDomainService>();
            services.TryAddScoped<IRoleDomainService, RoleDomainService>();
            services.TryAddScoped<ISellerDomainService, SellerDomainService>();

        }
    }
}
