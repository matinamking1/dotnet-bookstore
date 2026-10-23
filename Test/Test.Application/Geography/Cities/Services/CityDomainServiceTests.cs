using System.Linq.Expressions;
using Common.Domain;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Geography.Cities.Services;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Geography.States;
using Shop.Domain.Geography.States.Repository;

namespace Test.Application.Geography.Cities.Services
{
    public class CityDomainServiceTests
    {
        [Theory]
        [InlineData(false, 10, "Requested", 43, false)]
        [InlineData(true, 10, "Requested", 43, false)]
        [InlineData(true, 99, "Requested", 43, true)]
        [InlineData(true, 10, "Other", 43, true)]
        [InlineData(true, 10, "Requested", 42, true)]
        public void CityIsValidForState_WhenCheckingCandidate_RequiresOwnerAndRejectsDuplicates(
            bool ownerExists, long storedOwnerId, string storedText, long storedId, bool expected)
        {
            //Arrange
            var repository = Substitute.For<ICityRepository>();
            var owners = Substitute.For<IStateRepository>();
            var domain = Substitute.For<ICityDomainService>();
            domain.CityIsValidForState(Arg.Any<long>(), Arg.Any<string>(), Arg.Any<long>()).Returns(true);
            var candidate = new City("Requested", 10, domain);
            var existing = new City(storedText, storedOwnerId, domain);
            SetId(existing, storedId);
            var owner = new State("State");
            SetId(owner, 10);
            owners.Exists(Arg.Any<Expression<Func<State, bool>>>())
                .Returns(call => ownerExists && call.Arg<Expression<Func<State, bool>>>().Compile()(owner));
            repository.Exists(Arg.Any<Expression<Func<City, bool>>>())
                .Returns(call => call.Arg<Expression<Func<City, bool>>>().Compile()(existing));
            var service = new CityDomainService(repository, owners);

            //Acct
            var result = service.CityIsValidForState(10, "Requested", 42);

            //Assert
            result.Should().Be(expected);
            owners.ReceivedCalls().Should().HaveCount(1);
            repository.ReceivedCalls().Should().HaveCount(ownerExists ? 1 : 0);
        }

        [Fact]
        public void CityIsValidForState_WhenOwnerExistsAndNoDuplicates_ReturnsTrue()
        {
            //Arrange
            var repository = Substitute.For<ICityRepository>();
            var owners = Substitute.For<IStateRepository>();
            owners.Exists(Arg.Any<Expression<Func<State, bool>>>()).Returns(true);
            var domain = Substitute.For<ICityDomainService>();
            domain.CityIsValidForState(Arg.Any<long>(), Arg.Any<string>(), Arg.Any<long>()).Returns(true);
            var candidate = new City("Requested", 10, domain);
            var service = new CityDomainService(repository, owners);

            //Acct
            var result = service.CityIsValidForState(10, "Requested", 42);

            //Assert
            result.Should().BeTrue();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void CityIsValidForState_WhenRepositoryFails_PropagatesOriginalError(bool ownerFailure)
        {
            //Arrange
            var repository = Substitute.For<ICityRepository>();
            var owners = Substitute.For<IStateRepository>();
            var failure = new InvalidOperationException("Read failed");
            owners.Exists(Arg.Any<Expression<Func<State, bool>>>())
                .Returns(_ => ownerFailure ? throw failure : true);
            repository.Exists(Arg.Any<Expression<Func<City, bool>>>()).Returns(_ => throw failure);
            var domain = Substitute.For<ICityDomainService>();
            domain.CityIsValidForState(Arg.Any<long>(), Arg.Any<string>(), Arg.Any<long>()).Returns(true);
            var candidate = new City("Requested", 10, domain);
            var service = new CityDomainService(repository, owners);

            //Acct
            Action action = () => service.CityIsValidForState(10, "Requested", 42);

            //Assert
            action.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Constructor_WhenDependencyMissing_Throws(bool ownerMissing)
        {
            //Arrange
            var repository = Substitute.For<ICityRepository>();
            var owners = Substitute.For<IStateRepository>();

            //Acct
            Action action = () => new CityDomainService(ownerMissing ? repository : null!,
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