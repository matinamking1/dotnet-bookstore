using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Test.Domain.Domain.Customers.Users.Builder;

namespace Test.Domain.Domain.Customers.Users
{
    public class UserTests
    {
        [Theory]
        [InlineData(Gender.None)]
        [InlineData(Gender.Male)]
        [InlineData(Gender.Female)]
        public void Constructor_ShouldCreateCompleteProfile_WithNormalizedDetails(Gender gender)
        {
            //Arrange
            var service = Substitute.For<IUserDomainService>();

            //Acct
            var user = new User("  Name  ", "  Family  ", "  09123456789  ",
                "  USER@Example.com  ", "test-hash", gender, service);

            //Assert
            user.Name.Should().Be("Name");
            user.Family.Should().Be("Family");
            user.PhoneNumber.Should().Be("09123456789");
            user.Email.Should().Be("user@example.com");
            user.Password.Should().Be("test-hash");
            user.Gender.Should().Be(gender);
            user.AvatarName.Should().Be("avatar.png");
            user.Id.Should().Be(0);
            user.Version.Should().Be(1);
            user.Roles.Should().BeEmpty();
            user.Addresses.Should().BeEmpty();
            service.Received(1).IsEmailExist("user@example.com");
            service.Received(1).IsPhoneNumberExist("09123456789");
        }

        [Fact]
        public void Register_ShouldCreateIncompleteProfile_AndCheckOnlyNormalizedEmail()
        {
            //Arrange
            var service = Substitute.For<IUserDomainService>();

            //Acct
            var user = User.Register("  USER@Example.com  ", "test-hash", service);

            //Assert
            user.Email.Should().Be("user@example.com");
            user.Password.Should().Be("test-hash");
            user.Name.Should().BeNull();
            user.Family.Should().BeNull();
            user.PhoneNumber.Should().BeNull();
            user.Gender.Should().Be(Gender.None);
            user.AvatarName.Should().Be("avatar.png");
            user.Version.Should().Be(0);
            user.Id.Should().Be(0);
            user.Roles.Should().BeEmpty();
            user.Addresses.Should().BeEmpty();
            service.Received(1).IsEmailExist("user@example.com");
            service.DidNotReceiveWithAnyArgs().IsPhoneNumberExist(Arg.Any<string>());
        }

        [Theory]
        [InlineData(false, 1, 1)]
        [InlineData(false, 80, 512)]
        [InlineData(true, 1, 1)]
        [InlineData(true, 80, 512)]
        public void Creation_ShouldAcceptBoundaryProfileAndHashLengths(bool register, int nameLength, int hashLength)
        {
            //Arrange
            var name = new string('n', nameLength);
            var family = new string('f', nameLength);
            var hash = new string('h', hashLength);
            var email = MaximumLengthEmail();
            var builder = new UserBuilder().SetName(name).SetFamily(family).SetEmail(email).SetPasswordHash(hash);

            //Acct
            var user = register ? builder.BuildRegistered() : builder.Build();

            //Assert
            user.Email.Should().Be(email);
            user.Email.Should().HaveLength(256);
            user.Password.Should().Be(hash);
            if (!register)
            {
                user.Name.Should().Be(name);
                user.Family.Should().Be(family);
            }
        }

        public static IEnumerable<object?[]> InvalidProfileDetails()
        {
            foreach (var operation in new[] { "Constructor", "Register", "Edit" })
            {
                var fields = operation == "Register" ? new[] { "Email", "Password" }
                    : operation == "Edit" ? new[] { "Name", "Family", "Phone", "Email" }
                    : new[] { "Name", "Family", "Phone", "Email", "Password" };
                foreach (var field in fields)
                {
                    var maximum = field switch { "Name" or "Family" => 80, "Phone" => 11, "Email" => 256, _ => 512 };
                    foreach (var value in new[] { null, "", " \t\r\n ", new string('x', maximum + 1) })
                        yield return new object?[] { operation, field, value };
                }

                foreach (var email in new[] { "invalid", "a@b", "a b@example.com", "a@@example.com" })
                    yield return new object?[] { operation, "Email", email };
                if (operation != "Register")
                    foreach (var phone in new[]
                                 { "08123456789", "0912345678", "091234567890", "09123a56789", "۰۹۱۲۳۴۵۶۷۸۹" })
                        yield return new object?[] { operation, "Phone", phone };
            }
        }

