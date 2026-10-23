using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Domain.Customers.Users
{
    public sealed class User : AggregateRoot
    {
        public string? Name { get; private set; }
        public string? Family { get; private set; }
        public string AvatarName { get; private set; } = "avatar.png";
        public string? PhoneNumber { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public Gender Gender { get; private set; }
        public long Version { get; private set; }
        private readonly List<UserRole> _roles = new();
        private readonly List<UserGeneralInformation> _addresses = new();
        public IReadOnlyList<UserRole> Roles => _roles.AsReadOnly();
        public IReadOnlyList<UserGeneralInformation> Addresses => _addresses.AsReadOnly();

        private User()
        {
        }

        public User(string name, string family, string phoneNumber, string email, string password, Gender gender,
            IUserDomainService service)
        {
            Password = DomainGuard.Text(password, nameof(Password), 512);
            Edit(name, family, phoneNumber, email, gender, service);
        }

        public static User Register(string email, string password, IUserDomainService service)
        {
            email = NormalizeEmail(email);
            if (service.IsEmailExist(email)) throw new InvalidDomainException("ایمیل تکراری است");
            return new User { Email = email, Password = DomainGuard.Text(password, nameof(Password), 512) };
        }

        public void Edit(string name, string family, string phoneNumber, string email, Gender gender,
            IUserDomainService service)
        {
            var validName = DomainGuard.Text(name, nameof(Name), 80);
            var validFamily = DomainGuard.Text(family, nameof(Family), 80);
            var phone = DomainGuard.Phone(phoneNumber);
            email = NormalizeEmail(email);
            DomainGuard.EnumValue(gender);
            if (PhoneNumber != phone && service.IsPhoneNumberExist(phone))
                throw new InvalidDomainException("شماره تکراری است");
            if (Email != email && service.IsEmailExist(email)) throw new InvalidDomainException("ایمیل تکراری است");
            Name = validName;
            Family = validFamily;
            PhoneNumber = phone;
            Email = email;
            Gender = gender;
            Version++;
        }

        public void SetAvatar(string avatarName)
        {
            AvatarName = DomainGuard.Text(avatarName, nameof(AvatarName), 120);
            Version++;
        }

        public void AddAddress(AddressDetails address)
        {
            DomainGuard.Required(address, nameof(address));
            _addresses.Add(new UserGeneralInformation(address) { UserId = Id });
            Version++;
        }

        public void EditAddress(AddressDetails address, long id)
        {
            DomainGuard.Required(address, nameof(address));
            Address(id).Edit(address);
            Version++;
        }

        public void RemoveAddress(long id)
        {
            _addresses.Remove(Address(id));
            Version++;
        }

        public void ActivateAddress(long id)
        {
            var selected = Address(id);
            foreach (var address in _addresses) address.SetActive(address == selected);
            Version++;
        }

        public void ChangePasswordHash(string passwordHash)
        {
            Password = DomainGuard.Text(passwordHash, nameof(passwordHash), 512);
            Version++;
        }

        public void SetRole(List<UserRole> roles)
        {
            roles = DomainGuard.Items(roles, nameof(roles));
            if (roles.Select(x => x.RoleId).Distinct().Count() != roles.Count)
                throw new InvalidDomainException("نقش تکراری است");
            var copy = roles.Select(x => new UserRole(x.RoleId) { UserId = Id }).ToList();
            _roles.Clear();
            _roles.AddRange(copy);
            Version++;
        }

        private UserGeneralInformation Address(long id) => _addresses.FirstOrDefault(x => x.Id == id)
                                                           ?? throw new NullOrEmptyDomainException("آدرس وجود ندارد");

        private static string NormalizeEmail(string email)
        {
            email = DomainGuard.Text(email, nameof(Email), 256).ToLowerInvariant();
            if (!email.IsValidEmail()) throw new InvalidDomainException("ایمیل نامعتبر است");
            return email;
        }
    }
}