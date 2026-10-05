using Common.Domain;

namespace Shop.Domain.UserAgg
{
    public class UserAddress : BaseEntity
    {
        public long UserId { get; internal set; }
        public string State { get; private set; }
        public string City { get; private set; }
        public string PostalCode { get; private set; }
        public string PostalAddres { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Name { get; private set; }
        public string Family { get; private set; }
        public string NatioalCode { get; private set; }
        public bool ActiveAddress { get; private set; }

        public UserAddress(long userId, string state, string city, string postalCode, string postalAddres,
            string phoneNumber, string name, string family, string natioalCode)
        {
            UserId = userId;
            State = state;
            City = city;
            PostalCode = postalCode;
            PostalAddres = postalAddres;
            PhoneNumber = phoneNumber;
            Name = name;
            Family = family;
            NatioalCode = natioalCode;
        }

        public void Edit(long userId, string state, string city, string postalCode, string postalAddres,
            string phoneNumber, string name, string family, string natioalCode)
        {
            UserId = userId;
            State = state;
            City = city;
            PostalCode = postalCode;
            PostalAddres = postalAddres;
            PhoneNumber = phoneNumber;
            Name = name;
            Family = family;
            NatioalCode = natioalCode;
            ActiveAddress = false;
        }

        public void SetActive()
        {
            ActiveAddress = true;
        }

        public void Guard()
        {
        }
    }
}