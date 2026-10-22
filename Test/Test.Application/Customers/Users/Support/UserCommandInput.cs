using Common.Application.Files;
using Shop.Application.Customers.Users.Create;
using Shop.Application.Customers.Users.Register;
using Shop.Application.Customers.Users.Edit;
using Shop.Domain.Customers.Users.Enums;

namespace Test.Application.Customers.Users.Support
{
    internal sealed class UserCommandInput
    {
        public long UserId { get; set; } = 42;
        public string? Name { get; set; } = "Updated";
        public string? Family { get; set; } = "Updated family";
        public string? Phone { get; set; } = "09987654321";
        public string? Email { get; set; } = "UPDATED@example.test";
        public string? Password { get; set; } = "test-password";
        public Gender Gender { get; set; } = Gender.Male;
        public CreateUserCommand Create() => new(Name!, Family!, Phone!, Email!, Password!, Gender);
        public RegisterUserCommand Register() => new(Email!, Password!);

        public EditUserCommand Edit(IUploadedFile? avatar = null) =>
            new(Name!, Family!, Phone!, Email!, Gender, UserId, avatar);

        public static IEnumerable<UserCommandInput> ValidProfiles()
        {
            yield return new();
            yield return new() { Name = "A", Family = "B", Gender = Gender.None, Password = "12345678" };
            yield return new() { Name = "نام", Family = "خانوادگی", Gender = Gender.Female, Email = "نام@مثال.ایران" };
            yield return new()
            {
                Name = " " + new string('n', 80) + " ", Family = " " + new string('f', 80) + " ",
                Phone = " 09123456789 ", Email = " " + new string('a', 256 - "@example.test".Length) + "@example.test ",
                Password = new string('p', 30)
            };
            yield return new() { Email = " user@example.test ", Password = " 12345678 " };
        }

        public static IEnumerable<UserCommandInput> ValidRegistrations()
        {
            yield return new();
            yield return new() { Email = " user@example.test ", Password = "12345678" };
            yield return new() { Email = "نام@مثال.ایران", Password = " 12345678 " };
            yield return new()
            {
                Email = new string('a', 256 - "@example.test".Length) + "@example.test", Password = new string('p', 30)
            };
        }

        public static IEnumerable<(UserCommandInput Input, string Property)> InvalidEmails()
        {
            foreach (var value in new string?[]
                     {
                         null, "", " ", "invalid", "a@b", "a@@b.test", "a b@example.test",
                         new string('a', 257 - "@example.test".Length) + "@example.test"
                     })
                yield return (new() { Email = value }, "Email");
        }

        public static IEnumerable<(UserCommandInput Input, string Property)> InvalidPasswords()
        {
            foreach (var value in new string?[] { null, "", "        ", "1234567", new string('p', 31) })
                yield return (new() { Password = value }, "Password");
        }

        public static IEnumerable<string?> InvalidPhones() => new string?[]
            { null, "", " ", "08123456789", "0912345678", "091234567890", "۰۹۱۲۳۴۵۶۷۸۹", "09123A56789" };

        public static IEnumerable<(UserCommandInput Input, string Property)> InvalidProfiles()
        {
            foreach (var value in new string?[] { null, "", " ", new string('n', 81), " " + new string('n', 81) + " " })
                yield return (new() { Name = value }, "Name");
            foreach (var value in new string?[] { null, "", " ", new string('f', 81), " " + new string('f', 81) + " " })
                yield return (new() { Family = value }, "Family");
            foreach (var value in InvalidPhones()) yield return (new() { Phone = value }, "PhoneNumber");
            foreach (var row in InvalidEmails()) yield return row;
            yield return (new() { Gender = (Gender)(-1) }, "Gender");
            yield return (new() { Gender = (Gender)int.MaxValue }, "Gender");
        }
    }
}