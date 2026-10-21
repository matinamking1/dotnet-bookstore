using Common.Application;
using Common.Application.Files;
using NSubstitute;
using Shop.Application.Catalog.Reviews.Edit;
using Shop.Application.Customers.Users.Edit;
using Shop.Application.Customers.Users.EditAddress;
using Shop.Application.Marketplace.Sellers.Edit;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Repository;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;
using Test.Application.Common;

namespace Test.Application.Customers
{
    public class ProfileAndOwnershipTests
    {
        [Fact]
        public async Task Another_customer_cannot_edit_a_comment()
        {
            //Arrange
            var comments = Substitute.For<ICommentRepository>();
            var comment = new Comment(1, 2, "Original");
            comments.GetTracking(10).Returns(comment);
            //Acct
            var result = await new EditCommentCommandHandler(comments)
                .Handle(new EditCommentCommand(10, 3, 2, "Changed"), default);

            //Assert
            Assert.Equal(OperationResultStatus.NotFound, result.Status);
            Assert.Equal("Original", comment.Text);
            await comments.DidNotReceive().Save();
        }

        [Theory]
        [InlineData(2, SellerStatus.Now)]
        [InlineData(1, SellerStatus.Accepted)]
        public async Task Profile_edit_cannot_bypass_owner_check_or_approve_seller(long userId, SellerStatus requestedStatus)
        {
            var service = Substitute.For<ISellerDomainService>();
            service.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            var seller = new Seller("1234567891", 1, "Original", service);
            var sellers = Substitute.For<ISellerRepository>();
            sellers.GetTracking(10).Returns(seller);
            var result = await new EditSellerCommandHandler(sellers, service)
                .Handle(new EditSellerCommand(10, userId, "Changed", "1234567891", requestedStatus), default);
            Assert.NotEqual(OperationResultStatus.Success, result.Status);
            Assert.Equal("Original", seller.ShopName);
            Assert.Equal(SellerStatus.Now, seller.SellerStatus);
            await sellers.DidNotReceive().Save();
        }

        [Fact]
        public void Address_validator_checks_national_code_instead_of_family_name()
        {
            //Arrange
            var validator = new EditUserAddressCommandValidator();
            var valid = new EditUserAddressCommand(1, 1, "1234567890", "Address", "09123456789",
                "Name", "Family", "1234567891", 1);
            var bad = new EditUserAddressCommand(1, 1, "1234567890", "Address", "09123456789",
                "Name", "Family", "invalid", 1);
            //Acct
            var validResult = validator.Validate(valid);
            var invalidResult = validator.Validate(bad);

            //Assert
            Assert.True(validResult.IsValid);
            Assert.Contains(invalidResult.Errors, x => x.PropertyName == nameof(bad.NationalCode));
        }

        [Theory]
        [InlineData("old.gif", true)]
        [InlineData("avatar.png", false)]
        public async Task Avatar_replacement_cleans_up_the_previous_user_file_but_not_the_shared_default(string oldAvatar, bool deleteOld)
        {
            var users = Substitute.For<IUserRepository>();
            var service = Substitute.For<IUserDomainService>();
            var user = User.Register("test@example.com", "hash", service);
            user.SetAvatar(oldAvatar);
            users.GetTracking(1).Returns(user);
            var files = Substitute.For<IFileStorage>();
            var image = ImageFixture.Create();
            files.SaveAsync(image, StorageAreas.Avatars, Arg.Any<CancellationToken>()).Returns("new.gif");
            await new EditUserCommandHandler(users, service, files, ImageFixture.Validator()).Handle(new EditUserCommand("Name", "Family",
                "09123456789", "test@example.com", Enum.GetValues<Gender>()[0], 1, image), default);
            Assert.Equal("new.gif", user.AvatarName);
            if (deleteOld) await files.Received(1).DeleteAsync(StorageAreas.Avatars, oldAvatar);
            else await files.DidNotReceive().DeleteAsync(StorageAreas.Avatars, oldAvatar);
            await users.Received(1).Save();
        }
    }
}
