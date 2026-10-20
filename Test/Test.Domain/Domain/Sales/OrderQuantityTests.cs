using Shop.Domain.Shared.ValueObject;
using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Test.Domain.Domain.Sales
{
    public class OrderQuantityTests
    {
        private static PurchasedBook Snapshot() => new PurchasedBook(1, 2, 3, "Book", null, "Publisher", null,
            "Shop", new Slug("book"), "cover.jpg", BookCondition.New, "New");

        [Fact]
        public void Adding_another_listing_cannot_overflow_total_quantity()
        {
            var order = new Order(1);
            order.AddItem(1, 0.01m, int.MaxValue, Snapshot());
            var version = order.Version;
            Assert.Throws<InvalidDomainException>(() => order.AddItem(2, 0.01m, 1, Snapshot()));
            Assert.Equal(int.MaxValue, order.ItemCount);
            Assert.Single(order.OrderItems);
            Assert.Equal(version, order.Version);
        }

        [Fact]
        public void Changing_a_listing_cannot_overflow_total_quantity()
        {
            var order = new Order(1);
            order.AddItem(1, 0.01m, int.MaxValue - 1, Snapshot());
            order.AddItem(2, 0.01m, 1, Snapshot());
            typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(order.OrderItems[1], 2L);
            var version = order.Version;
            Assert.Throws<InvalidDomainException>(() => order.ChangeCountItem(2, 2));
            Assert.Equal(1, order.OrderItems[1].Count);
            Assert.Equal(int.MaxValue, order.ItemCount);
            Assert.Equal(version, order.Version);
        }
    }
}
