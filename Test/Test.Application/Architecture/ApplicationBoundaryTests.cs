using Shop.Domain.Sales.Orders.Policies;
using Common.Application;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using NSubstitute;
using Shop.Application;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.ValueObject;

namespace Test.Application.Architecture
{
    public class ApplicationBoundaryTests
    {
        [Fact]
        public void All_handlers_and_validators_can_be_resolved_with_their_declared_ports()
        {
            var services = new ServiceCollection();
            var handlers = typeof(ApplicationBootstrapper).Assembly.GetTypes().Where(type => !type.IsAbstract &&
                type.GetInterfaces().Any(contract => contract.IsGenericType &&
                    contract.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))).ToArray();
            var ports = handlers.SelectMany(type => type.GetConstructors()).SelectMany(ctor => ctor.GetParameters())
                .Select(parameter => parameter.ParameterType).Where(type => type.IsInterface).Distinct().ToArray();
            foreach (var port in ports) services.AddSingleton(port, Substitute.For(new[] { port }, Array.Empty<object>()));
            services.AddSingleton(TimeProvider.System);
            services.AddSingleton(new CheckoutPolicy(new ShippingMethod("Test", 0), TimeSpan.FromMinutes(15)));
            services.AddSingleton<Microsoft.Extensions.Logging.ILoggerFactory>(Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
            using var scope = provider.CreateScope();
            foreach (var contract in handlers.SelectMany(type => type.GetInterfaces()).Where(type => type.IsGenericType &&
                type.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)).Distinct())
                Assert.NotNull(scope.ServiceProvider.GetRequiredService(contract));
            foreach (var contract in services.Select(descriptor => descriptor.ServiceType).Where(type => type.IsGenericType &&
                type.GetGenericTypeDefinition() == typeof(IValidator<>)).Distinct())
                Assert.NotEmpty(scope.ServiceProvider.GetServices(contract));
        }

        [Fact]
        public void Shared_application_has_no_provider_or_http_dependencies_in_its_public_contracts()
        {
            var assembly = typeof(IBaseCommand).Assembly;
            var references = assembly.GetReferencedAssemblies().Select(x => x.Name ?? "").ToArray();
            Assert.DoesNotContain(references, x => x.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal)
                || x.StartsWith("System.Drawing", StringComparison.Ordinal)
                || x.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal)
                || x.StartsWith("System.Security.Cryptography", StringComparison.Ordinal)
                || x.StartsWith("Shop.", StringComparison.Ordinal));
            var types = assembly.GetExportedTypes();
            Assert.DoesNotContain(types, x => x.GetMethods().Any(method => method.GetParameters()
                .Any(parameter => parameter.ParameterType.Name.StartsWith("IQueryable", StringComparison.Ordinal))));
        }

        [Fact]
        public void Application_has_no_dependency_on_persistence_query_or_presentation()
        {
            var references = typeof(ApplicationBootstrapper).Assembly.GetReferencedAssemblies().Select(x => x.Name).ToArray();
            Assert.DoesNotContain("Shop.Infrastructure", references);
            Assert.DoesNotContain("Shop.Query", references);
            Assert.DoesNotContain("Shop.Presentation.Facade", references);
            Assert.DoesNotContain(references, x => x != null && (x.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal)
                || x.StartsWith("System.Drawing", StringComparison.Ordinal)
                || x.StartsWith("System.Security.Cryptography", StringComparison.Ordinal)));
            Assert.DoesNotContain(references, x => x != null && x.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal));
        }

        [Fact]
        public void Every_concrete_command_has_a_registered_validator()
        {
            var services = new ServiceCollection();
            ApplicationBootstrapper.Init(services);
            var commands = typeof(ApplicationBootstrapper).Assembly.GetTypes().Where(type => !type.IsAbstract &&
                (typeof(IBaseCommand).IsAssignableFrom(type) || type.GetInterfaces().Any(contract => contract.IsGenericType &&
                    contract.GetGenericTypeDefinition() == typeof(IBaseCommand<>)))).ToArray();
            Assert.NotEmpty(commands);
            foreach (var command in commands)
                Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IValidator<>).MakeGenericType(command));
        }
    }
}
