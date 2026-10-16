using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Geography.States;

namespace Test.Domain.Domain.Geography
{
    public class GeographyRulesTests
    {
        [Fact]
        public void City_checks_state_and_uniqueness_without_corrupting_previous_state()
        {
            var service = Substitute.For<ICityDomainService>();
            service.CityIsValidForState(1, "City", 0).Returns(true);
            var city = new City(" City ", 1, service);
            Assert.Throws<InvalidDomainException>(() => city.Edit("Duplicate", 2, service));
            Assert.Equal("City", city.Name);
            Assert.Equal(1L, city.StateId);
            service.Received(1).CityIsValidForState(2, "Duplicate", 0);
            Assert.Throws<InvalidDomainException>(() => city.Edit("City", 0, service));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void State_rejects_empty_names_without_changing_state(string? name)
        {
            var state = new State(" Original ");
            Assert.Throws<InvalidDomainException>(() => state.Edit(name!));
            Assert.Equal("Original", state.Name);
        }

        [Fact]
        public void State_accepts_length_boundary_and_rejects_overflow()
        {
            var state = new State(new string('x', 100));
            Assert.Throws<InvalidDomainException>(() => state.Edit(new string('x', 101)));
            Assert.Equal(100, state.Name.Length);
        }
    }
}
