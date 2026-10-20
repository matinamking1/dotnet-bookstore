using Shop.Domain.Shared.ValueObject;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class AuthorPersistenceTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public AuthorPersistenceTests(SqlTestDatabase database) => _database = database;

        [SqlServerFact]
        public async Task Many_to_many_links_round_trip_and_replacing_links_does_not_delete_authors()
        {
            await using var session = await _database.OpenSession();
            var authors = session.Get<IAuthorRepository>();
            var another = new Author(session.Get<IAuthorDomainService>(), "Author", new Slug("another-author"), "Biography");
            await authors.AddAsync(another);
            await authors.Save();
            var first = await session.Get<IBookRepository>().GetTracking(_database.BookId);
            Assert.NotNull(first);
            first.SetAuthors(new[] { _database.AuthorId, another.Id });
            var second = new Book(session.Get<IBookDomainService>(), "Second book", "cover.jpg", "Description",
                _database.CategoryId, _database.ChildId, _database.LeafId, new Slug("second-author-book"), SeoData.CreateEmpty());
            second.SetAuthors(new[] { _database.AuthorId });
            session.Context.Add(second);
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            Assert.Equal(2, await session.Context.Books.CountAsync(x => x.Authors.Any(a => a.AuthorId == _database.AuthorId)));
            first = await session.Get<IBookRepository>().GetTracking(_database.BookId);
            Assert.NotNull(first);
            Assert.Equal(2, first.Authors.Count);
            first.SetAuthors(new[] { another.Id });
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            Assert.Equal(2, await session.Context.Authors.CountAsync());
            Assert.Equal(another.Id, Assert.Single((await session.Context.Books.SingleAsync(x => x.Id == first.Id)).Authors).AuthorId);
            Assert.True(await authors.AllExistAsync(new[] { _database.AuthorId, another.Id }, default));
            Assert.False(await authors.AllExistAsync(new[] { long.MaxValue }, default));
        }

        [SqlServerFact]
        public async Task Referenced_author_cannot_be_deleted_and_missing_author_cannot_be_linked()
        {
            await using var session = await _database.OpenSession();
            await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() => session.Context.Database.ExecuteSqlInterpolatedAsync(
                $"DELETE FROM [catalog].[Authors] WHERE [Id]={_database.AuthorId}"));
            var book = await session.Get<IBookRepository>().GetTracking(_database.BookId);
            Assert.NotNull(book);
            book.SetAuthors(new[] { long.MaxValue });
            await Assert.ThrowsAsync<DbUpdateException>(() => session.Context.SaveChangesAsync());
        }

        [SqlServerFact]
        public async Task Slug_is_unique_but_names_are_not_and_profile_has_optimistic_concurrency()
        {
            await using var session = await _database.OpenSession();
            var service = session.Get<IAuthorDomainService>();
            Assert.True(service.SlugIsInUse(new Slug("seed-author"), 0));
            Assert.False(service.SlugIsInUse(new Slug("seed-author"), _database.AuthorId));
            var first = await session.Context.Authors.AsTracking().SingleAsync();
            // Simulate a stale original version after a successful persisted edit.
            var staleVersion = first.Version;
            first.Edit(service, "Renamed author", first.Slug, "Updated biography");
            await session.Context.SaveChangesAsync();
            session.Context.Entry(first).Property(x => x.Version).OriginalValue = staleVersion;
            first.Edit(service, "Stale update", first.Slug, null);
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => session.Context.SaveChangesAsync());
        }

        [SqlServerFact]
        public async Task Unique_slug_is_enforced_even_when_domain_service_is_bypassed()
        {
            await using var session = await _database.OpenSession();
            var error = await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() => session.Context.Database.ExecuteSqlRawAsync(
                "INSERT INTO [catalog].[Authors] ([Name],[Slug],[Biography],[Version],[CreatedAt]) VALUES (N'Other',N'seed-author',NULL,0,SYSUTCDATETIME())"));
            Assert.Contains(error.Number, new[] { 2601, 2627 });
        }
    }
}
