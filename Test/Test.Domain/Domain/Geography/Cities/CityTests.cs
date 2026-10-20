using Common.Domain;
using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Services;
using Test.Domain.Domain.Geography.Cities.Builder;

namespace Test.Domain.Domain.Geography.Cities
{
    public class CityTests
    {
        [Fact]
        public void Constructor_ShouldCreateCity_WithTrimmedNameAndSuppliedState()
        {
            //Arrange
            var builder = new CityBuilder().SetName("  تهران  ").SetStateId(42);

            //Acct
            var city = builder.Build();

            //Assert
            Assert.Equal("تهران", city.Name);
            Assert.Equal(42L, city.StateId);
            Assert.Equal(0L, city.Id);
        }

        [Fact]
        public void Constructor_ShouldValidateNormalizedNameAndState_AsNewCity()
        {
            //Arrange
            var service = Substitute.For<ICityDomainService>();
            service.CityIsValidForState(42, "City", 0).Returns(true);

            //Acct
            var city = new City("  City  ", 42, service);

            //Assert
            Assert.Equal("City", city.Name);
            service.Received(1).CityIsValidForState(42, "City", 0);
        }

        [Theory]
        [InlineData(false, 1, 1)]
        [InlineData(false, 100, long.MaxValue)]
        [InlineData(true, 1, 1)]
        [InlineData(true, 100, long.MaxValue)]
        public void City_ShouldAcceptBoundaryNameLengthAndStateId(bool edit, int nameLength, long stateId)
        {
            //Arrange
            var name = new string('n', nameLength);
            var city = StoredCity();
            var service = ValidService();

            //Acct
            if (edit) city.Edit($"  {name}  ", stateId, service);
            else city = new CityBuilder().SetName($"  {name}  ").SetStateId(stateId).Build();

            //Assert
            Assert.Equal(name, city.Name);
            Assert.Equal(stateId, city.StateId);
        }

        public static IEnumerable<object?[]> InvalidNames()
        {
            foreach (var edit in new[] { false, true })
            foreach (var name in new[] { null, "", " \t\r\n ", new string('n', 101) })
                yield return new object?[] { edit, name };
        }

        [Theory]
        [MemberData(nameof(InvalidNames))]
        public void City_ShouldRejectInvalidName_WithoutCallingServiceOrChangingState(bool edit, string? name)
        {
            //Arrange
            var city = StoredCity();
            var createdAt = city.CreatedAt;
            var service = ValidService();
            service.ClearReceivedCalls();

            //Acct
            // Null deliberately exercises the runtime domain guard.
            Action act = edit ? () => city.Edit(name!, 2, service) : () => new City(name!, 2, service);

            //Assert
            Assert.Throws<InvalidDomainException>(act);
            AssertOriginalCity(city, createdAt);
            service.DidNotReceiveWithAnyArgs().CityIsValidForState(default, default!, default);
        }

