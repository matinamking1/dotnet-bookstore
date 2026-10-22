using Shop.Application.Customers.Users.AddAddress;
using Shop.Application.Customers.Users.EditAddress;
using Shop.Application.Customers.Users.RemoveAddress;

namespace Test.Application.Customers.Users.Support
{
    internal sealed class AddressCommandInput
    {
        public long UserId { get; set; } = 42;
        public long Id { get; set; } = 7;
        public long CityId { get; set; } = 1;
        public string? PostalCode { get; set; } = "1234567890";
        public string? PostalAddress { get; set; } = "Updated address";
        public string? Phone { get; set; } = "09987654321";
        public string? Name { get; set; } = "Updated name";
        public string? Family { get; set; } = "Updated family";

        public string? NationalCode { get; set; } = "1234567891";

        // Null-forgiving intentionally constructs invalid command input for rejection tests.
        public AddUserAddressCommand AddAddress() => new(UserId, CityId, PostalCode!, PostalAddress!, Phone!, Name!,
            Family!, NationalCode!);

        public EditUserAddressCommand EditAddress() => new(UserId, CityId, PostalCode!, PostalAddress!, Phone!, Name!,
            Family!, NationalCode!, Id);

        public RemoveUserAddressCommand RemoveAddress() => new(UserId, Id);

        public static IEnumerable<AddressCommandInput> ValidInputs()
        {
            yield return new();
            yield return new() { Name = "AB", Family = "CD", PostalAddress = "A", PostalCode = "0000000000" };
            yield return new() { Name = "نام", Family = "خانوادگی", PostalAddress = "نشانی" };
            yield return new()
            {
                CityId = long.MaxValue, Name = " " + new string('n', 50) + " ",
                Family = " " + new string('f', 50) + " ",
                PostalAddress = " " + new string('a', 500) + " ", Phone = " 09123456789 "
            };
        }

        public static IEnumerable<(AddressCommandInput Input, string Property)> InvalidInputs()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue }) yield return (new() { CityId = id }, "CityId");
            foreach (var value in new string?[]
                         { null, "", " ", "123", "12345678901", "۱۲۳۴۵۶۷۸۹۰", "123456789A", "1234567890\n" })
                yield return (new() { PostalCode = value }, "PostalCode");
            foreach (var value in new string?[]
                         { null, "", " ", new string('a', 501), " " + new string('a', 501) + " " })
                yield return (new() { PostalAddress = value }, "PostalAddress");
            foreach (var value in new string?[]
                         { null, "", " ", "A", " A ", new string('n', 51), " " + new string('n', 51) + " " })
            {
                yield return (new() { Name = value }, "Name");
                yield return (new() { Family = value }, "Family");
            }

            foreach (var value in UserCommandInput.InvalidPhones())
                yield return (new() { Phone = value }, "PhoneNumber");
            foreach (var value in new string?[]
                     {
                         null, "", " ", "123", "0000000000", "1111111111", "1234567890", "۱۲۳۴۵۶۷۸۹۱", "1234567891 "
                     })
                yield return (new() { NationalCode = value }, "NationalCode");
        }
    }
}