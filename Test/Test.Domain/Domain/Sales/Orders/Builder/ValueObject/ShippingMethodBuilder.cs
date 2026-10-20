using Shop.Domain.Sales.Orders.ValueObject;

namespace Test.Domain.Domain.Sales.Orders.Builder.ValueObject
{
    internal sealed class ShippingMethodBuilder
    {
        private string _shippingType = "Post";
        private decimal _shippingCost = 10000m;

        public ShippingMethodBuilder SetShippingType(string shippingType)
        {
            _shippingType = shippingType;
            return this;
        }

        public ShippingMethodBuilder SetShippingCost(decimal shippingCost)
        {
            _shippingCost = shippingCost;
            return this;
        }

        public ShippingMethod Build()
        {
            return new ShippingMethod(_shippingType, _shippingCost);
        }
    }
}