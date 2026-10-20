using Shop.Domain.Sales.Orders.Policies;
using Shop.Domain.Sales.Orders.ValueObject;
using Test.Domain.Domain.Sales.Orders.Builder.ValueObject;

namespace Test.Domain.Domain.Sales.Orders.Builder.Policies
{
    internal sealed class CheckoutPolicyBuilder
    {
        private ShippingMethod _perSellerShipping = new ShippingMethodBuilder().Build();
        private TimeSpan _reservationDuration = TimeSpan.FromMinutes(15);

        public CheckoutPolicyBuilder SetPerSellerShipping(ShippingMethod perSellerShipping)
        {
            _perSellerShipping = perSellerShipping;
            return this;
        }

        public CheckoutPolicyBuilder SetReservationDuration(TimeSpan reservationDuration)
        {
            _reservationDuration = reservationDuration;
            return this;
        }

        public CheckoutPolicy Build()
        {
            return new CheckoutPolicy(_perSellerShipping, _reservationDuration);
        }
    }
}