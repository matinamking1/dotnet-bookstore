using System.Linq.Expressions;
using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Catalog.Editions.Edit;
using Shop.Domain.Catalog.Editions;
using Test.Application.Catalog.Editions.Support;

namespace Test.Application.Catalog.Editions.Edit
{
    public class EditBookEditionCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditBookEditionCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditBookEditionCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsExpectedState(EditBookEditionCommand command)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var edition = context.ExistingEdition();
            using var source = new CancellationTokenSource();

            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            edition.BookId.Should().Be(42);
            edition.Publisher.Should().Be(command.Publisher.Trim());
            await context.Editions.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(EditBookEditionCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditBookEditionCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteRepositories(EditBookEditionCommand command,
            string property)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenValidatedIsbnIsDuplicate_ReturnsErrorWithoutSaving()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var edition = context.ExistingEdition();
            context.Editions.ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), Arg.Any<CancellationToken>())
                .Returns(true);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
            await context.Editions.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<BookEdition>(), default);
        }

        [Fact]
        public async Task Send_WhenTargetDoesNotExist_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}