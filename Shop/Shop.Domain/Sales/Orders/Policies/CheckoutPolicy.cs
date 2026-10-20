using Common.Domain.Exceptions;
using Shop.Domain.Sales.Orders.ValueObject;

namespace Shop.Domain.Sales.Orders.Policies
{
    public sealed class CheckoutPolicy
    {
        public ShippingMethod PerSellerShipping { get; }
        public TimeSpan ReservationDuration { get; }

        public CheckoutPolicy(ShippingMethod perSellerShipping, TimeSpan reservationDuration)
        {
            DomainGuard.Required(perSellerShipping, nameof(perSellerShipping));
            if (reservationDuration <= TimeSpan.Zero || reservationDuration > TimeSpan.FromDays(1))
                throw new InvalidDomainException("مدت رزرو باید مثبت و حداکثر یک روز باشد");
            PerSellerShipping = perSellerShipping;
            ReservationDuration = reservationDuration;
        }
    }
}