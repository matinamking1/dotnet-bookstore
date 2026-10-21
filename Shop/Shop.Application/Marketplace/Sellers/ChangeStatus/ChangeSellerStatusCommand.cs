using Common.Application;
using Shop.Domain.Marketplace.Sellers.Enums;

namespace Shop.Application.Marketplace.Sellers.ChangeStatus
{
    public record ChangeSellerStatusCommand : IBaseCommand
    {
        public long SellerId { get; private set; }
        public SellerStatus Status { get; private set; }

        public ChangeSellerStatusCommand(long sellerId, SellerStatus status)
        {
            SellerId = sellerId;
            Status = status;
        }
    }
}