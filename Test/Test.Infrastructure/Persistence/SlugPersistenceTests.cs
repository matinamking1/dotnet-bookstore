using Common.Domain.Exceptions;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Shared.ValueObject;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class SlugPersistenceTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public SlugPersistenceTests(SqlTestDatabase database) => _database = database;

        [SqlServerFact]
        public async Task Slug_values_round_trip_as_existing_string_columns_for_all_catalog_roots()
        {
            await using var session = await _database.OpenSession();
            var book = await session.Get<IBookRepository>().GetTracking(_database.BookId);
            Assert.NotNull(book);
            book.Edit(session.Get<IBookDomainService>(), book.Title, book.Description, book.CategoryId,
                book.SubCategoryId, book.SecondarySubCategoryId, new Slug(" New Book! "), book.SeoData);
            var category = await session.Context.Categories.AsTracking().SingleAsync(x => x.Id == _database.CategoryId);
            category.Edit(category.Title, new Slug(" New Category! "), category.SeoData, session.Get<ICategoryDomainService>());
            var author = await session.Context.Authors.AsTracking().SingleAsync();
            author.Edit(session.Get<IAuthorDomainService>(), author.Name, new Slug(" New Author! "), author.Biography);
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();

            Assert.Equal(new Slug("new-book"), (await session.Context.Books.SingleAsync()).Slug);
            Assert.Equal(new Slug("new-category"), (await session.Context.Categories.SingleAsync(x => x.Id == _database.CategoryId)).Slug);
            Assert.Equal(new Slug("new-author"), (await session.Context.Authors.SingleAsync()).Slug);
            Assert.Equal("new-book", await session.Context.Database.GetDbConnection()
                .QuerySingleAsync<string>("SELECT [Slug] FROM [catalog].[Books]", transaction: session.Context.Database.CurrentTransaction!.GetDbTransaction()));
        }

        [SqlServerFact]
        public async Task Uniqueness_services_compare_value_objects_in_sql()
        {
            await using var session = await _database.OpenSession();
            var books = session.Get<IBookDomainService>();
            var categories = session.Get<ICategoryDomainService>();
            var authors = session.Get<IAuthorDomainService>();
            Assert.True(books.SlugIsExist(new Slug(" SEED-BOOK! ")));
            Assert.True(categories.SlugIsExist(new Slug(" SEED-ROOT! ")));
            Assert.True(authors.SlugIsInUse(new Slug(" SEED-AUTHOR! "), 0));
            Assert.False(authors.SlugIsInUse(new Slug("seed-author"), _database.AuthorId));
            Assert.Throws<SlugIsDuplicateDomainException>(() => new Author(authors, "Other", new Slug("Seed-Author!")));
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Historical_snapshot_url_survives_materialization_and_conversion_back_to_sql()
        {
            await using var session = await _database.OpenSession();
            await FinancialGraph.Create(session, _database);
            const string historical = "Legacy/Book.Title";
            await session.Context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE [order].[OrderItems] SET [Book_Slug]={historical}");
            var order = await session.Context.Orders.AsTracking().SingleAsync(x => x.PaymentReference != null);
            var snapshot = Assert.Single(order.OrderItems).Book;
            Assert.Equal(historical, snapshot.Slug.Value);
            session.Context.Entry(snapshot).Property(x => x.Slug).IsModified = true;
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            var persisted = await session.Context.Orders.SingleAsync(x => x.PaymentReference != null);
            Assert.Equal(historical, Assert.Single(persisted.OrderItems).Book.Slug.Value);
        }
    }
}
