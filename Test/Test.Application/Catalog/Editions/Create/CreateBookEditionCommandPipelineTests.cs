using System.Linq.Expressions;
using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Catalog.Editions.Create;
using Shop.Domain.Catalog.Editions;
using Test.Application.Catalog.Editions.Support;

namespace Test.Application.Catalog.Editions.Create
{
    public class CreateBookEditionCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateBookEditionCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateBookEditionCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsExpectedState(CreateBookEditionCommand command)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            context.ExistingBook();
            using var source = new CancellationTokenSource();
            BookEdition? added = null;
            context.Editions.AddAsync(Arg.Do<BookEdition>(edition => added = edition), source.Token)
                .Returns(Task.CompletedTask);
            context.Editions.Save(source.Token).Returns(_ =>
            {
                var edition = added ?? throw new InvalidOperationException("No edition was added.");
                EditionCommandTestContext.SetId(edition, 84);
                return Task.FromResult(1L);
            });
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            result.Data.Should().Be(84);
            added.Should().NotBeNull();
            await context.Editions.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(CreateBookEditionCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateBookEditionCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteRepositories(CreateBookEditionCommand command,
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
            context.ExistingBook();
            context.Editions.ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), Arg.Any<CancellationToken>())
                .Returns(true);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Create());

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
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Create());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}