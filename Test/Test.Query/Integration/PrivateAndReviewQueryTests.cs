using Shop.Query.Catalog.Reviews.Index;
using Shop.Query.Catalog.Reviews.Index.Filters;
using Shop.Query.Catalog.Reviews.Show;
using Shop.Query.Customers.Users.Show;
using Shop.Query.Customers.Wallets.Show;
using Shop.Query.Customers.Wishlists.Index;
using Shop.Query.Customers.Wishlists.Matches.Index;
using Shop.Query.Marketplace.Sellers.Show;
using Shop.Query.Sales.Orders.Index;
using Shop.Query.Sales.Orders.Index.Filters;
using Shop.Query.Sales.Orders.Show;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Enums;
using Shop.Query.Security;
using Test.Query.Support;

namespace Test.Query.Integration
{
    public class PrivateAndReviewQueryTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public PrivateAndReviewQueryTests(SqlTestDatabase database) => _database = database;

        [SqlServerTheory]
        [InlineData("user")]
        [InlineData("wallet")]
        [InlineData("wishlist")]
        [InlineData("matches")]
        [InlineData("seller-profile")]
        [InlineData("seller-listings")]
        [InlineData("order")]
        public async Task Personal_queries_cannot_read_another_owner_even_with_a_forged_request_id(string name)
        {
            //Arrange
            await using var session = await _database.OpenSession();
            _database.Identity.IsAdministrator = false; _database.Identity.UserId = _database.SecondUserId; _database.Identity.SellerId = null;
            //Acct
            Func<Task> action = () => session.Get<IMediator>().Send(QueryCases.All(_database)[name]());

            //Assert
            await Assert.ThrowsAsync<QueryAccessDeniedException>(action);
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Order_scope_is_applied_before_count_and_details_do_not_leak_another_customer()
        {
            //Arrange
            await using var session = await _database.OpenSession(); var mediator = session.Get<IMediator>();
            _database.Identity.IsAdministrator = false; _database.Identity.UserId = _database.SecondUserId;
            //Acct
            var page = await mediator.Send(new GetOrdersQuery(new OrderFilterParam()));
            //Assert
            Assert.Equal(0, page.EntityCount); Assert.Empty(page.Data);
            Assert.Null(await mediator.Send(new GetOrderByIdQuery(_database.PaidOrderId, _database.SecondUserId)));
            _database.Identity.UserId = _database.UserId;
            Assert.Equal(2, (await mediator.Send(new GetOrdersQuery(new OrderFilterParam()))).EntityCount);
        }

        [SqlServerFact]
        public async Task Wallet_uses_dapper_to_read_confirmed_balance_pending_entries_and_stable_pages()
        {
            //Arrange
            await using var session = await _database.OpenSession(); var mediator = session.Get<IMediator>();
            _database.Identity.IsAdministrator = false;
            //Acct
            var first = await mediator.Send(new GetWalletQuery(_database.UserId, Take: 1));
            var second = await mediator.Send(new GetWalletQuery(_database.UserId, Page: 2, Take: 1));
            //Assert
            Assert.NotNull(first); Assert.NotNull(second);
            Assert.Equal(10000.12m, first.Balance); Assert.Equal("IRR", first.Currency); Assert.Equal(2, first.TotalCount);
            Assert.NotEqual(Assert.Single(first.Entries).TransactionId, Assert.Single(second.Entries).TransactionId);
            Assert.Contains(first.Entries.Concat(second.Entries), x => !x.IsFinally && x.Reference == null && x.FinallyDate == null);
            var beyond = await mediator.Send(new GetWalletQuery(_database.UserId, Page: 3, Take: 1));
            Assert.NotNull(beyond); Assert.Equal(2, beyond.TotalCount); Assert.Empty(beyond.Entries);
            _database.Identity.UserId = _database.SecondUserId;
            Assert.Null(await mediator.Send(new GetWalletQuery(_database.SecondUserId)));
            Assert.Empty((await mediator.Send(new GetWishlistQuery(_database.SecondUserId))).Items);
            Assert.Empty((await mediator.Send(new GetWishlistMatchesQuery(_database.SecondUserId))).Items);
        }

        [SqlServerFact]
        public async Task Order_detail_is_a_complete_historical_snapshot_including_optional_pending_fields()
        {
            //Arrange
            await using var session = await _database.OpenSession(); var mediator = session.Get<IMediator>();
            var live = await session.Context.Books.AsTracking().SingleAsync();
            live.Edit(session.Get<IBookDomainService>(), "Changed live title", live.Description, live.CategoryId, live.SubCategoryId,
                live.SecondarySubCategoryId, live.Slug, live.SeoData);
            await session.Context.SaveChangesAsync(); session.Context.ChangeTracker.Clear();
            //Acct
            var detail = await mediator.Send(new GetOrderByIdQuery(_database.PaidOrderId, _database.UserId));

            //Assert
            Assert.NotNull(detail);
            Assert.Equal("Historical title", Assert.Single(detail.OrderItems).ProductOrderItem.ProductTitle);
            Assert.Equal(_database.EditionId, detail.OrderItems[0].ProductOrderItem.BookEditionId);
            Assert.Equal("Snapshot address", detail.OrderAddress?.PostalAddress);
            Assert.Equal(12435.67m, detail.TotalPrice); Assert.Equal(10m, detail.Discount?.DiscountAmount);
            Assert.Equal(100m, detail.ShippingMethod?.ShippingCost); Assert.Equal(_database.SellerId, Assert.Single(detail.Shipments).SellerId);
            var pending = await mediator.Send(new GetOrderByIdQuery(_database.PendingOrderId, _database.UserId)); Assert.NotNull(pending);
            Assert.Null(pending.OrderAddress); Assert.Null(pending.ShippingMethod); Assert.Null(pending.Discount); Assert.Empty(pending.Shipments);
            Assert.Null(await mediator.Send(new GetOrderByIdQuery(long.MaxValue, _database.UserId)));
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Public_reviews_hide_unapproved_rows_while_owner_and_admin_can_read_them()
        {
            //Arrange
            await using var session = await _database.OpenSession();
            var pending = new Comment(_database.UserId, _database.BookId, "Pending review");
            session.Context.Add(pending); await session.Context.SaveChangesAsync(); session.Context.ChangeTracker.Clear();
            var mediator = session.Get<IMediator>();
            _database.Identity.IsAdministrator = false; _database.Identity.UserId = _database.SecondUserId;
            //Acct
            var actual = await mediator.Send(new GetCommentByIdQuery { CommentId = pending.Id });

            //Assert
            Assert.Null(actual);
            var publicRows = await mediator.Send(new GetCommentsQuery(new CommentFilterParam { UserId = _database.UserId }));
            Assert.Equal(1, publicRows.EntityCount); Assert.Equal(CommentStatus.Accepted, Assert.Single(publicRows.Data).CommentStatus);
            _database.Identity.UserId = null;
            Assert.Equal(1, (await mediator.Send(new GetCommentsQuery(new CommentFilterParam()))).EntityCount);
            _database.Identity.UserId = _database.UserId;
            Assert.NotNull(await mediator.Send(new GetCommentByIdQuery { CommentId = pending.Id }));
            Assert.Equal(2, (await mediator.Send(new GetCommentsQuery(new CommentFilterParam()))).EntityCount);
            _database.Identity.IsAdministrator = true;
            var adminRows = await mediator.Send(new GetCommentsQuery(new CommentFilterParam { CommentStatus = CommentStatus.Pending, BookId = _database.BookId }));
            Assert.Equal(pending.Id, Assert.Single(adminRows.Data).Id);
        }

        [SqlServerFact]
        public async Task Legacy_filters_use_day_ranges_and_correct_metadata_without_null_rows()
        {
            //Arrange
            await using var session = await _database.OpenSession(); var mediator = session.Get<IMediator>();
            var day = (await session.Context.Orders.FirstAsync()).CreatedAt.Date;
            //Acct
            var first = await mediator.Send(new GetOrdersQuery(new OrderFilterParam { StartDate = day, EndDate = day, PageId = 1, Take = 1 }));
            var second = await mediator.Send(new GetOrdersQuery(new OrderFilterParam { StartDate = day, EndDate = day, PageId = 2, Take = 1 }));
            //Assert
            Assert.Equal(2, first.EntityCount); Assert.Equal(2, first.PageCount); Assert.Single(first.Data); Assert.Single(second.Data);
            Assert.NotEqual(first.Data[0].Id, second.Data[0].Id);
            Assert.Empty((await mediator.Send(new GetOrdersQuery(new OrderFilterParam { EndDate = day.AddDays(-1) }))).Data);
            Assert.Empty((await mediator.Send(new GetCommentsQuery(new CommentFilterParam { StartDate = day.AddDays(1) }))).Data);
            Assert.Empty((await mediator.Send(new GetCommentsQuery(new CommentFilterParam { BookId = long.MaxValue }))).Data);
            var review = await mediator.Send(new GetCommentByIdQuery { CommentId = _database.CommentId }); Assert.NotNull(review);
            Assert.Equal("Seed book", review.ProductTitle); Assert.Equal("Approved review", review.Text);
            var profile = await mediator.Send(new GetUserProfileQuery(_database.UserId)); Assert.NotNull(profile);
            Assert.Null(profile.Name); Assert.Single(profile.Addresses); Assert.Equal(_database.RoleId, Assert.Single(profile.RoleIds));
            Assert.Null(await mediator.Send(new GetSellerByIdQuery(long.MaxValue)));
        }
    }
}
