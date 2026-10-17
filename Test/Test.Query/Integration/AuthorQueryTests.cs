using Shop.Domain.Shared.ValueObject;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Query.Catalog.Authors;
using Shop.Query.Catalog.Books;
using Test.Query.Support;

namespace Test.Query.Integration
{
    public class AuthorQueryTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public AuthorQueryTests(SqlTestDatabase database) => _database = database;

        [SqlServerFact]
        public async Task Profile_books_and_book_links_follow_author_identity_after_rename()
        {
            await using var session = await _database.OpenSession();
            var author = await session.Context.Authors.AsTracking().SingleAsync();
            author.Edit(session.Get<IAuthorDomainService>(), "Renamed author", author.Slug, "Updated biography");
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            var mediator = session.Get<IMediator>();
            var profile = await mediator.Send(new GetAuthorByIdQuery(_database.AuthorId));
            Assert.NotNull(profile);
            Assert.Equal("Updated biography", profile.Biography);
            Assert.Equal(1, profile.BookCount);
            var books = await mediator.Send(new GetAuthorBooksQuery(_database.AuthorId));
            Assert.Equal(_database.BookId, Assert.Single(books.Items).Id);
            var book = await mediator.Send(new GetBookByIdQuery(_database.BookId));
            Assert.NotNull(book);
            var link = Assert.Single(book.Authors);
            Assert.Equal(_database.AuthorId, link.Id);
            Assert.Equal("Renamed author", link.Name);
            Assert.Equal("seed-author", link.Slug);
            Assert.Null(await mediator.Send(new GetAuthorByIdQuery(long.MaxValue)));
            Assert.Empty((await mediator.Send(new GetAuthorBooksQuery(long.MaxValue))).Items);
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Same_name_authors_are_distinct_and_name_search_is_parameterized_and_paged()
        {
            await using var session = await _database.OpenSession();
            var other = new Author(session.Get<IAuthorDomainService>(), "Author", new Slug("different-person"));
            session.Context.Add(other);
            await session.Context.SaveChangesAsync();
            var mediator = session.Get<IMediator>();
            var first = await mediator.Send(new GetAuthorsQuery(1, 1, "Author"));
            var second = await mediator.Send(new GetAuthorsQuery(2, 1, "Author"));
            Assert.Equal(2, first.TotalCount);
            Assert.NotEqual(Assert.Single(first.Items).Id, Assert.Single(second.Items).Id);
            Assert.Empty((await mediator.Send(new GetAuthorsQuery(Text: "'; DROP TABLE Authors;--"))).Items);
            Assert.Equal(0, (await mediator.Send(new GetAuthorByIdQuery(other.Id)))!.BookCount);
            var book = await session.Get<IBookRepository>().GetTracking(_database.BookId);
            Assert.NotNull(book);
            book.SetAuthors(new[] { other.Id });
            await session.Context.SaveChangesAsync();
            Assert.Empty((await mediator.Send(new GetAuthorBooksQuery(_database.AuthorId))).Items);
            Assert.Single((await mediator.Send(new GetAuthorBooksQuery(other.Id))).Items);
        }
    }
}
