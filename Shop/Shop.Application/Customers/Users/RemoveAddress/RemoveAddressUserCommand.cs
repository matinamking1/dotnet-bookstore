using Common.Application;

namespace Shop.Application.Customers.Users.RemoveAddress
{
    public record RemoveAddressUserCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long GeneralInformationId { get; private set; }

        public RemoveAddressUserCommand(long userId, long generalInformationId)
        {
            UserId = userId;
            GeneralInformationId = generalInformationId;
        }
    }
}