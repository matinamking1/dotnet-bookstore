using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Identity.Roles.Edit;
using Shop.Domain.Identity.Roles;
using Test.Application.Identity.Roles.Support;

namespace Test.Application.Identity.Roles.Edit
{
    public class EditRoleCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditRoleCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditRoleCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeDependencies(EditRoleCommand command, string property)
        {
            //Arrange
            var context = new RoleCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Roles.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [MemberData(nameof(EditRoleCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditRoleCommandValidatorTests))]
        public async Task Send_WhenValid_SavesNormalizedTitleAndPermissions(EditRoleCommand command)
        {
            //Arrange
            var context = new RoleCommandTestContext();
            var role = context.ExistingRole(command.RoleId);
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = role ?? throw new InvalidOperationException("Role not saved.");
            saved.Title.Should().Be(command.Title.Trim());
            saved.RolePermissions.Select(permission => permission.Permission).Should().Equal(command.Permission);
            await context.Roles.Received(1).Save(source.Token);
            await context.Roles.Received(1).GetTracking(command.RoleId, source.Token);
            await context.Roles.DidNotReceive().AddAsync(Arg.Any<Role>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Send_WhenTitleDuplicate_RejectsWithoutSaving()
        {
            //Arrange
            var context = new RoleCommandTestContext();
            context.ExistingRole();
            context.Domain.TitleIsExist("Librarian").Returns(true);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            Func<Task> action = () =>
                scope.ServiceProvider.GetRequiredService<IMediator>().Send(new RoleCommandInput().Edit());

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Send_WhenRoleMissing_ReturnsNotFound()
        {
            //Arrange
            var context = new RoleCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new RoleCommandInput().Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}