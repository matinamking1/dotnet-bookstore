using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Marketplace.Sellers.Create;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Test.Application.Marketplace.Sellers.Support;

namespace Test.Application.Marketplace.Sellers.Create
{
    public class CreateSellerCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateSellerCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateSellerCommandValidatorTests))]
        public async Task Handle_WhenValid_SavesExpectedStateAndVersion(CreateSellerCommand command)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            Seller? seller = null;
            context.Sellers.When(repository => repository.Add(Arg.Any<Seller>()))
                .Do(call => seller = call.Arg<Seller>());
            var before = DateTime.UtcNow;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = seller ?? throw new InvalidOperationException("Seller not saved.");
            saved.ShopName.Should().Be(command.ShopName.Trim());
            saved.NationalCode.Should().Be(command.NationalCode);
            saved.UserId.Should().Be(command.UserId);
            saved.SellerStatus.Should().Be(SellerStatus.Now);
            saved.Version.Should().Be(0);
            context.Sellers.Received(1).Add(saved);
            context.Domain.Received(1).CheckSellerInfo(saved);
            await context.Sellers.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> DomainInvalidCommands() =>
            CreateSellerCommandValidatorTests.InvalidCommands().Where(row => true);

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainRejects_DoesNotSaveOrMutate(CreateSellerCommand command, string property)
        {
            //Arrange
            var context = new SellerCommandTestContext();


            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);

            context.Sellers.DidNotReceive().Add(Arg.Any<Seller>());
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenInitiallyCanceled_DoesNotCallDependencies()
        {
            //Arrange
            var context = new SellerCommandTestContext();
            using var source = new CancellationTokenSource();
            source.Cancel();

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new SellerCommandInput().Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Sellers.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("add")]
        [InlineData("domain")]
        [InlineData("save")]
        public async Task Handle_WhenDependencyFails_PropagatesOriginalException(string stage)
        {
            //Arrange
            var context = new SellerCommandTestContext();

            var failure = new InvalidOperationException("Dependency failure");
            if (stage == "add")
                context.Sellers.When(repository => repository.Add(Arg.Any<Seller>())).Do(_ => throw failure);
            if (stage == "domain") context.Domain.CheckSellerInfo(Arg.Any<Seller>()).Returns(_ => throw failure);
            if (stage == "save")
                context.Sellers.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new SellerCommandInput().Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (stage != "save") await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenSellerInfoRejected_DoesNotAddOrSave()
        {
            //Arrange
            var context = new SellerCommandTestContext();
            context.Domain.CheckSellerInfo(Arg.Any<Seller>()).Returns(false);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new SellerCommandInput().Create(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            context.Sellers.ReceivedCalls().Should().BeEmpty();
            context.Domain.Received(1).CheckSellerInfo(Arg.Is<Seller>(seller => seller.UserId == 7 &&
                seller.NationalCode == "9876543210" && seller.ShopName == "Bookshop" &&
                seller.SellerStatus == SellerStatus.Now));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenCanceledDuringDomainCheckOrAdd_DoesNotSave(bool duringAdd)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            using var source = new CancellationTokenSource();
            if (duringAdd)
                context.Sellers.When(repository => repository.Add(Arg.Any<Seller>())).Do(_ => source.Cancel());
            else
                context.Domain.CheckSellerInfo(Arg.Any<Seller>()).Returns(_ =>
                {
                    source.Cancel();
                    return true;
                });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new SellerCommandInput().Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
            if (!duringAdd) context.Sellers.ReceivedCalls().Should().BeEmpty();
        }
    }
}