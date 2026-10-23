using System.Linq.Expressions;
using Common.Domain;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Marketplace.Sellers.Services;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Test.Application.Marketplace.Sellers.Services
{
    public class SellerDomainServiceTests
    {
        [Theory]
        [InlineData("1234567891", true)]
        [InlineData("9876543210", false)]
        public void NationalCodeIsExist_WhenEntityExists_FiltersExactValue(string stored, bool expected)
        {
            //Arrange
            var repository = Substitute.For<ISellerRepository>();
            var entity = CreateSeller(stored);
            repository.Exists(Arg.Any<Expression<Func<Seller, bool>>>())
                .Returns(call => call.Arg<Expression<Func<Seller, bool>>>().Compile()(entity));
            var service = new SellerDomainService(repository, Substitute.For<IUserRepository>());

            //Acct
            var result = service.NationalCodeIsExist("1234567891");

            //Assert
            result.Should().Be(expected);
            repository.ReceivedCalls().Should().HaveCount(1);
        }

        [Fact]
        public void NationalCodeIsExist_WhenNoEntityExists_ReturnsFalse()
        {
            //Arrange
            var repository = Substitute.For<ISellerRepository>();
            var service = new SellerDomainService(repository, Substitute.For<IUserRepository>());

            //Acct
            var result = service.NationalCodeIsExist("1234567891");

            //Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void NationalCodeIsExist_WhenRepositoryFails_PropagatesError()
        {
            //Arrange
            var repository = Substitute.For<ISellerRepository>();
            var failure = new InvalidOperationException("Read failed");
            repository.Exists(Arg.Any<Expression<Func<Seller, bool>>>()).Returns(_ => throw failure);
            var service = new SellerDomainService(repository, Substitute.For<IUserRepository>());

            //Acct
            Action action = () => service.NationalCodeIsExist("1234567891");

            //Assert
            action.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
        }

        [Fact]
        public void CheckSellerInfo_WhenSellerMissing_ThrowsBeforeRepositoryAccess()
        {
            //Arrange
            var sellers = Substitute.For<ISellerRepository>();
            var users = Substitute.For<IUserRepository>();
            var service = new SellerDomainService(sellers, users);

            //Acct
            Action action = () => service.CheckSellerInfo(null!);

            //Assert
            action.Should().ThrowExactly<ArgumentNullException>();
            sellers.ReceivedCalls().Should().BeEmpty();
            users.ReceivedCalls().Should().BeEmpty();
        }

        private static Seller CreateSeller(string code)
        {
            var domain = Substitute.For<ISellerDomainService>();
            domain.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            return new Seller(code, 10, "Shop", domain);
        }

        [Theory]
        [InlineData(false, 10, "1234567891", 43, false)]
        [InlineData(true, 10, "1234567891", 43, false)]
        [InlineData(true, 99, "1234567891", 43, false)]
        [InlineData(true, 10, "9876543210", 43, false)]
        [InlineData(true, 99, "9876543210", 43, true)]
        public void CheckSellerInfo_WhenCheckingCandidate_RequiresOwnerAndRejectsDuplicates(
            bool ownerExists, long storedOwnerId, string storedText, long storedId, bool expected)
        {
            //Arrange
            var repository = Substitute.For<ISellerRepository>();
            var owners = Substitute.For<IUserRepository>();
            var domain = Substitute.For<ISellerDomainService>();
            domain.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            var candidate = new Seller("1234567891", 10, "Shop", domain);
            var existing = new Seller(storedText, storedOwnerId, "Other shop", domain);
            SetId(existing, storedId);
            var owner = User.Register("user@example.test", "hash", Substitute.For<IUserDomainService>());
            SetId(owner, 10);
            owners.Exists(Arg.Any<Expression<Func<User, bool>>>())
                .Returns(call => ownerExists && call.Arg<Expression<Func<User, bool>>>().Compile()(owner));
            repository.Exists(Arg.Any<Expression<Func<Seller, bool>>>())
                .Returns(call => call.Arg<Expression<Func<Seller, bool>>>().Compile()(existing));
            var service = new SellerDomainService(repository, owners);

            //Acct
            var result = service.CheckSellerInfo(candidate);

            //Assert
            result.Should().Be(expected);
            owners.ReceivedCalls().Should().HaveCount(1);
            repository.ReceivedCalls().Should().HaveCount(ownerExists ? 1 : 0);
        }

        [Fact]
        public void CheckSellerInfo_WhenOwnerExistsAndNoDuplicates_ReturnsTrue()
        {
            //Arrange
            var repository = Substitute.For<ISellerRepository>();
            var owners = Substitute.For<IUserRepository>();
            owners.Exists(Arg.Any<Expression<Func<User, bool>>>()).Returns(true);
            var domain = Substitute.For<ISellerDomainService>();
            domain.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            var candidate = new Seller("1234567891", 10, "Shop", domain);
            var service = new SellerDomainService(repository, owners);

            //Acct
            var result = service.CheckSellerInfo(candidate);

            //Assert
            result.Should().BeTrue();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void CheckSellerInfo_WhenRepositoryFails_PropagatesOriginalError(bool ownerFailure)
        {
            //Arrange
            var repository = Substitute.For<ISellerRepository>();
            var owners = Substitute.For<IUserRepository>();
            var failure = new InvalidOperationException("Read failed");
            owners.Exists(Arg.Any<Expression<Func<User, bool>>>())
                .Returns(_ => ownerFailure ? throw failure : true);
            repository.Exists(Arg.Any<Expression<Func<Seller, bool>>>()).Returns(_ => throw failure);
            var domain = Substitute.For<ISellerDomainService>();
            domain.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            var candidate = new Seller("1234567891", 10, "Shop", domain);
            var service = new SellerDomainService(repository, owners);

            //Acct
            Action action = () => service.CheckSellerInfo(candidate);

            //Assert
            action.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Constructor_WhenDependencyMissing_Throws(bool ownerMissing)
        {
            //Arrange
            var repository = Substitute.For<ISellerRepository>();
            var owners = Substitute.For<IUserRepository>();

            //Acct
            Action action = () => new SellerDomainService(ownerMissing ? repository : null!,
                ownerMissing ? null! : owners);

            //Assert
            action.Should().ThrowExactly<ArgumentNullException>();
        }

        private static void SetId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Entity identity is missing.");
            property.SetValue(entity, id);
        }
    }
}
