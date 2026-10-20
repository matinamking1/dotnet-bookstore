using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Test.Infrastructure.Support
{
    internal static class FinancialGraph
    {
        public static async Task Create(SqlTestSession session, SqlTestDatabase database)
        {
            var user = await session.Context.Users.AsTracking().SingleAsync(x => x.Id == database.UserId);
            user.Edit("Name", "Family", "09123456789", user.Email, Gender.None, session.Get<IUserDomainService>());
            user.AddAddress(new AddressDetails(database.CityId, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891"));
            var role = new Role("Graph role", new() { new RolePermission(Permission.ManageCatalog) }, session.Get<IRoleDomainService>());
            session.Context.Add(role);
            session.Context.Comments.Add(new Shop.Domain.Catalog.Reviews.Comment(user.Id, database.BookId, "Database constraint review"));
            await session.Context.SaveChangesAsync();
            user.SetRole(new() { new UserRole(role.Id) });
            var book = await session.Context.Books.AsTracking().SingleAsync(x => x.Id == database.BookId);
            book.AddImage(new BookImage("gallery.jpg", 1));
            book.SetSpecification(new() { new BookSpecification("Language", "Persian") });
            var wallet = new WalletAccount(user.Id);
            var entry = wallet.RequestDeposit(10000.12m, "Deposit");
            wallet.ConfirmDeposit(entry, "graph-payment", SqlTestDatabase.Now);
            var wishlist = new Wishlist(user.Id);
            wishlist.Add(book.Id, null, 123.45m, BookCondition.Good);
            var paid = new Order(user.Id);
            paid.AddItem(database.ListingId, 12345.67m, 1, Snapshot(database));
            paid.ApplyDiscount(new Discount("Discount", 10));
            paid.Checkout(new OrderAddress(new AddressDetails(database.CityId, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891")),
                new ShippingMethod("Post", 100), SqlTestDatabase.Now, SqlTestDatabase.Now.AddMinutes(15));
            paid.ConfirmPayment("graph-order-payment", paid.TotalPrice, SqlTestDatabase.Now);
            var pending = new Order(user.Id);
            session.Context.AddRange(wallet, wishlist, paid, pending);
            await session.Context.SaveChangesAsync();
            var listing = await session.Context.Listings.AsTracking().SingleAsync(x => x.Id == database.ListingId);
            listing.Reserve(pending.Id, 1, SqlTestDatabase.Now, SqlTestDatabase.Now.AddMinutes(15));
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
        }

        public static PurchasedBook Snapshot(SqlTestDatabase database) => new PurchasedBook(database.BookId, database.EditionId, database.SellerId,
            "Historical title", "9780306406157", "Publisher", "Translator", "Shop", new Slug("seed-book"), "actual.jpg", BookCondition.Good, "Used");
    }
}
