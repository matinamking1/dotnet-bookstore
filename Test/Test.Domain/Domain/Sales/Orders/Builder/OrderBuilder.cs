using Shop.Domain.Sales.Orders;

namespace Test.Domain.Domain.Sales.Orders.Builder
{
    internal sealed class OrderBuilder
    {
        private long _userId = 1;

        public OrderBuilder SetUserId(long userId)
        {
            _userId = userId;
            return this;
        }

        public Order Build()
        {
            return new Order(_userId);
        }
    }
}