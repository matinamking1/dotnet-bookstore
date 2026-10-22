using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Geography.Cities.Edit;
using Test.Application.Geography.Cities.Support;

namespace Test.Application.Geography.Cities.Edit
{
    public class EditCityCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            foreach (var name in new[]
                         { "x", "تهران", new string('x', 100), "  Tehran  ", "  " + new string('x', 100) + "  " })
                yield return new object[] { new CityCommandInput { Name = name }.Edit() };
            yield return new object[]
                { new CityCommandInput { StateId = long.MaxValue, CityId = long.MaxValue }.Edit() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var name in new[]
                         { null, "", "  ", "\t\r\n", new string('x', 101), " " + new string('x', 101) + " " })
                yield return new object[] { new CityCommandInput { Name = name! }.Edit(), "Name" };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new CityCommandInput { StateId = id }.Edit(), "StateId" };
                yield return new object[] { new CityCommandInput { CityId = id }.Edit(), "CityId" };
            }
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingInput(EditCityCommand command)
        {
            //Arrange
            var name = command.Name;
            var state = command.StateId;
            //Acct
            var result = new EditCityCommandValidator().TestValidate(command);
            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Name.Should().Be(name);
            command.StateId.Should().Be(state);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(EditCityCommand command, string property)
        {
            //Arrange
            var validator = new EditCityCommandValidator();
            //Acct
            var result = validator.TestValidate(command);
            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenMultipleFieldsInvalid_ReportsAllFields()
        {
            //Arrange
            var command = new CityCommandInput { Name = "", StateId = 0, CityId = 0 }.Edit();
            //Acct
            var result = new EditCityCommandValidator().Validate(command);
            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "Name", "StateId", "CityId" });
        }
    }
}