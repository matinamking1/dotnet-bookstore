using System.Linq.Expressions;
using Common.Application;
using FluentValidation.TestHelper;
using NSubstitute;
using Shop.Application.Customers.Users.SetRoles;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Repository;

namespace Test.Application.Customers.Users.SetRoles
{
    public sealed class SetUserRolesTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenRolesChecked_MutatesAndSavesOnlyIfEveryRoleExists(bool exists)
        {
            //Arrange
            var users = Substitute.For<IUserRepository>();
            var roles = Substitute.For<IRoleRepository>();
            var user = User.Register("user@example.test", "hash", Substitute.For<IUserDomainService>());
            users.GetTracking(7, Arg.Any<CancellationToken>()).Returns(user);
            roles.ExistsAsync(Arg.Any<Expression<Func<Role, bool>>>(), Arg.Any<CancellationToken>()).Returns(exists);
            var handler = new SetUserRolesCommandHandler(users, roles);
            using var source = new CancellationTokenSource();

            //Acct
            var result = await handler.Handle(new SetUserRolesCommand(7, new[] { 42L }), source.Token);

            //Assert
            Assert.Equal(exists ? OperationResultStatus.Success : OperationResultStatus.NotFound, result.Status);
            Assert.Equal(exists ? 1 : 0, user.Version);
            if (exists)
            {
                Assert.Equal(42, Assert.Single(user.Roles).RoleId);
                await users.Received(1).Save(source.Token);
            }
            else
            {
                Assert.Empty(user.Roles);
                await users.DidNotReceive().Save(Arg.Any<CancellationToken>());
            }
            await roles.Received(1).ExistsAsync(Arg.Any<Expression<Func<Role, bool>>>(), source.Token);
        }

        [Fact]
        public void Validate_WhenIdsInvalid_RejectsDuplicateAndNonpositiveRoles()
        {
            //Arrange
            var validator = new SetUserRolesCommandValidator();

            //Acct
            var duplicate = validator.TestValidate(new SetUserRolesCommand(7, new[] { 1L, 1L }));
            var invalid = validator.TestValidate(new SetUserRolesCommand(0, new[] { 0L }));

            //Assert
            Assert.False(duplicate.IsValid);
            Assert.False(invalid.IsValid);
        }
    }
}
