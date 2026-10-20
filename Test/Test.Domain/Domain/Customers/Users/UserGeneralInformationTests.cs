using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using Shop.Domain.Customers.Users;
using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Test.Domain.Domain.Customers.Users.Builder;

namespace Test.Domain.Domain.Customers.Users
{
    public class UserGeneralInformationTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(42)]
        public void AddAddress_ShouldCreateChild_WithValidatedDetailsAndOwnerIdentity(long userId)
        {
            //Arrange
            var user = new UserBuilder().BuildRegistered();
            AssignId(user, userId);
            var version = user.Version;
            var builder = new UserGeneralInformationBuilder().SetCityId(2).SetPostalCode("9876543210")
                .SetPostalAddress("  خیابان اصلی  ").SetPhoneNumber("  09987654321  ")
                .SetName("  Name  ").SetFamily("  Family  ").SetNationalCode("1234567891");

            //Acct
            var address = builder.Build(user);

            //Assert
            address.UserId.Should().Be(userId);
            address.Id.Should().Be(0);
            address.CityId.Should().Be(2);
            address.PostalCode.Should().Be("9876543210");
            address.PostalAddress.Should().Be("خیابان اصلی");
            address.PhoneNumber.Should().Be("09987654321");
            address.Name.Should().Be("Name");
            address.Family.Should().Be("Family");
            address.NationalCode.Should().Be("1234567891");
            address.ActiveAddress.Should().BeFalse();
            user.Addresses.Should().ContainSingle().Which.Should().BeSameAs(address);
            user.Version.Should().Be(version + 1);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(500, 50)]
        public void AddAddress_ShouldAcceptBoundaryTextLengths(int addressLength, int nameLength)
        {
            //Arrange
            var text = new string('a', addressLength);
            var name = new string('n', nameLength);
            var family = new string('f', nameLength);
            var builder = new UserGeneralInformationBuilder().SetCityId(long.MaxValue)
                .SetPostalAddress($"  {text}  ").SetName($"  {name}  ").SetFamily($"  {family}  ");

            //Acct
            var address = builder.Build();

            //Assert
            address.CityId.Should().Be(long.MaxValue);
            address.PostalAddress.Should().Be(text);
            address.Name.Should().Be(name);
            address.Family.Should().Be(family);
        }

        public static IEnumerable<object?[]> InvalidTextDetails()
        {
            foreach (var field in new[]
                         { "PostalCode", "PostalAddress", "PhoneNumber", "Name", "Family", "NationalCode" })
            foreach (var value in new[] { null, "", " \t\r\n " })
                yield return new object?[] { field, value };
            foreach (var pair in new[]
                     {
                         ("PostalCode", "123456789"), ("PostalCode", "12345678901"), ("PostalCode", "۱۲۳۴۵۶۷۸۹۰"),
                         ("PostalCode", "123456789a"), ("PostalAddress", new string('a', 501)),
                         ("PhoneNumber", "08123456789"), ("PhoneNumber", "0912345678"), ("PhoneNumber", "09123a56789"),
                         ("Name", new string('n', 51)), ("Family", new string('f', 51)),
                         ("NationalCode", "1111111111"), ("NationalCode", "1234567890"),
                         ("NationalCode", "۱۲۳۴۵۶۷۸۹۱"), ("NationalCode", "123456789"), ("NationalCode", "123456789a")
                     })
                yield return new object?[] { pair.Item1, pair.Item2 };
        }

        [Theory]
        [MemberData(nameof(InvalidTextDetails))]
        public void AddAddress_ShouldRejectInvalidDetails_WithoutAddingChildOrChangingVersion(string field,
            string? value)
        {
            //Arrange
            var user = new UserBuilder().BuildRegistered();
            var existing = new UserGeneralInformationBuilder().Build(user);
            var version = user.Version;
            var builder = new UserGeneralInformationBuilder();

            switch (field)
            {
                case "PostalCode": builder.SetPostalCode(value!); break;
                case "PostalAddress": builder.SetPostalAddress(value!); break;
                case "PhoneNumber": builder.SetPhoneNumber(value!); break;
                case "Name": builder.SetName(value!); break;
                case "Family": builder.SetFamily(value!); break;
                case "NationalCode": builder.SetNationalCode(value!); break;
                default: throw new ArgumentOutOfRangeException(nameof(field));
            }

            //Acct
            Action act = () => builder.Build(user);

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            user.Addresses.Should().ContainSingle().Which.Should().BeSameAs(existing);
            user.Version.Should().Be(version);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(long.MinValue)]
        public void AddAddress_ShouldRejectInvalidCityId(long cityId)
        {
            //Arrange
            var user = new UserBuilder().BuildRegistered();
            var builder = new UserGeneralInformationBuilder().SetCityId(cityId);

            //Acct
            Action act = () => builder.Build(user);

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            user.Addresses.Should().BeEmpty();
            user.Version.Should().Be(0);
        }

        [Fact]
        public void EditAddress_ShouldCopyAllDetails_AndPreserveChildIdentityOwnerAndActivation()
        {
            //Arrange
            var user = new UserBuilder().BuildRegistered();
            AssignId(user, 42);
            var address = new UserGeneralInformationBuilder().Build(user);
            AssignId(address, 10);
            user.ActivateAddress(10);
            var sibling = new UserGeneralInformationBuilder().SetPostalAddress("Sibling").Build(user);
            AssignId(sibling, 20);
            var version = user.Version;
            var createdAt = address.CreatedAt;
            var details = new AddressDetails(2, "9876543210", "Updated address", "09987654321",
                "Updated name", "Updated family", "1234567891");

            //Acct
            user.EditAddress(details, 10);

            //Assert
            address.CityId.Should().Be(details.CityId);
            address.PostalCode.Should().Be(details.PostalCode);
            address.PostalAddress.Should().Be(details.PostalAddress);
            address.PhoneNumber.Should().Be(details.PhoneNumber);
            address.Name.Should().Be(details.Name);
            address.Family.Should().Be(details.Family);
            address.NationalCode.Should().Be(details.NationalCode);
            address.Id.Should().Be(10);
            address.UserId.Should().Be(42);
            address.CreatedAt.Should().Be(createdAt);
            address.ActiveAddress.Should().BeTrue();
            sibling.PostalAddress.Should().Be("Sibling");
            sibling.ActiveAddress.Should().BeFalse();
            user.Addresses.Should().HaveCount(2);
            user.Version.Should().Be(version + 1);
        }

        [Fact]
        public void EditAddress_ShouldRejectNull_WithoutChangingChildOrVersion()
        {
            //Arrange
            var user = new UserBuilder().BuildRegistered();
            var address = new UserGeneralInformationBuilder().Build(user);
            AssignId(address, 10);
            var before = Snapshot(address);
            var version = user.Version;

            //Acct
            Action act = () => user.EditAddress(null!, 10);

            //Assert
            act.Should().ThrowExactly<NullOrEmptyDomainException>();
            Snapshot(address).Should().BeEquivalentTo(before);
            user.Version.Should().Be(version);
        }

        [Fact]
        public void ActivateAddress_ShouldSwitchActiveChild_WithoutChangingAddressDetails()
        {
            //Arrange
            var user = new UserBuilder().BuildRegistered();
            var first = new UserGeneralInformationBuilder().SetPostalAddress("First").Build(user);
            var second = new UserGeneralInformationBuilder().SetPostalAddress("Second").Build(user);
            AssignId(first, 10);
            AssignId(second, 20);
            user.ActivateAddress(10);
            var version = user.Version;

            //Acct
            user.ActivateAddress(20);

            //Assert
            first.ActiveAddress.Should().BeFalse();
            second.ActiveAddress.Should().BeTrue();
            first.PostalAddress.Should().Be("First");
            second.PostalAddress.Should().Be("Second");
            user.Version.Should().Be(version + 1);
        }

        [Fact]
        public void AddAddress_ShouldCopySharedValueObject_IntoIndependentChildren()
        {
            //Arrange
            var firstUser = new UserBuilder().BuildRegistered();
            var secondUser = new UserBuilder().BuildRegistered();
            var details =
                new AddressDetails(1, "1234567890", "Original", "09123456789", "Name", "Family", "1234567891");
            firstUser.AddAddress(details);
            secondUser.AddAddress(details);
            var first = firstUser.Addresses.Single();
            var second = secondUser.Addresses.Single();
            AssignId(first, 10);
            var changed = new AddressDetails(2, "9876543210", "Changed", "09987654321", "New", "Family", "1234567891");

            //Acct
            firstUser.EditAddress(changed, 10);

            //Assert
            first.Should().NotBeSameAs(second);
            first.PostalAddress.Should().Be("Changed");
            second.PostalAddress.Should().Be("Original");
            details.PostalAddress.Should().Be("Original");
            second.CityId.Should().Be(1);
        }

        [Fact]
        public void Child_ShouldNotExposePublicConstructionMutationOrSetters()
        {
            //Arrange
            var type = typeof(UserGeneralInformation);

            //Acct
            var publicConstructors = type.GetConstructors();
            var publicSetters = type.GetProperties().Where(property => property.GetSetMethod() != null).ToArray();
            var publicEdit = type.GetMethod("Edit");
            var publicActivation = type.GetMethod("SetActive");

            //Assert
            publicConstructors.Should().BeEmpty();
            publicSetters.Should().BeEmpty();
            publicEdit.Should().BeNull();
            publicActivation.Should().BeNull();
        }

        private static void AssignId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(entity, id);
        }

        private static object Snapshot(UserGeneralInformation address) => new
        {
            address.Id, address.CreatedAt, address.UserId, address.CityId, address.PostalCode,
            address.PostalAddress, address.PhoneNumber, address.Name, address.Family,
            address.NationalCode, address.ActiveAddress
        };
    }
}