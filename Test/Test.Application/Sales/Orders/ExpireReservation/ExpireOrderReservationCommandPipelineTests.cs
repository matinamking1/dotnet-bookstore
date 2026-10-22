using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Sales.Orders.ExpireReservation;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.ExpireReservation
{
    public class ExpireOrderReservationCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(ExpireOrderReservationCommandValidatorTests.InvalidCommands),
            MemberType = typeof(ExpireOrderReservationCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeDependencies(ExpireOrderReservationCommand command,
            string property)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.AssertNoCalls();
        }

        [Fact]
        public async Task Send_WhenValid_ExecutesHandlerAndSaves()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            context.Time.GetUtcNow().Returns(new DateTimeOffset(context.Now + context.Policy.ReservationDuration));
            var version = order.Version;
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new OrderCommandInput().ExpireReservation(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version + 1);
            await context.Orders.Received(1).Save(source.Token);
        }
    }
}