using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Marketplace.Sellers.Edit;
using Shop.Domain.Marketplace.Sellers.Enums;
using Test.Application.Marketplace.Sellers.Support;

namespace Test.Application.Marketplace.Sellers.Edit
{
    public class EditSellerCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditSellerCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditSellerCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeDependencies(EditSellerCommand command, string property)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Sellers.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [MemberData(nameof(EditSellerCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditSellerCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesHandlerAndSaves(EditSellerCommand command)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller(command.SellerId, command.SellerStatus);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = seller ?? throw new InvalidOperationException("Seller not saved.");
            saved.ShopName.Should().Be(command.ShopName.Trim());
            saved.NationalCode.Should().Be(command.NationalCode);
            saved.UserId.Should().Be(command.UserId);
            await context.Sellers.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Send_WhenSellerMissing_ReturnsNotFound()
        {
            //Arrange
            var context = new SellerCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new SellerCommandInput().Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Send_WhenTryingToApproveOwnProfile_RejectsStatusChange()
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new SellerCommandInput { Status = SellerStatus.Accepted }.Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            seller.SellerStatus.Should().Be(SellerStatus.Now);
            seller.Version.Should().Be(0);
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}