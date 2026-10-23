using Common.Application;
using MediatR;
using NSubstitute;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Application.Sales.Orders.Ship;
using Shop.Domain.Customers.Wallets.Enums;
using Shop.Presentation.Facade.Customers.Wallets;
using Shop.Presentation.Facade.Customers.Wallets.Requests;
using Shop.Presentation.Facade.Sales.Orders;
using Shop.Presentation.Facade.Sales.Orders.Requests;
using Shop.Presentation.Facade.Security;

namespace Test.Presentation.Facade.Security
{
    public sealed class FacadeOwnershipTests
    {
        [Fact]
        public async Task RequestDeposit_WhenDispatched_UsesServerIdentityAndNeverConfirmsTheDeposit()
        {
            //Arrange
            var sender = Substitute.For<ISender>();
            var actor = Substitute.For<ICurrentActor>();
            actor.RequireUserId().Returns(7);
            sender.Send(Arg.Any<RequestWalletDepositCommand>(), Arg.Any<CancellationToken>()).Returns(OperationResult.Success());
            var facade = new WalletFacade(sender, actor);
            using var source = new CancellationTokenSource();

            //Acct
            await facade.RequestWalletDepositAsync(new RequestWalletDepositRequest(10000, "Deposit"), source.Token);

            //Assert
            await sender.Received(1).Send(Arg.Is<RequestWalletDepositCommand>(command => command.UserId == 7 &&
                !command.IsFinally && command.WalletType == WalletType.Deposit && command.Price == 10000), source.Token);
        }

        [Fact]
        public async Task Ship_WhenDispatched_DerivesUserAndSellerFromTheAuthenticatedActor()
        {
            //Arrange
            var sender = Substitute.For<ISender>();
            var actor = Substitute.For<ICurrentActor>();
            actor.RequireUserId().Returns(7);
            actor.RequireSellerId().Returns(9);
            sender.Send(Arg.Any<ShipOrderCommand>(), Arg.Any<CancellationToken>()).Returns(OperationResult.Success());
            var facade = new OrderFacade(sender, actor);

            //Acct
            await facade.ShipOrderAsync(42, new ShipOrderRequest("tracking"), default);

            //Assert
            await sender.Received(1).Send(Arg.Is<ShipOrderCommand>(command => command.UserId == 7 &&
                command.SellerId == 9 && command.OrderId == 42), Arg.Any<CancellationToken>());
        }
    }
}
