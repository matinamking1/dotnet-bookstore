using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg.Enums;
using Shop.Domain.UserAgg.Services;

namespace Shop.Domain.UserAgg
{
    public class User : AggregateRoot
    {
        public string Name { get; private set; }
        public string Family { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }
        public Gender Gender { get; private set; }

        private readonly List<UserRole> _roles = new();
        private readonly List<Wallet> _wallets = new();
        private readonly List<UserGeneralInformation> _addresses = new();

        public IReadOnlyCollection<UserRole> Roles => _roles;
        public IReadOnlyCollection<Wallet> Wallets => _wallets;
        public IReadOnlyCollection<UserGeneralInformation> Addresses => _addresses;


        public User(string name, string family, string phoneNumber, string email, string password, Gender gender,
            IDomainUserService domainUserService)
        {
            CheckUniquenessForCreate(phoneNumber, email, domainUserService);

            Name = name;
            Family = family;
            PhoneNumber = phoneNumber;
            Email = email;
            Password = password;
            Gender = gender;
        }

        private User(string email, string password, IDomainUserService domainUserService)
        {
            EmailGuard(email);

            if (domainUserService.IsEmailExist(email))
                throw new InvalidDomainException("ایمیل موجود است");

            Email = email;
            Password = password;
        }

        public static User Register(string email, string password, IDomainUserService domainUserService)
        {
            return new User(email, password, domainUserService);
        }

        public void Edit(string name, string family, string phoneNumber, string email, Gender gender,
            IDomainUserService domainUserService)
        {
            CheckUniquenessForEdit(phoneNumber, email, domainUserService);

            Name = name;
            Family = family;
            PhoneNumber = phoneNumber;
            Email = email;
            Gender = gender;
        }

        public void AddAddress(UserGeneralInformation generalInformation)
        {
            generalInformation.UserId = Id;
            _addresses.Add(generalInformation);
        }

        public void EditAddress(UserGeneralInformation generalInformation)
        {
            RemoveAddress(generalInformation.Id);
            _addresses.Add(generalInformation);
        }

        public void RemoveAddress(long addressId)
        {
            var oldAddress = _addresses.FirstOrDefault(x => x.Id == addressId);

            if (oldAddress == null)
                throw new NullOrEmptyDomainException("Address Not Found");

            _addresses.Remove(oldAddress);
        }

        public void ChargeWallet(Wallet wallet)
        {
            wallet.UserId = Id;
            _wallets.Add(wallet);
        }

        public void SetRole(List<UserRole> roles)
        {
            roles.ForEach(x => x.UserId = Id);

            _roles.Clear();
            _roles.AddRange(roles);
        }

        private void PhoneNumberGuard(string phoneNumber)
        {
            NullOrEmptyDomainException.CheckString(phoneNumber, nameof(PhoneNumber));

            if (phoneNumber.Length != 11)
                throw new InvalidDomainException("شماره موبایل نامعبر است");

            if (!phoneNumber.All(char.IsDigit))
                throw new InvalidDomainException("شماره موبایل باید فقط شامل اعداد باشد.");
        }

        private void EmailGuard(string email)
        {
            NullOrEmptyDomainException.CheckString(email, nameof(Email));

            if (email.IsValidEmail() == false)
                throw new InvalidDomainException("ایمیل نامعبر است");
        }

        private void CheckUniquenessForCreate(string phoneNumber, string email, IDomainUserService domainUserService)
        {
            PhoneNumberGuard(phoneNumber);

            EmailGuard(email);

            if (domainUserService.IsPhoneNumberExist(phoneNumber))
                throw new InvalidDomainException("شماره موجود است");

            if (domainUserService.IsEmailExist(email))
                throw new InvalidDomainException("ایمیل موجود است");
        }

        private void CheckUniquenessForEdit(string phoneNumber, string email, IDomainUserService domainUserService)
        {
            PhoneNumberGuard(phoneNumber);

            EmailGuard(email);

            if (PhoneNumber != phoneNumber)
            {
                if (domainUserService.IsPhoneNumberExist(phoneNumber))
                {
                    throw new InvalidDomainException("شماره موجود است");
                }
            }

            if (Email != email)
            {
                if (domainUserService.IsEmailExist(email))
                {
                    throw new InvalidDomainException("ایمیل موجود است");
                }
            }
        }
    }
}