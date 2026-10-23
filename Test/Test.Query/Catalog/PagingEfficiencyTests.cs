using System.Data.Common;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Catalog.Authors.Index;
using Shop.Query.Catalog.Authors.Books.Index;
using Shop.Query.Catalog.Books.Index;
using Shop.Query.Catalog.Books.Index.Search;
using Shop.Query.Security;
using Test.Query.Support;

namespace Test.Query.Catalog
{
    public class PagingEfficiencyTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public PagingEfficiencyTests(SqlTestDatabase database) => _database = database;

        [SqlServerTheory]
        [InlineData("authors", 1, false, 2, 1)]
        [InlineData("authors", 100, false, 1, 0)]
        [InlineData("authors", 1, true, 1, 0)]
        [InlineData("books", 1, false, 2, 1)]
        [InlineData("books", 100, false, 1, 0)]
        [InlineData("books", 1, true, 1, 0)]
        [InlineData("author-books", 1, false, 2, 1)]
        [InlineData("author-books", 100, false, 1, 0)]
        [InlineData("author-books", 1, true, 1, 0)]
        [InlineData("search", 1, false, 2, 1)]
        [InlineData("search", 100, false, 1, 0)]
        [InlineData("search", 1, true, 1, 0)]
        public async Task Handle_WhenPaging_ExecutesOnlyNecessarySql(string feature, int page, bool missing,
            int expectedCommands, int expectedItems)
        {
            //Arrange
            using var scope = _database.CreateScope();
            var configured = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var counter = new CommandCounter();
            await using var context = new ShopContext(new DbContextOptionsBuilder<ShopContext>()
                .UseSqlServer(configured.Database.GetConnectionString()).AddInterceptors(counter).Options);
            var text = missing ? "No matching title" : "  " + (feature == "authors" ? "Author" : "Seed") + "  ";
            var access = scope.ServiceProvider.GetRequiredService<QueryAccess>();
            var total = -1;
            var itemCount = -1;

            //Acct
            switch (feature)
            {
                case "authors":
                    Capture(await new GetAuthorsQueryHandler(context).Handle(new GetAuthorsQuery(page, 10, text), default));
                    break;
                case "books":
                    Capture(await new GetBooksQueryHandler(context, access).Handle(new GetBooksQuery(page, 10, text), default));
                    break;
                case "author-books":
                    Capture(await new GetAuthorBooksQueryHandler(context).Handle(
                        new GetAuthorBooksQuery(missing ? long.MaxValue : _database.AuthorId, page, 10), default));
                    break;
                case "search":
                    Capture(await new SearchBooksQueryHandler(context, new FixedTime()).Handle(
                        new SearchBooksQuery(Text: text, Page: page, Take: 10), default));
                    break;
                default:
                    throw new InvalidOperationException("Unknown query feature.");
            }

            //Assert
            Assert.Equal(missing ? 0 : 1, total);
            Assert.Equal(expectedItems, itemCount);
            Assert.Equal(expectedCommands, counter.Reads);
            Assert.Empty(context.ChangeTracker.Entries());

            void Capture<T>(PagedResult<T> result)
            {
                total = result.TotalCount;
                itemCount = result.Items.Count;
            }
        }

        private sealed class CommandCounter : DbCommandInterceptor
        {
            public int Reads { get; private set; }
            public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
                CommandEventData eventData, InterceptionResult<DbDataReader> result,
                CancellationToken cancellationToken = default)
            {
                Reads++;
                return ValueTask.FromResult(result);
            }
        }

        private sealed class FixedTime : TimeProvider
        {
            public override DateTimeOffset GetUtcNow() => new(SqlTestDatabase.Now, TimeSpan.Zero);
        }
    }
}
