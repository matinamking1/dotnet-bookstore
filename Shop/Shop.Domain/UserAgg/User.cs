using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg.Enums;
using Shop.Domain.UserAgg.Services;

namespace Shop.Domain.UserAgg
{
    public class User : AggregateRoot
    {
        private string _name;

        public string Name
        {
            get => _name;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Name));
                _name = value;
            }
        }

        private string _family;

        public string Family
        {
            get => _family;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Family));
                _family = value;
            }
        }

        private string _avatarName;

        public string AvatarName
        {
            get => _avatarName;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(AvatarName));
                _avatarName = value;
            }
        }

        public string PhoneNumber { get; private set; }
        public string Email { get; private set; }
        private string _password;

        public string Password
        {
            get => _password;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Password));
                _password = value;
            }
        }

        public Gender Gender { get; private set; }

        private readonly List<UserRole> _roles = new();
        private readonly List<Wallet> _wallets = new();
        private readonly List<UserGeneralInformation> _addresses = new();

        public IReadOnlyList<UserRole> Roles => _roles;
        public IReadOnlyList<Wallet> Wallets => _wallets;
        public IReadOnlyList<UserGeneralInformation> Addresses => _addresses;


        public User(string name, string family, string phoneNumber, string email, string password, Gender gender,
            IUserDomainService userDomainService)
        {
            CheckUniquenessForCreate(phoneNumber, email, userDomainService);

            Name = name;
            Family = family;
            PhoneNumber = phoneNumber;
            Email = email;
            Password = password;
            Gender = gender;
            AvatarName = "avatar.png";
        }

        private User(string email, string password, IUserDomainService userDomainService)
        {
            EmailGuard(email);

            if (userDomainService.IsEmailExist(email))
                throw new InvalidDomainException("ایمیل موجود است");

            Email = email;
            Password = password;
        }

        public static User Register(string email, string password, IUserDomainService userDomainService)
        {
            return new User(email, password, userDomainService);
        }

        public void Edit(string name, string family, string phoneNumber, string email, Gender gender,
            IUserDomainService userDomainService)
        {
            CheckUniquenessForEdit(phoneNumber, email, userDomainService);

            Name = name;
            Family = family;
            PhoneNumber = phoneNumber;
            Email = email;
            Gender = gender;
        }

        public void SetAvatar(string avatarName)
        {
            AvatarName = avatarName;
        }

        public void AddAddress(UserGeneralInformation generalInformation)
        {
            generalInformation.UserId = Id;
            _addresses.Add(generalInformation);
        }

        public void EditAddress(UserGeneralInformation generalInformation, long generalInformationId)
        {
            var oldGeneralInformation = Addresses.FirstOrDefault(x => x.Id == generalInformationId);

            if (oldGeneralInformation == null)
            {
                throw new InvalidDomainException("آدرس انتخاب شده اشتباه است");
            }

            oldGeneralInformation.Edit(generalInformation.CityId, generalInformation.PostalCode,
                generalInformation.PostalAddress, generalInformation.PhoneNumber, generalInformation.Name,
                generalInformation.Family, generalInformation.NationalCode);
        }

        public void RemoveAddress(long generalInformationId)
        {
            var oldAddress = _addresses.FirstOrDefault(x => x.Id == generalInformationId);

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

        private void CheckUniquenessForCreate(string phoneNumber, string email, IUserDomainService userDomainService)
        {
            PhoneNumberGuard(phoneNumber);

            EmailGuard(email);

            if (userDomainService.IsPhoneNumberExist(phoneNumber))
                throw new InvalidDomainException("شماره موجود است");

            if (userDomainService.IsEmailExist(email))
                throw new InvalidDomainException("ایمیل موجود است");
        }

        private void CheckUniquenessForEdit(string phoneNumber, string email, IUserDomainService userDomainService)
        {
            PhoneNumberGuard(phoneNumber);

            EmailGuard(email);

            if (PhoneNumber != phoneNumber)
            {
                if (userDomainService.IsPhoneNumberExist(phoneNumber))
                {
                    throw new InvalidDomainException("شماره موجود است");
                }
            }

            if (Email != email)
            {
                if (userDomainService.IsEmailExist(email))
                {
                    throw new InvalidDomainException("ایمیل موجود است");
                }
            }
        }
    }
}