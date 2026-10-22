using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Identity.Roles.Edit;
using Shop.Domain.Identity.Roles.Enums;
using Test.Application.Identity.Roles.Support;

namespace Test.Application.Identity.Roles.Edit
{
    public class EditRoleCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            foreach (var title in new[]
                         { "x", "کتابدار", new string('x', 60), "  Librarian  ", "  " + new string('x', 60) + "  " })
                yield return new object[] { new RoleCommandInput { Title = title }.Edit() };
            foreach (var permission in Enum.GetValues<Permission>())
                yield return new object[] { new RoleCommandInput { Permissions = new() { permission } }.Edit() };
            yield return new object[]
                { new RoleCommandInput { Permissions = Enum.GetValues<Permission>().ToList() }.Edit() };
            yield return new object[] { new RoleCommandInput { RoleId = long.MaxValue }.Edit() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var title in new[]
                         { null, "", "  ", "\t\r\n", new string('x', 61), " " + new string('x', 61) + " " })
                yield return new object[] { new RoleCommandInput { Title = title! }.Edit(), "Title" };
            yield return new object[] { new RoleCommandInput { Permissions = null! }.Edit(), "Permission" };
            yield return new object[] { new RoleCommandInput { Permissions = new() }.Edit(), "Permission" };
            yield return new object[]
            {
                new RoleCommandInput
                    { Permissions = new() { Permission.ManageCatalog, Permission.ManageCatalog } }.Edit(),
                "Permission"
            };
            foreach (var permission in new[] { (Permission)0, (Permission)(-1), (Permission)int.MaxValue })
                yield return new object[]
                {
                    new RoleCommandInput { Permissions = new() { Permission.ManageCatalog, permission } }.Edit(),
                    "Permission[1]"
                };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new RoleCommandInput { RoleId = id }.Edit(), "RoleId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutMutatingCommand(EditRoleCommand command)
        {
            //Arrange
            var title = command.Title;
            var permissions = command.Permission.ToArray();

            //Acct
            var result = new EditRoleCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Title.Should().Be(title);
            command.Permission.Should().Equal(permissions);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(EditRoleCommand command, string property)
        {
            //Arrange
            var validator = new EditRoleCommandValidator();

            //Acct
            var result = validator.TestValidate(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenSeveralPropertiesInvalid_ReportsAll()
        {
            //Arrange
            var command = new RoleCommandInput { Title = "", RoleId = 0, Permissions = new() { (Permission)0 } }.Edit();

            //Acct
            var result = new EditRoleCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should()
                .Contain(new[] { "Title", "Permission[0]", "RoleId" });
        }
    }
}