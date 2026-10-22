using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Identity.Roles.Create;
using Shop.Domain.Identity.Roles;
using Test.Application.Identity.Roles.Support;

namespace Test.Application.Identity.Roles.Create
{
    public class CreateRoleCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateRoleCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateRoleCommandValidatorTests))]
        public async Task Handle_WhenValid_SavesTitleAndReplacesPermissions(CreateRoleCommand command)
        {
            //Arrange
            var context = new RoleCommandTestContext();
            Role? role = null;
            context.Roles.AddAsync(Arg.Do<Role>(added => role = added), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);
            using var source = new CancellationTokenSource();
            context.Roles.Save(source.Token).Returns(_ =>
            {
                var pending = role ?? throw new InvalidOperationException("Role not added.");
                pending.Title.Should().Be(command.Title.Trim());
                pending.RolePermissions.Select(permission => permission.Permission).Should().Equal(command.Permission);
                return Task.FromResult(1L);
            });

            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = role ?? throw new InvalidOperationException("Role not saved.");
            saved.Title.Should().Be(command.Title.Trim());
            saved.RolePermissions.Select(permission => permission.Permission).Should().Equal(command.Permission);
            saved.RolePermissions.Should().OnlyContain(permission => permission.RoleId == saved.Id);
            context.Domain.Received(1).TitleIsExist(command.Title.Trim());
            await context.Roles.Received(1).AddAsync(saved, source.Token);
            await context.Roles.Received(1).Save(source.Token);

            //Acct
            command.Permission.Clear();

            //Assert
            saved.RolePermissions.Should().NotBeEmpty();
        }

        public static IEnumerable<object[]> DomainInvalidCommands() => CreateRoleCommandValidatorTests.InvalidCommands()
            .Where(row => (string)row[1] != "RoleId" && (((CreateRoleCommand)row[0]).Permission == null ||
                                                         ((CreateRoleCommand)row[0]).Permission.Count > 0));

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainRejects_DoesNotSaveOrPartiallyEdit(CreateRoleCommand command,
            string property)
        {
            //Arrange
            var context = new RoleCommandTestContext();


            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            if (command.Permission == null)
                await action.Should().ThrowExactlyAsync<NullOrEmptyDomainException>();
            else
                await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);

            await context.Roles.DidNotReceive().AddAsync(Arg.Any<Role>(), Arg.Any<CancellationToken>());
            await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenTitleDuplicate_DoesNotSaveOrReplacePermissions()
        {
            //Arrange
            var context = new RoleCommandTestContext();

            context.Domain.TitleIsExist("Librarian").Returns(true);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new RoleCommandInput().Create(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();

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
            Func<Task> action = () => context.CreateHandler().Handle(new RoleCommandInput().Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Roles.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("domain")]
        [InlineData("add")]
        [InlineData("save")]
        public async Task Handle_WhenDependencyFails_PropagatesOriginalFailure(string stage)
        {
            //Arrange
            var context = new RoleCommandTestContext();

            var failure = new InvalidOperationException("Dependency failure");
            if (stage == "domain") context.Domain.TitleIsExist("Librarian").Returns(_ => throw failure);
            if (stage == "add")
                context.Roles.AddAsync(Arg.Any<Role>(), Arg.Any<CancellationToken>())
                    .Returns(Task.FromException(failure));
            if (stage == "save")
                context.Roles.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new RoleCommandInput().Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (stage != "save") await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_DoesNotSave()
        {
            //Arrange
            var context = new RoleCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Roles.AddAsync(Arg.Any<Role>(), source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.CompletedTask;
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new RoleCommandInput().Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Roles.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}