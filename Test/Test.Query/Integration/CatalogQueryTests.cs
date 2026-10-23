using Shop.Query.Catalog.Editions.Show;
using Shop.Query.Marketplace.Listings.Books.Index;
using Shop.Query.Marketplace.Listings.Show;
using Shop.Query.Catalog.Books.Index.Search;
using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Query.Catalog;
using Shop.Query.Catalog.Books;
using Test.Query.Support;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Query.Catalog.Books.Show;

namespace Test.Query.Integration
{
    public class CatalogQueryTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public CatalogQueryTests(SqlTestDatabase database) => _database = database;

        [SqlServerTheory]
        [InlineData("text", "Seed", 1)]
        [InlineData("text", "missing", 0)]
        [InlineData("author", "Author", 1)]
        [InlineData("author", "missing", 0)]
        [InlineData("publisher", "Publisher", 1)]
        [InlineData("publisher", "missing", 0)]
        [InlineData("translator", "Translator", 1)]
        [InlineData("translator", "missing", 0)]
        [InlineData("isbn", "0-306-40615-2", 1)]
        [InlineData("isbn", "9780140328721", 0)]
        [InlineData("condition", "good", 1)]
        [InlineData("condition", "new", 0)]
        [InlineData("price", "equal", 1)]
        [InlineData("price", "below", 0)]
        [InlineData("text", "'; DROP TABLE Books;--", 0)]
        public async Task Search_filters_are_executed_in_sql_and_count_matches_the_filtered_offers(string filter, string value, int expected)
        {
            //Arrange
            await using var session = await _database.OpenSession();
            var query = new SearchBooksQuery();
            query = filter switch
            {
                "text" => query with { Text = value }, "author" => query with { Author = value },
                "publisher" => query with { Publisher = value }, "translator" => query with { Translator = value },
                "isbn" => query with { Isbn = value }, "condition" => query with { Condition = value == "good" ? BookCondition.Good : BookCondition.New },
                _ => query with { MaximumPrice = value == "equal" ? 12345.67m : 12345.66m }
            };
            //Acct
            var result = await session.Get<IMediator>().Send(query);
            //Assert
            Assert.Equal(expected, result.TotalCount); Assert.Equal(expected, result.Items.Count);
            Assert.Equal(1, await session.Context.Books.CountAsync());
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerTheory]
        [InlineData("inactive", 0)]
        [InlineData("rejected-seller", 0)]
        [InlineData("zero-stock", 0)]
        [InlineData("reserved", 0)]
        [InlineData("expired", 1)]
        public async Task Public_offers_respect_seller_status_stock_and_reservation_expiry(string scenario, int expected)
        {
            //Arrange
            await using var session = await _database.OpenSession();
            var listing = await session.Context.Listings.AsTracking().SingleAsync();
            if (scenario == "inactive") listing.Deactivate();
            if (scenario == "zero-stock") listing.Edit(0, listing.Price, null, listing.Condition, listing.ConditionDescription, listing.ActualImageName, SqlTestDatabase.Now);
            if (scenario == "reserved") listing.Reserve(_database.PendingOrderId, 3, SqlTestDatabase.Now, SqlTestDatabase.Now.AddMinutes(1));
            if (scenario == "expired") listing.Reserve(_database.PendingOrderId, 3, SqlTestDatabase.Now.AddMinutes(-1), SqlTestDatabase.Now);
            if (scenario == "rejected-seller")
                (await session.Context.Sellers.AsTracking().SingleAsync()).ChangeStatus(SellerStatus.Rejected);
            await session.Context.SaveChangesAsync(); session.Context.ChangeTracker.Clear();
            //Acct
            var result = await session.Get<IMediator>().Send(new SearchBooksQuery());
            //Assert
            Assert.Equal(expected, result.TotalCount);
            if (expected > 0) Assert.Equal(3, Assert.Single(result.Items).AvailableCount);
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Tied_prices_have_stable_pages_and_multiple_matching_authors_do_not_duplicate_offers()
        {
            //Arrange
            await using var session = await _database.OpenSession();
            var book = await session.Context.Books.AsTracking().SingleAsync();
            var another = new Author(session.Get<IAuthorDomainService>(), "Another Author", new Slug("another-author"));
            session.Context.Add(another);
            await session.Context.SaveChangesAsync();
            book.SetAuthors(new[] { _database.AuthorId, another.Id });
            for (var i = 0; i < 2; i++)
            {
                var listing = new Listing(_database.SellerId, _database.EditionId, 1, 12345.67m, null, BookCondition.New, "New", null);
                listing.Activate(true); session.Context.Add(listing);
            }
            await session.Context.SaveChangesAsync(); session.Context.ChangeTracker.Clear();
            var mediator = session.Get<IMediator>();
            //Acct
            var first = await mediator.Send(new SearchBooksQuery(Author: "Author", Page: 1, Take: 2));
            var second = await mediator.Send(new SearchBooksQuery(Author: "Author", Page: 2, Take: 2));
            //Assert
            Assert.Equal(3, first.TotalCount); Assert.Equal(3, second.TotalCount);
            Assert.Equal(2, first.Items.Count); Assert.Single(second.Items);
            Assert.Empty(first.Items.Select(x => x.ListingId).Intersect(second.Items.Select(x => x.ListingId)));
            var ids = first.Items.Concat(second.Items).Select(x => x.ListingId).ToArray();
            Assert.Equal(ids.OrderBy(x => x), ids);
            var beyond = await mediator.Send(new SearchBooksQuery(Page: 100, Take: 2));
            Assert.Equal(3, beyond.TotalCount); Assert.Empty(beyond.Items);
        }

        [SqlServerFact]
        public async Task Sql_rounding_matches_domain_half_unit_rule_and_combined_filters()
        {
            //Arrange
            await using var session = await _database.OpenSession();
            var listing = await session.Context.Listings.AsTracking().SingleAsync();
            listing.Edit(3, 1.05m, 50, BookCondition.Good, "Used", "actual.jpg", SqlTestDatabase.Now);
            var expected = listing.SalePrice;
            await session.Context.SaveChangesAsync(); session.Context.ChangeTracker.Clear();
            //Acct
            var result = await session.Get<IMediator>().Send(new SearchBooksQuery(Text: "Seed", Author: "Author", Publisher: "Publisher",
                Translator: "Translator", Isbn: "0-306-40615-2", Condition: BookCondition.Good, MaximumPrice: 0.53m));
            //Assert
            Assert.Equal(0.53m, expected); Assert.Equal(expected, Assert.Single(result.Items).Price);
            Assert.Empty((await session.Get<IMediator>().Send(new SearchBooksQuery(MaximumPrice: 0.52m))).Items);
        }

        [SqlServerFact]
        public async Task Details_include_owned_content_and_missing_records_are_nullable()
        {
            //Arrange
            await using var session = await _database.OpenSession(); var mediator = session.Get<IMediator>();
            //Acct
            var book = await mediator.Send(new GetBookByIdQuery(_database.BookId));

            //Assert
            Assert.NotNull(book);
            Assert.Equal("Author", Assert.Single(book.Authors).Name); Assert.Equal("gallery.jpg", Assert.Single(book.Images).ImageName);
            Assert.Equal("Persian", Assert.Single(book.Specifications).Value); Assert.NotNull(book.SeoData);
            Assert.Null(await mediator.Send(new GetBookByIdQuery(long.MaxValue)));
            Assert.Null(await mediator.Send(new GetBookEditionByIdQuery(long.MaxValue)));
            Assert.Null(await mediator.Send(new GetListingByIdQuery(long.MaxValue)));
            var offers = await mediator.Send(new GetBookOffersQuery(_database.BookId)); Assert.Single(offers.Items);
            var details = await mediator.Send(new GetListingByIdQuery(_database.ListingId)); Assert.NotNull(details);
            Assert.Equal("actual.jpg", details.ImageName);
        }
    }
}