        [Theory]
        [InlineData(false, 0)]
        [InlineData(false, -1)]
        [InlineData(false, long.MinValue)]
        [InlineData(true, 0)]
        [InlineData(true, -1)]
        [InlineData(true, long.MinValue)]
        public void City_ShouldRejectNonPositiveStateId_WithoutCallingServiceOrChangingState(bool edit, long stateId)
        {
            //Arrange
            var city = StoredCity();
            var createdAt = city.CreatedAt;
            var service = ValidService();
            service.ClearReceivedCalls();

            //Acct
            Action act = edit ? () => city.Edit("Updated", stateId, service) : () => new City("New", stateId, service);

            //Assert
            Assert.Throws<InvalidDomainException>(act);
            AssertOriginalCity(city, createdAt);
            service.DidNotReceiveWithAnyArgs().CityIsValidForState(default, default!, default);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void City_ShouldRejectInvalidStateOrDuplicateName_WithoutChangingState(bool edit)
        {
            //Arrange
            var city = StoredCity();
            var createdAt = city.CreatedAt;
            var service = Substitute.For<ICityDomainService>();

            //Acct
            Action act = edit
                ? () => city.Edit("Updated", 2, service)
                : () => new CityBuilder().SetServiceCityIsValidForState(false).Build();

            //Assert
            Assert.Throws<InvalidDomainException>(act);
            AssertOriginalCity(city, createdAt);
        }

        [Fact]
        public void Edit_ShouldUpdateNameAndState_PreserveIdentityAndExcludeOwnIdFromUniquenessCheck()
        {
            //Arrange
            var city = StoredCity();
            var createdAt = city.CreatedAt;
            var service = Substitute.For<ICityDomainService>();
            service.CityIsValidForState(2, "Updated", 42).Returns(true);

            //Acct
            city.Edit("  Updated  ", 2, service);

            //Assert
            Assert.Equal("Updated", city.Name);
            Assert.Equal(2L, city.StateId);
            Assert.Equal(42L, city.Id);
            Assert.Equal(createdAt, city.CreatedAt);
            service.Received(1).CityIsValidForState(2, "Updated", 42);
            service.DidNotReceive().CityIsValidForState(2, "Updated", 0);
        }

        [Fact]
        public void Edit_ShouldAllowUnchangedDetails_WhenServiceAcceptsCurrentCity()
        {
            //Arrange
            var city = StoredCity();
            var createdAt = city.CreatedAt;
            var service = Substitute.For<ICityDomainService>();
            service.CityIsValidForState(1, "Test City", 42).Returns(true);

            //Acct
            city.Edit("  Test City  ", 1, service);

            //Assert
            AssertOriginalCity(city, createdAt);
            service.Received(1).CityIsValidForState(1, "Test City", 42);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void City_ShouldPropagateServiceFailure_WithoutChangingState(bool edit)
        {
            //Arrange
            var city = StoredCity();
            var createdAt = city.CreatedAt;
            var service = Substitute.For<ICityDomainService>();
            var failure = new InvalidOperationException("City validation failed");
            service.CityIsValidForState(Arg.Any<long>(), Arg.Any<string>(), Arg.Any<long>())
                .Returns(_ => throw failure);

            //Acct
            Action act = edit ? () => city.Edit("Updated", 2, service) : () => new City("New", 2, service);

            //Assert
            Assert.Same(failure, Assert.Throws<InvalidOperationException>(act));
            AssertOriginalCity(city, createdAt);
        }

        [Fact]
        public void Edit_ShouldAllowValidUpdateAfterRejectedAttempt_AndPreserveInternalWhitespace()
        {
            //Arrange
            var city = StoredCity();
            var service = ValidService();
            var createdAt = city.CreatedAt;
            Action invalidEdit = () => city.Edit("Updated", 0, service);

            //Acct
            var error = Record.Exception(invalidEdit);

            //Assert
            Assert.IsType<InvalidDomainException>(error);
            AssertOriginalCity(city, createdAt);

            //Acct
            city.Edit("  New  City  ", 2, service);

            //Assert
            Assert.Equal("New  City", city.Name);
            Assert.Equal(2L, city.StateId);
            Assert.Equal(42L, city.Id);
            Assert.Equal(createdAt, city.CreatedAt);
        }

        private static ICityDomainService ValidService()
        {
            var service = Substitute.For<ICityDomainService>();
            service.CityIsValidForState(Arg.Any<long>(), Arg.Any<string>(), Arg.Any<long>()).Returns(true);
            return service;
        }

        private static City StoredCity()
        {
            var city = new CityBuilder().Build();
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(city, 42L);
            return city;
        }

        private static void AssertOriginalCity(City city, DateTime createdAt)
        {
            Assert.Equal("Test City", city.Name);
            Assert.Equal(1L, city.StateId);
            Assert.Equal(42L, city.Id);
            Assert.Equal(createdAt, city.CreatedAt);
        }
    }
}