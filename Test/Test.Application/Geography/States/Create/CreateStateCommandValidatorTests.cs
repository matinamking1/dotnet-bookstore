using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Geography.States.Create;
using Test.Application.Geography.States.Support;

namespace Test.Application.Geography.States.Create
{
    public class CreateStateCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            foreach (var name in new[]
                         { "x", "تهران", new string('x', 100), "  Tehran  ", "  " + new string('x', 100) + "  " })
                yield return new object[] { new StateCommandInput { Name = name }.Create() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var name in new[]
                         { null, "", "  ", "\t\r\n", new string('x', 101), " " + new string('x', 101) + " " })
                yield return new object[] { new StateCommandInput { Name = name! }.Create(), "Name" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingInput(CreateStateCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new CreateStateCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(CreateStateCommand command, string property)
        {
            //Arrange
            var validator = new CreateStateCommandValidator();

            //Acct
            var result = validator.TestValidate(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }
    }
}