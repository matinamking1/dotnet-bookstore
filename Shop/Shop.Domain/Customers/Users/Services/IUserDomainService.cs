namespace Shop.Domain.Customers.Users.Services
{
    public interface IUserDomainService
    {
        public bool IsEmailExist(string email);
        public bool IsPhoneNumberExist(string phoneNumber);
    }
}