using Common.Application;
using Common.Application.Files;
using MediatR;
using NSubstitute;
using Shop.Application.Marketplace.Listings.Create;
using Shop.Application.Shared.Files;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Presentation.Facade.Marketplace.Listings;
using Shop.Presentation.Facade.Marketplace.Listings.Requests;
using Shop.Presentation.Facade.Security;

namespace Test.Presentation.Facade.Security
{
    public sealed class ListingFacadeTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Create_WhenImageIsPresent_RequiresOwnershipBeforeDispatch(bool owned)
        {
            //Arrange
            var sender = Substitute.For<ISender>();
            var actor = Substitute.For<ICurrentActor>();
            actor.RequireUserId().Returns(7);
            actor.RequireSellerId().Returns(9);
            var ownership = Substitute.For<IFileOwnershipStore>();
            using var source = new CancellationTokenSource();
            ownership.IsOwnedAsync(7, StorageAreas.ListingImages, "used.jpg", source.Token).Returns(owned);
            sender.Send(Arg.Any<CreateListingCommand>(), source.Token).Returns(OperationResult.Success());
            var facade = new ListingFacade(sender, actor, ownership, Substitute.For<IFileStorage>(), Substitute.For<IFileContentValidator>());
            var request = new CreateListingRequest(11, 10000, 1, null, BookCondition.Good, "Used", "used.jpg");

            //Acct
            var result = await facade.CreateListingAsync(request, source.Token);

            //Assert
            Assert.Equal(owned ? OperationResultStatus.Success : OperationResultStatus.Error, result.Status);
            await sender.Received(owned ? 1 : 0).Send(Arg.Is<CreateListingCommand>(command => command.SellerId == 9), source.Token);
        }
    }
}
