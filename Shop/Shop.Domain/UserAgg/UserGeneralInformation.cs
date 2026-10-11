using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.UserAgg
{
    public class UserGeneralInformation : BaseEntity
    {
        public long UserId { get; internal set; }
        public long CityId { get; private set; }
        public string PostalCode { get; private set; }
        public string PostalAddress { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Name { get; private set; }
        public string Family { get; private set; }
        private string _nationalCode;

        public string NationalCode
        {
            get => _nationalCode;
            private set
            {
                if (!NationalCode.IsValidNationalCode())
                {
                    throw new InvalidDomainException("کد ملی نامعتبر است");
                }

                _nationalCode = value;
            }
        }

        public bool ActiveAddress { get; private set; }
        public bool IsDeleted { get; private set; }

        public UserGeneralInformation(long city, string postalCode, string postalAddress,
            string phoneNumber, string name, string family, string nationalCode)
        {
            CityId = city;
            PostalCode = postalCode;
            PostalAddress = postalAddress;
            PhoneNumber = phoneNumber;
            Name = name;
            Family = family;
            NationalCode = nationalCode;
            IsDeleted = false;
        }

        public void Edit(long city, string postalCode, string postalAddres,
            string phoneNumber, string name, string family, string natioalCode)
        {
            CityId = city;
            PostalCode = postalCode;
            PostalAddress = postalAddres;
            PhoneNumber = phoneNumber;
            Name = name;
            Family = family;
            NationalCode = natioalCode;
            ActiveAddress = false;
        }

        public void SetActive()
        {
            ActiveAddress = true;
        }

        public void SetDelete()
        {
            IsDeleted = true;
        }

        public void Guard()
        {
        }
    }
}