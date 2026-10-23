using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Services;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Identity.Roles.Show;
using Test.Query.Support;

namespace Test.Query.Identity.Roles.Show
{
    public class GetRoleByIdQueryTests : IAsyncLifetime
    {
        private readonly SqlTestDatabase _database = new();
        public Task InitializeAsync() => _database.InitializeAsync();
        public Task DisposeAsync() => _database.DisposeAsync();

        [SqlServerTheory]
        [InlineData(0)]
        [InlineData(2)]
        public async Task Handle_WhenRoleExists_MapsRoleAndOrderedPermissions(int count)
        {
            //Arrange
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var role = new Role("Dapper role", scope.ServiceProvider.GetRequiredService<IRoleDomainService>());
            var permissions = Enum.GetValues<Permission>().Take(count).OrderBy(value => value).ToArray();
            if (count > 0) role.AddPermissions(permissions.Reverse().Select(value => new RolePermission(value)).ToList());
            context.Add(role);
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(new GetRoleByIdQuery(role.Id));

            //Assert
            Assert.NotNull(result);
            Assert.Equal(role.Id, result.Id);
            Assert.Equal(role.Title, result.Title);
            Assert.Equal(permissions, result.Permissions);
            Assert.Empty(context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Handle_WhenRoleMissing_ReturnsNull()
        {
            //Arrange
            using var scope = _database.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new GetRoleByIdQuery(long.MaxValue));

            //Assert
            Assert.Null(result);
        }
    }
}
