using NSubstitute;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Customers.Users.Services;

namespace Test.Domain.Domain.Customers.Users.Builder
{
    internal sealed class UserBuilder
    {
        private readonly IUserDomainService _service = Substitute.For<IUserDomainService>();
        private string _name = "Test";
        private string _family = "User";
        private string _phoneNumber = "09123456789";
        private string _email = "user@example.com";
        private string _passwordHash = "test-password-hash";
        private Gender _gender = Gender.None;

        public UserBuilder()
        {
            _service.IsEmailExist(Arg.Any<string>()).Returns(false);
            _service.IsPhoneNumberExist(Arg.Any<string>()).Returns(false);
        }

        public UserBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public UserBuilder SetFamily(string family)
        {
            _family = family;
            return this;
        }

        public UserBuilder SetPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        public UserBuilder SetEmail(string email)
        {
            _email = email;
            return this;
        }

        public UserBuilder SetPasswordHash(string passwordHash)
        {
            _passwordHash = passwordHash;
            return this;
        }

        public UserBuilder SetGender(Gender gender)
        {
            _gender = gender;
            return this;
        }

        public UserBuilder SetServiceIsEmailExist(bool exists)
        {
            _service.IsEmailExist(Arg.Any<string>()).Returns(exists);
            return this;
        }

        public UserBuilder SetServiceIsPhoneNumberExist(bool exists)
        {
            _service.IsPhoneNumberExist(Arg.Any<string>()).Returns(exists);
            return this;
        }

        public User Build()
        {
            return new User(_name, _family, _phoneNumber, _email, _passwordHash, _gender, _service);
        }

        public User BuildRegistered()
        {
            return User.Register(_email, _passwordHash, _service);
        }
    }
}