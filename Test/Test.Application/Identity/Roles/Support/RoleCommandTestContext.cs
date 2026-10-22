using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Identity.Roles.Create;
using Shop.Application.Identity.Roles.Edit;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Identity.Roles.Services;

namespace Test.Application.Identity.Roles.Support
{
    internal sealed class RoleCommandTestContext
    {
        public IRoleRepository Roles { get; } = Substitute.For<IRoleRepository>();
        public IRoleDomainService Domain { get; } = Substitute.For<IRoleDomainService>();
        public CreateRoleCommandHandler CreateHandler() => new(Roles, Domain);
        public EditRoleCommandHandler EditHandler() => new(Roles, Domain);

        public Role ExistingRole(long id = 42)
        {
            var role = new Role("Original", new List<RolePermission> { new(Permission.ManageOrders) }, Domain);
            var identity = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Identity is missing.");
            identity.SetValue(role, id);
            Roles.GetTracking(id, Arg.Any<CancellationToken>()).Returns(role);
            Domain.ClearReceivedCalls();
            return role;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Roles);
            services.AddSingleton(Domain);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}