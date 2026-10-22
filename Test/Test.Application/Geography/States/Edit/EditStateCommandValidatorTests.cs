using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Geography.States.Edit;
using Test.Application.Geography.States.Support;

namespace Test.Application.Geography.States.Edit
{
    public class EditStateCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            foreach (var name in new[]
                         { "x", "تهران", new string('x', 100), "  Tehran  ", "  " + new string('x', 100) + "  " })
                yield return new object[] { new StateCommandInput { Name = name }.Edit() };
            foreach (var id in new[] { 1L, long.MaxValue })
                yield return new object[] { new StateCommandInput { StateId = id }.Edit() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var name in new[]
                         { null, "", "  ", "\t\r\n", new string('x', 101), " " + new string('x', 101) + " " })
                yield return new object[] { new StateCommandInput { Name = name! }.Edit(), "Name" };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new StateCommandInput { StateId = id }.Edit(), "StateId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingInput(EditStateCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new EditStateCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(EditStateCommand command, string property)
        {
            //Arrange
            var validator = new EditStateCommandValidator();

            //Acct
            var result = validator.TestValidate(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenNameAndIdInvalid_ReportsBothProperties()
        {
            //Arrange
            var command = new EditStateCommand("", 0);

            //Acct
            var result = new EditStateCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "Name", "StateId" });
        }
    }
}