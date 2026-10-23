using System.Linq.Expressions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Customers.Users.Services;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Test.Application.Customers.Users.Services
{
    public class UserDomainServiceTests
    {
        [Theory]
        [InlineData("09123456789", true)]
        [InlineData("09987654321", false)]
        public void IsPhoneNumberExist_WhenEntityExists_FiltersExactValue(string stored, bool expected)
        {
            //Arrange
            var repository = Substitute.For<IUserRepository>();
            var entity = new User("Name", "Family", stored, "user@example.test", "hash",
                Shop.Domain.Customers.Users.Enums.Gender.None, Substitute.For<IUserDomainService>());
            repository.Exists(Arg.Any<Expression<Func<User, bool>>>())
                .Returns(call => call.Arg<Expression<Func<User, bool>>>().Compile()(entity));
            var service = new UserDomainService(repository);

            //Acct
            var result = service.IsPhoneNumberExist("09123456789");

            //Assert
            result.Should().Be(expected);
            repository.ReceivedCalls().Should().HaveCount(1);
        }

        [Fact]
        public void IsPhoneNumberExist_WhenNoEntityExists_ReturnsFalse()
        {
            //Arrange
            var repository = Substitute.For<IUserRepository>();
            var service = new UserDomainService(repository);

            //Acct
            var result = service.IsPhoneNumberExist("09123456789");

            //Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void IsPhoneNumberExist_WhenRepositoryFails_PropagatesError()
        {
            //Arrange
            var repository = Substitute.For<IUserRepository>();
            var failure = new InvalidOperationException("Read failed");
            repository.Exists(Arg.Any<Expression<Func<User, bool>>>()).Returns(_ => throw failure);
            var service = new UserDomainService(repository);

            //Acct
            Action action = () => service.IsPhoneNumberExist("09123456789");

            //Assert
            action.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
        }

        [Theory]
        [InlineData("requested@example.test", true)]
        [InlineData("other@example.test", false)]
        public void IsEmailExist_WhenEntityExists_FiltersExpectedValue(string stored, bool expected)
        {
            //Arrange
            var repository = Substitute.For<IUserRepository>();
            var entity = User.Register(stored, "hash", Substitute.For<IUserDomainService>());
            repository.Exists(Arg.Any<Expression<Func<User, bool>>>())
                .Returns(call => call.Arg<Expression<Func<User, bool>>>().Compile()(entity));
            var service = new UserDomainService(repository);

            //Acct
            var result = service.IsEmailExist("requested@example.test");

            //Assert
            result.Should().Be(expected);
            repository.ReceivedCalls().Should().HaveCount(1);
        }

        [Fact]
        public void IsEmailExist_WhenNoEntityExists_ReturnsFalse()
        {
            //Arrange
            var repository = Substitute.For<IUserRepository>();
            var service = new UserDomainService(repository);

            //Acct
            var result = service.IsEmailExist("requested@example.test");

            //Assert
            result.Should().BeFalse();
            repository.Received(1).Exists(Arg.Any<Expression<Func<User, bool>>>());
        }

        [Fact]
        public void IsEmailExist_WhenRepositoryFails_PropagatesError()
        {
            //Arrange
            var repository = Substitute.For<IUserRepository>();
            var failure = new InvalidOperationException("Read failed");
            repository.Exists(Arg.Any<Expression<Func<User, bool>>>()).Returns(_ => throw failure);
            var service = new UserDomainService(repository);

            //Acct
            Action action = () => service.IsEmailExist("requested@example.test");

            //Assert
            action.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
        }

        [Fact]
        public void Constructor_WhenRepositoryMissing_Throws()
        {
            //Arrange

            //Acct
            Action action = () => new UserDomainService(null!);

            //Assert
            action.Should().ThrowExactly<ArgumentNullException>();
        }
    }
}