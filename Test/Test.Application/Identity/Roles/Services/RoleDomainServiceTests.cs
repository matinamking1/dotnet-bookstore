using System.Linq.Expressions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Identity.Roles.Services;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Identity.Roles.Services;

namespace Test.Application.Identity.Roles.Services
{
    public class RoleDomainServiceTests
    {
        [Theory]
        [InlineData("requested", true)]
        [InlineData("other", false)]
        public void TitleIsExist_WhenEntityExists_FiltersExpectedValue(string stored, bool expected)
        {
            //Arrange
            var repository = Substitute.For<IRoleRepository>();
            var entity = new Role(stored, Substitute.For<IRoleDomainService>());
            repository.Exists(Arg.Any<Expression<Func<Role, bool>>>())
                .Returns(call => call.Arg<Expression<Func<Role, bool>>>().Compile()(entity));
            var service = new RoleDomainService(repository);

            //Acct
            var result = service.TitleIsExist("requested");

            //Assert
            result.Should().Be(expected);
            repository.ReceivedCalls().Should().HaveCount(1);
        }

        [Fact]
        public void TitleIsExist_WhenNoEntityExists_ReturnsFalse()
        {
            //Arrange
            var repository = Substitute.For<IRoleRepository>();
            var service = new RoleDomainService(repository);

            //Acct
            var result = service.TitleIsExist("requested");

            //Assert
            result.Should().BeFalse();
            repository.Received(1).Exists(Arg.Any<Expression<Func<Role, bool>>>());
        }

        [Fact]
        public void TitleIsExist_WhenRepositoryFails_PropagatesError()
        {
            //Arrange
            var repository = Substitute.For<IRoleRepository>();
            var failure = new InvalidOperationException("Read failed");
            repository.Exists(Arg.Any<Expression<Func<Role, bool>>>()).Returns(_ => throw failure);
            var service = new RoleDomainService(repository);

            //Acct
            Action action = () => service.TitleIsExist("requested");

            //Assert
            action.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
        }

        [Fact]
        public void Constructor_WhenRepositoryMissing_Throws()
        {
            //Arrange

            //Acct
            Action action = () => new RoleDomainService(null!);

            //Assert
            action.Should().ThrowExactly<ArgumentNullException>();
        }
    }
}