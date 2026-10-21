using Common.Application;

namespace Shop.Application.Customers.Users.RemoveAddress
{
    public record RemoveUserAddressCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long GeneralInformationId { get; private set; }

        public RemoveUserAddressCommand(long userId, long generalInformationId)
        {
            UserId = userId;
            GeneralInformationId = generalInformationId;
        }
    }
}