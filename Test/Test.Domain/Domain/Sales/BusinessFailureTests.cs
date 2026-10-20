using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wallets.Exceptions;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Exceptions;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Exceptions;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders.Enums;

namespace Test.Domain.Domain.Sales
{
    public class BusinessFailureTests
    {
        private static readonly DateTime Now = new(2026, 10, 16, 12, 0, 0, DateTimeKind.Utc);

        private static Order Checkout()
        {
            var order = new Order(1);
            order.AddItem(1, 100m, 1, new PurchasedBook(1, 2, 3, "Book", null, "Publisher", null,
                "Shop", new Slug("book"), "cover.jpg", BookCondition.New, "New"));
            order.Checkout(new OrderAddress(new AddressDetails(1, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891")),
                new ShippingMethod("Post", 0), Now, Now.AddMinutes(15));
            return order;
        }

        [Fact]
        public void Order_payment_and_state_failures_have_distinct_types_and_preserve_state()
        {
            var order = Checkout();
            var version = order.Version;
            Assert.Throws<OrderNotEditableDomainException>(() => order.ApplyDiscount(null));
            Assert.Throws<PaymentAmountMismatchDomainException>(() => order.ConfirmPayment("ref", 99, Now));
            Assert.Throws<OrderNotPayableDomainException>(() => order.ConfirmPayment("ref", 100, Now.AddMinutes(15)));
            Assert.Equal(version, order.Version);
            Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
            Assert.Null(order.PaymentReference);
            order.ConfirmPayment("ref", 100, Now);
            Assert.Throws<PaidOrderCancellationDomainException>(() => order.Cancel());
            Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
        }

        [Fact]
        public void Listing_reservation_failures_are_distinct_and_do_not_mutate_stock()
        {
            var listing = new Listing(1, 2, 1, 100, null, BookCondition.New, "New", null);
            listing.Activate(true);
            Assert.Throws<ReservationNotFoundDomainException>(() => listing.CommitReservation(1, Now));
            listing.Reserve(1, 1, Now, Now.AddMinutes(15));
            var version = listing.Version;
            Assert.Throws<InsufficientStockDomainException>(() => listing.Reserve(2, 1, Now, Now.AddMinutes(15)));
            Assert.Throws<ListingReservedDomainException>(() => listing.Edit(2, 100, null, BookCondition.New, "New", null, Now));
            Assert.Throws<ReservationExpiredDomainException>(() => listing.CommitReservation(1, Now.AddMinutes(15)));
            Assert.Equal(version, listing.Version);
            Assert.Equal(1, listing.Count);
            Assert.Single(listing.Reservations);
        }

        [Fact]
        public void Wallet_failures_are_distinct_and_do_not_change_balance_or_entries()
        {
            var wallet = new WalletAccount(1);
            Assert.Throws<WalletTransactionNotFoundDomainException>(() => wallet.ConfirmDeposit(Guid.NewGuid(), "ref", Now));
            Assert.Throws<InsufficientWalletBalanceDomainException>(() => wallet.Withdraw(1, "ref", "Purchase", Now));
            var transaction = wallet.RequestDeposit(10000, "Deposit");
            wallet.ConfirmDeposit(transaction, "deposit", Now);
            var version = wallet.Version;
            Assert.Throws<WalletReferenceConflictDomainException>(() => wallet.ConfirmDeposit(transaction, "other", Now));
            Assert.Throws<WalletReferenceConflictDomainException>(() => wallet.Withdraw(100, "deposit", "Purchase", Now));
            Assert.Equal(10000m, wallet.Balance);
            Assert.Equal(version, wallet.Version);
            Assert.Single(wallet.Entries);
        }
    }
}