        [Theory]
        [MemberData(nameof(InvalidProfileDetails))]
        public void Profile_ShouldRejectInvalidDetails_WithoutChangingExistingState(string operation, string field,
            string? value)
        {
            //Arrange
            var user = ExistingUser();
            var before = State(user);
            var name = field == "Name" ? value : "Updated";
            var family = field == "Family" ? value : "Family";
            var phone = field == "Phone" ? value : "09987654321";
            var email = field == "Email" ? value : "updated@example.com";
            var hash = field == "Password" ? value : "new-test-hash";
            var service = Substitute.For<IUserDomainService>();

            //Acct
            // Null values intentionally exercise runtime domain guards.
            Action act = operation switch
            {
                "Register" => () => User.Register(email!, hash!, service),
                "Constructor" => () => new UserBuilder().SetName(name!).SetFamily(family!).SetPhoneNumber(phone!)
                    .SetEmail(email!).SetPasswordHash(hash!).Build(),
                _ => () => user.Edit(name!, family!, phone!, email!, Gender.Female, service)
            };

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            State(user).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData(false, -1)]
        [InlineData(false, 999)]
        [InlineData(true, -1)]
        [InlineData(true, 999)]
        public void Profile_ShouldRejectUndefinedGender_WithoutChangingState(bool edit, int gender)
        {
            //Arrange
            var user = ExistingUser();
            var before = State(user);

            //Acct
            Action act = edit
                ? () => user.Edit("Updated", "Family", "09987654321", "updated@example.com", (Gender)gender,
                    Substitute.For<IUserDomainService>())
                : () => new UserBuilder().SetGender((Gender)gender).Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            State(user).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData("Constructor", "Email")]
        [InlineData("Constructor", "Phone")]
        [InlineData("Register", "Email")]
        [InlineData("Edit", "Email")]
        [InlineData("Edit", "Phone")]
        public void Profile_ShouldRejectDuplicateContactDetails_WithoutChangingState(string operation, string duplicate)
        {
            //Arrange
            var user = ExistingUser();
            var before = State(user);
            var service = Substitute.For<IUserDomainService>();
            service.IsEmailExist(Arg.Any<string>()).Returns(duplicate == "Email");
            service.IsPhoneNumberExist(Arg.Any<string>()).Returns(duplicate == "Phone");

            //Acct
            Action act = operation switch
            {
                "Register" => () => User.Register("updated@example.com", "hash", service),
                "Constructor" => () =>
                    new User("New", "Family", "09987654321", "updated@example.com", "hash", Gender.None, service),
                _ => () => user.Edit("New", "Family", "09987654321", "updated@example.com", Gender.None, service)
            };

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            State(user).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData("Constructor", "Email")]
        [InlineData("Constructor", "Phone")]
        [InlineData("Register", "Email")]
        [InlineData("Edit", "Email")]
        [InlineData("Edit", "Phone")]
        public void Profile_ShouldPropagateServiceFailure_WithoutChangingState(string operation, string failingLookup)
        {
            //Arrange
            var user = ExistingUser();
            var before = State(user);
            var service = Substitute.For<IUserDomainService>();
            var failure = new InvalidOperationException("Contact lookup failed");
            if (failingLookup == "Email") service.IsEmailExist(Arg.Any<string>()).Returns(_ => throw failure);
            else service.IsPhoneNumberExist(Arg.Any<string>()).Returns(_ => throw failure);

            //Acct
            Action act = operation switch
            {
                "Register" => () => User.Register("updated@example.com", "hash", service),
                "Constructor" => () =>
                    new User("New", "Family", "09987654321", "updated@example.com", "hash", Gender.None, service),
                _ => () => user.Edit("New", "Family", "09987654321", "updated@example.com", Gender.None, service)
            };

            //Assert
            act.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
            State(user).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Edit_ShouldUpdateOrCompleteProfile_AndIncrementVersionOnce(bool registered)
        {
            //Arrange
            var user = registered ? new UserBuilder().BuildRegistered() : ExistingUser();
            var version = user.Version;
            var hash = user.Password;
            var id = user.Id;
            var createdAt = user.CreatedAt;
            var roles = user.Roles.ToArray();
            var addresses = user.Addresses.ToArray();
            var service = Substitute.For<IUserDomainService>();

            //Acct
            user.Edit("  Updated  ", "  Family  ", "  09987654321  ", "  UPDATED@Example.com  ", Gender.Female,
                service);

            //Assert
            user.Name.Should().Be("Updated");
            user.Family.Should().Be("Family");
            user.PhoneNumber.Should().Be("09987654321");
            user.Email.Should().Be("updated@example.com");
            user.Gender.Should().Be(Gender.Female);
            user.Version.Should().Be(version + 1);
            user.Password.Should().Be(hash);
            user.Id.Should().Be(id);
            user.CreatedAt.Should().Be(createdAt);
            user.Roles.Should().Equal(roles);
            user.Addresses.Should().Equal(addresses);
            service.Received(1).IsEmailExist("updated@example.com");
            service.Received(1).IsPhoneNumberExist("09987654321");
        }

        [Fact]
        public void Edit_ShouldKeepOwnContacts_WithoutDuplicateLookups()
        {
            //Arrange
            var user = ExistingUser();
            var version = user.Version;
            var service = Substitute.For<IUserDomainService>();
            service.IsEmailExist(Arg.Any<string>()).Returns(true);
            service.IsPhoneNumberExist(Arg.Any<string>()).Returns(true);

            //Acct
            user.Edit("Updated", "Family", "  09123456789  ", "  USER@EXAMPLE.COM  ", Gender.Male, service);

            //Assert
            user.Version.Should().Be(version + 1);
            user.Name.Should().Be("Updated");
            service.DidNotReceiveWithAnyArgs().IsEmailExist(Arg.Any<string>());
            service.DidNotReceiveWithAnyArgs().IsPhoneNumberExist(Arg.Any<string>());
        }

        [Fact]
        public void Edit_ShouldAcceptMaximumNameFamilyAndEmailLengths()
        {
            //Arrange
            var user = ExistingUser();
            var name = new string('n', 80);
            var family = new string('f', 80);
            var email = MaximumLengthEmail();

            //Acct
            user.Edit(name, family, "09987654321", email, Gender.None, Substitute.For<IUserDomainService>());

            //Assert
            user.Name.Should().Be(name);
            user.Family.Should().Be(family);
            user.Email.Should().Be(email);
        }

        [Theory]
        [InlineData("Email")]
        [InlineData("Phone")]
        public void Edit_ShouldCheckOnlyChangedContact(string changed)
        {
            //Arrange
            var user = ExistingUser();
            var service = Substitute.For<IUserDomainService>();

            //Acct
            user.Edit("Updated", "Family", changed == "Phone" ? "09987654321" : "09123456789",
                changed == "Email" ? "new@example.com" : user.Email, Gender.None, service);

            //Assert
            if (changed == "Email")
            {
                service.Received(1).IsEmailExist("new@example.com");
                service.DidNotReceiveWithAnyArgs().IsPhoneNumberExist(Arg.Any<string>());
            }
            else
            {
                service.Received(1).IsPhoneNumberExist("09987654321");
                service.DidNotReceiveWithAnyArgs().IsEmailExist(Arg.Any<string>());
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(120)]
        public void SetAvatar_ShouldSetTrimmedName_AndIncrementVersion(int length)
        {
            //Arrange
            var user = ExistingUser();
            var version = user.Version;
            var image = new string('a', length);

            //Acct
            user.SetAvatar($"  {image}  ");

            //Assert
            user.AvatarName.Should().Be(image);
            user.Version.Should().Be(version + 1);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" \t\r\n ")]
        [InlineData("Long")]
        public void SetAvatar_ShouldRejectInvalidName_WithoutChangingState(string? value)
        {
            //Arrange
            var user = ExistingUser();
            var before = State(user);
            var image = value == "Long" ? new string('a', 121) : value;

            //Acct
            Action act = () => user.SetAvatar(image!);

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            State(user).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AddAddress_ShouldCopyValidatedDetails_AssignOwnerAndIncrementVersion(bool unsaved)
        {
            //Arrange
            var user = unsaved ? new UserBuilder().BuildRegistered() : ExistingUser();
            var details = Address(3, "New address");
            var version = user.Version;
            var count = user.Addresses.Count;

            //Acct
            user.AddAddress(details);

            //Assert
            user.Addresses.Should().HaveCount(count + 1);
            AssertAddress(user.Addresses.Last(), details);
            user.Addresses.Last().UserId.Should().Be(user.Id);
            user.Addresses.Last().ActiveAddress.Should().BeFalse();
            user.Version.Should().Be(version + 1);
        }

        [Fact]
        public void AddAddress_ShouldCreateIndependentEntities_FromSharedValueObject()
        {
            //Arrange
            var first = ExistingUser();
            var second = new UserBuilder().Build();
            AssignId(second, 73);
            var details = Address(3, "Shared details");

            //Acct
            first.AddAddress(details);
            second.AddAddress(details);

            //Assert
            first.Addresses.Last().Should().NotBeSameAs(second.Addresses.Single());
            first.Addresses.Last().UserId.Should().Be(42);
            second.Addresses.Single().UserId.Should().Be(73);
            AssertAddress(first.Addresses.Last(), details);
            AssertAddress(second.Addresses.Single(), details);
        }

        [Theory]
        [InlineData("Add")]
        [InlineData("Edit")]
        public void AddressChanges_ShouldRejectNullDetails_WithoutChangingState(string operation)
        {
            //Arrange
            var user = ExistingUser();
            var before = State(user);

            //Acct
            Action act = operation == "Add" ? () => user.AddAddress(null!) : () => user.EditAddress(null!, 10);

            //Assert
            act.Should().ThrowExactly<NullOrEmptyDomainException>();
            State(user).Should().BeEquivalentTo(before);
        }

        [Fact]
        public void EditAddress_ShouldUpdateOnlySelectedAddress_AndPreserveIdentityAndActivation()
        {
            //Arrange
            var user = ExistingUser();
            var selected = user.Addresses.First();
            var other = user.Addresses.Last();
            var otherBefore = AddressState(other);
            var details = Address(3, "Updated address");
            var version = user.Version;
            var createdAt = selected.CreatedAt;

            //Acct
            user.EditAddress(details, selected.Id);

            //Assert
            AssertAddress(selected, details);
            selected.Id.Should().Be(10);
            selected.UserId.Should().Be(42);
            selected.CreatedAt.Should().Be(createdAt);
            selected.ActiveAddress.Should().BeTrue();
            AddressState(other).Should().BeEquivalentTo(otherBefore);
            user.Addresses.Should().HaveCount(2);
            user.Version.Should().Be(version + 1);
        }

        public static IEnumerable<object[]> MissingAddresses()
        {
            foreach (var operation in new[] { "Edit", "Remove", "Activate" })
            foreach (var id in new long[] { -1, 0, 999 })
                yield return new object[] { operation, id };
        }

        [Theory]
        [MemberData(nameof(MissingAddresses))]
        public void AddressChanges_ShouldRejectMissingAddress_WithoutChangingState(string operation, long id)
        {
            //Arrange
            var user = ExistingUser();
            var before = State(user);
            var details = Address(3, "Updated");

            //Acct
            Action act = operation switch
            {
                "Edit" => () => user.EditAddress(details, id),
                "Remove" => () => user.RemoveAddress(id),
                _ => () => user.ActivateAddress(id)
            };

            //Assert
            act.Should().ThrowExactly<NullOrEmptyDomainException>();
            State(user).Should().BeEquivalentTo(before);
        }

        [Fact]
        public void RemoveAddress_ShouldRemoveOnlySelectedAddress_AndIncrementVersion()
        {
            //Arrange
            var user = ExistingUser();
            var retained = user.Addresses.Last();
            var version = user.Version;

            //Acct
            user.RemoveAddress(10);

            //Assert
            user.Addresses.Should().ContainSingle().Which.Should().BeSameAs(retained);
            user.Version.Should().Be(version + 1);

            //Acct
            Action repeat = () => user.RemoveAddress(10);

            //Assert
            repeat.Should().ThrowExactly<NullOrEmptyDomainException>();
            user.Version.Should().Be(version + 1);
        }

        [Theory]
        [InlineData(10)]
        [InlineData(20)]
        public void ActivateAddress_ShouldMakeOnlySelectedAddressActive_AndIncrementVersion(long id)
        {
            //Arrange
            var user = ExistingUser();
            var version = user.Version;

            //Acct
            user.ActivateAddress(id);

            //Assert
            user.Addresses.Where(x => x.ActiveAddress).Should().ContainSingle().Which.Id.Should().Be(id);
            user.Addresses.Should().HaveCount(2);
            user.Version.Should().Be(version + 1);
        }

        [Fact]
        public void SetRole_ShouldReplaceRoles_CopyInputAndAssignOwner()
        {
            //Arrange
            var user = ExistingUser();
            var role = new UserRole(2);
            var input = new List<UserRole> { role, new(3) };
            var version = user.Version;

            //Acct
            user.SetRole(input);
            input.Clear();

            //Assert
            user.Roles.Select(x => x.RoleId).Should().Equal(2, 3);
            user.Roles.First().Should().NotBeSameAs(role);
            user.Roles.Should().OnlyContain(x => x.UserId == 42);
            role.UserId.Should().Be(0);
            user.Version.Should().Be(version + 1);
        }

        [Fact]
        public void SetRole_ShouldAllowClearingAllRoles()
        {
            //Arrange
            var user = ExistingUser();
            var version = user.Version;

            //Acct
            user.SetRole(new());

            //Assert
            user.Roles.Should().BeEmpty();
            user.Version.Should().Be(version + 1);
        }

        [Theory]
        [InlineData("Null")]
        [InlineData("NullItem")]
        [InlineData("Duplicate")]
        public void SetRole_ShouldRejectInvalidCollection_WithoutChangingState(string invalid)
        {
            //Arrange
            var user = ExistingUser();
            var before = State(user);
            List<UserRole>? roles = invalid switch
            {
                "Null" => null, "NullItem" => new() { new(2), null! }, _ => new() { new(2), new(2) }
            };

            //Acct
            Action act = () => user.SetRole(roles!);

            //Assert
            if (invalid == "Duplicate") act.Should().ThrowExactly<InvalidDomainException>();
            else act.Should().ThrowExactly<NullOrEmptyDomainException>();
            State(user).Should().BeEquivalentTo(before);
        }

        [Fact]
        public void Collections_ShouldRejectExternalMutation()
        {
            //Arrange
            var user = ExistingUser();
            var before = State(user);

            //Acct
            Action clearRoles = () => ((IList<UserRole>)user.Roles).Clear();
            Action clearAddresses = () => ((IList<UserGeneralInformation>)user.Addresses).Clear();

            //Assert
            clearRoles.Should().ThrowExactly<NotSupportedException>();
            clearAddresses.Should().ThrowExactly<NotSupportedException>();
            State(user).Should().BeEquivalentTo(before);
        }

        private static string MaximumLengthEmail() => new string('a', 64) + "@" + new string('b', 63)
                                                      + "." + new string('c', 63) + "." + new string('d', 60) + ".ir";

        private static AddressDetails Address(long city, string text) =>
            new(city, "1234567890", text, "09123456789", "Name", "Family", "1234567891");

        private static User ExistingUser()
        {
            var user = new UserBuilder().Build();
            AssignId(user, 42);
            user.AddAddress(Address(1, "First address"));
            user.AddAddress(Address(2, "Second address"));
            AssignId(user.Addresses[0], 10);
            AssignId(user.Addresses[1], 20);
            user.ActivateAddress(10);
            user.SetRole(new() { new UserRole(1) });
            return user;
        }

        private static void AssignId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(entity, id);
        }

        private static void AssertAddress(UserGeneralInformation address, AddressDetails details)
        {
            address.CityId.Should().Be(details.CityId);
            address.PostalCode.Should().Be(details.PostalCode);
            address.PostalAddress.Should().Be(details.PostalAddress);
            address.PhoneNumber.Should().Be(details.PhoneNumber);
            address.Name.Should().Be(details.Name);
            address.Family.Should().Be(details.Family);
            address.NationalCode.Should().Be(details.NationalCode);
        }

        private static object AddressState(UserGeneralInformation address) => new
        {
            address.Id, address.UserId, address.CreatedAt, address.CityId, address.PostalCode,
            address.PostalAddress, address.PhoneNumber, address.Name, address.Family,
            address.NationalCode, address.ActiveAddress
        };

        private static object State(User user) => new
        {
            user.Id, user.CreatedAt, user.Name, user.Family, user.PhoneNumber, user.Email,
            user.Password, user.Gender, user.AvatarName, user.Version,
            Roles = user.Roles.Select(x => new { x.Id, x.UserId, x.RoleId, x.CreatedAt }).ToArray(),
            Addresses = user.Addresses.Select(AddressState).ToArray()
        };
    }
}