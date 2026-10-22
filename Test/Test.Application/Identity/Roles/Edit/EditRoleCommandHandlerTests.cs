using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Identity.Roles.Edit;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Test.Application.Identity.Roles.Support;

namespace Test.Application.Identity.Roles.Edit
{
    public class EditRoleCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditRoleCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditRoleCommandValidatorTests))]
        public async Task Handle_WhenValid_SavesTitleAndReplacesPermissions(EditRoleCommand command)
        {
            //Arrange
            var context = new RoleCommandTestContext();
            var role = context.ExistingRole(command.RoleId);
            using var source = new CancellationTokenSource();
            context.Roles.Save(source.Token).Returns(_ =>
            {
                var pending = role ?? throw new InvalidOperationException("Role not added.");
                pending.Title.Should().Be(command.Title.Trim());
                pending.RolePermissions.Select(permission => permission.Permission).Should().Equal(command.Permission);
                return Task.FromResult(1L);
            });

            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = role ?? throw new InvalidOperationException("Role not saved.");
            saved.Title.Should().Be(command.Title.Trim());
            saved.RolePermissions.Select(permission => permission.Permission).Should().Equal(command.Permission);
            saved.RolePermissions.Should().OnlyContain(permission => permission.RoleId == saved.Id);
            context.Domain.Received(1).TitleIsExist(command.Title.Trim());
            await context.Roles.Received(1).GetTracking(command.RoleId, source.Token);
            await context.Roles.DidNotReceive().AddAsync(Arg.Any<Role>(), Arg.Any<CancellationToken>());
            await context.Roles.Received(1).Save(source.Token);

            //Acct
            command.Permission.Clear();

            //Assert
            saved.RolePermissions.Should().NotBeEmpty();
        }

        public static IEnumerable<object[]> DomainInvalidCommands() => EditRoleCommandValidatorTests.InvalidCommands()
            .Where(row => (string)row[1] != "RoleId" && (((EditRoleCommand)row[0]).Permission == null ||
                                                         ((EditRoleCommand)row[0]).Permission.Count > 0));

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainRejects_DoesNotSaveOrPartiallyEdit(EditRoleCommand command, string property)
        {
            //Arrange
            var context = new RoleCommandTestContext();
            var role = context.ExistingRole();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

            //Assert
            if (command.Permission == null)
                await action.Should().ThrowExactlyAsync<NullOrEmptyDomainException>();
            else
                await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            role.Title.Should().Be("Original");
            role.RolePermissions.Select(permission => permission.Permission).Should().Equal(Permission.ManageOrders);
            await context.Roles.DidNotReceive().AddAsync(Arg.Any<Role>(), Arg.Any<CancellationToken>());
            await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenTitleDuplicate_DoesNotSaveOrReplacePermissions()
        {
            //Arrange
            var context = new RoleCommandTestContext();
            var role = context.ExistingRole();
            context.Domain.TitleIsExist("Librarian").Returns(true);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new RoleCommandInput().Edit(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            role.Title.Should().Be("Original");
            role.RolePermissions.Select(permission => permission.Permission).Should().Equal(Permission.ManageOrders);
            await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledInitially_DoesNotCallDependencies()
        {
            //Arrange
            var context = new RoleCommandTestContext();
            using var source = new CancellationTokenSource();
            source.Cancel();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new RoleCommandInput().Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Roles.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("domain")]
        [InlineData("read")]
        [InlineData("save")]
        public async Task Handle_WhenDependencyFails_PropagatesOriginalFailure(string stage)
        {
            //Arrange
            var context = new RoleCommandTestContext();
            var role = context.ExistingRole();
            var failure = new InvalidOperationException("Dependency failure");
            if (stage == "domain") context.Domain.TitleIsExist("Librarian").Returns(_ => throw failure);
            if (stage == "read")
                context.Roles.GetTracking(42, Arg.Any<CancellationToken>()).Returns(Task.FromException<Role?>(failure));
            if (stage == "save")
                context.Roles.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new RoleCommandInput().Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (stage != "save") await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenRoleMissing_ReturnsNotFound()
        {
            //Arrange
            var context = new RoleCommandTestContext();

            //Acct
            var result = await context.EditHandler().Handle(new RoleCommandInput().Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotChangeRole()
        {
            //Arrange
            var context = new RoleCommandTestContext();
            var role = context.ExistingRole();
            using var source = new CancellationTokenSource();
            context.Roles.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Role?>(role);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new RoleCommandInput().Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            role.Title.Should().Be("Original");
            role.RolePermissions.Select(permission => permission.Permission).Should().Equal(Permission.ManageOrders);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenKeepingOwnTitle_DoesNotCheckDuplicateTitle()
        {
            //Arrange
            var context = new RoleCommandTestContext();
            var role = context.ExistingRole();
            context.Domain.TitleIsExist("Original").Returns(true);

            //Acct
            var result = await context.EditHandler()
                .Handle(new RoleCommandInput { Title = " Original " }.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            role.Title.Should().Be("Original");
            context.Domain.DidNotReceive().TitleIsExist(Arg.Any<string>());
            await context.Roles.Received(1).Save(default);
        }
    }
}