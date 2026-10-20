using Shop.Domain.Sales.Orders.ValueObject;

namespace Test.Domain.Domain.Sales.Orders.Builder.ValueObject
{
    internal sealed class DiscountBuilder
    {
        private string _discountTitle = "Test Discount";
        private decimal _discountAmount = 10000m;

        public DiscountBuilder SetDiscountTitle(string discountTitle)
        {
            _discountTitle = discountTitle;
            return this;
        }

        public DiscountBuilder SetDiscountAmount(decimal discountAmount)
        {
            _discountAmount = discountAmount;
            return this;
        }

        public Discount Build()
        {
            return new Discount(_discountTitle, _discountAmount);
        }
    }
}