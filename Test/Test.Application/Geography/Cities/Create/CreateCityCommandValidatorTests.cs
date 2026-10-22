using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Geography.Cities.Create;
using Test.Application.Geography.Cities.Support;

namespace Test.Application.Geography.Cities.Create
{
    public class CreateCityCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            foreach (var name in new[]
                         { "x", "تهران", new string('x', 100), "  Tehran  ", "  " + new string('x', 100) + "  " })
                yield return new object[] { new CityCommandInput { Name = name }.Create() };
            yield return new object[]
                { new CityCommandInput { StateId = long.MaxValue, CityId = long.MaxValue }.Create() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var name in new[]
                         { null, "", "  ", "\t\r\n", new string('x', 101), " " + new string('x', 101) + " " })
                yield return new object[] { new CityCommandInput { Name = name! }.Create(), "Name" };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new CityCommandInput { StateId = id }.Create(), "StateId" };
            }
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingInput(CreateCityCommand command)
        {
            //Arrange
            var name = command.Name;
            var state = command.StateId;
            //Acct
            var result = new CreateCityCommandValidator().TestValidate(command);
            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Name.Should().Be(name);
            command.StateId.Should().Be(state);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(CreateCityCommand command, string property)
        {
            //Arrange
            var validator = new CreateCityCommandValidator();
            //Acct
            var result = validator.TestValidate(command);
            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenMultipleFieldsInvalid_ReportsAllFields()
        {
            //Arrange
            var command = new CityCommandInput { Name = "", StateId = 0, CityId = 0 }.Create();
            //Acct
            var result = new CreateCityCommandValidator().Validate(command);
            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "Name", "StateId" });
        }
    }
}