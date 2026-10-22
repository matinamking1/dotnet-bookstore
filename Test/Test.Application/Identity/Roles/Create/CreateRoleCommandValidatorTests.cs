using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Identity.Roles.Create;
using Shop.Domain.Identity.Roles.Enums;
using Test.Application.Identity.Roles.Support;

namespace Test.Application.Identity.Roles.Create
{
    public class CreateRoleCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            foreach (var title in new[]
                         { "x", "کتابدار", new string('x', 60), "  Librarian  ", "  " + new string('x', 60) + "  " })
                yield return new object[] { new RoleCommandInput { Title = title }.Create() };
            foreach (var permission in Enum.GetValues<Permission>())
                yield return new object[] { new RoleCommandInput { Permissions = new() { permission } }.Create() };
            yield return new object[]
                { new RoleCommandInput { Permissions = Enum.GetValues<Permission>().ToList() }.Create() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var title in new[]
                         { null, "", "  ", "\t\r\n", new string('x', 61), " " + new string('x', 61) + " " })
                yield return new object[] { new RoleCommandInput { Title = title! }.Create(), "Title" };
            yield return new object[] { new RoleCommandInput { Permissions = null! }.Create(), "Permission" };
            yield return new object[] { new RoleCommandInput { Permissions = new() }.Create(), "Permission" };
            yield return new object[]
            {
                new RoleCommandInput { Permissions = new() { Permission.ManageCatalog, Permission.ManageCatalog } }
                    .Create(),
                "Permission"
            };
            foreach (var permission in new[] { (Permission)0, (Permission)(-1), (Permission)int.MaxValue })
                yield return new object[]
                {
                    new RoleCommandInput { Permissions = new() { Permission.ManageCatalog, permission } }.Create(),
                    "Permission[1]"
                };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutMutatingCommand(CreateRoleCommand command)
        {
            //Arrange
            var title = command.Title;
            var permissions = command.Permission.ToArray();

            //Acct
            var result = new CreateRoleCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Title.Should().Be(title);
            command.Permission.Should().Equal(permissions);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(CreateRoleCommand command, string property)
        {
            //Arrange
            var validator = new CreateRoleCommandValidator();

            //Acct
            var result = validator.TestValidate(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenSeveralPropertiesInvalid_ReportsAll()
        {
            //Arrange
            var command =
                new RoleCommandInput { Title = "", RoleId = 0, Permissions = new() { (Permission)0 } }.Create();

            //Acct
            var result = new CreateRoleCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "Title", "Permission[0]" });
        }
    }
}