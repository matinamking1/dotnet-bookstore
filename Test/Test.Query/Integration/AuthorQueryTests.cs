using Shop.Query.Catalog.Authors.Books.Index;
using Shop.Query.Catalog.Authors.Index;
using Shop.Query.Catalog.Authors.Show;
using Shop.Domain.Shared.ValueObject;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Query.Catalog.Authors;
using Shop.Query.Catalog.Books;
using Shop.Query.Catalog.Books.Show;
using Test.Query.Support;

namespace Test.Query.Integration
{
    public class AuthorQueryTests : IAsyncLifetime
    {
        private readonly SqlTestDatabase _database = new();
        public Task InitializeAsync() => _database.InitializeAsync();
        public Task DisposeAsync() => _database.DisposeAsync();

        [SqlServerFact]
        public async Task Profile_books_and_book_links_follow_author_identity_after_rename()
        {
            //Arrange
            await using var session = await _database.OpenSession();
            var author = await session.Context.Authors.AsTracking().SingleAsync();
            author.Edit(session.Get<IAuthorDomainService>(), "Renamed author", author.Slug, "Updated biography");
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            await session.CommitAsync();
            var mediator = session.Get<IMediator>();

            //Acct
            var profile = await mediator.Send(new GetAuthorByIdQuery(_database.AuthorId));
            //Assert
            Assert.NotNull(profile);
            Assert.Equal(_database.AuthorId, profile.Id);
            Assert.Equal("Renamed author", profile.Name);
            Assert.Equal("seed-author", profile.Slug);
            Assert.Equal("Updated biography", profile.Biography);
            Assert.Equal(1, profile.BookCount);
            //Acct
            var books = await mediator.Send(new GetAuthorBooksQuery(_database.AuthorId));
            //Assert
            Assert.Equal(_database.BookId, Assert.Single(books.Items).Id);
            //Acct
            var book = await mediator.Send(new GetBookByIdQuery(_database.BookId));
            //Assert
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
            //Arrange
            await using var session = await _database.OpenSession();
            var other = new Author(session.Get<IAuthorDomainService>(), "Author", new Slug("different-person"));
            session.Context.Add(other);
            await session.Context.SaveChangesAsync();
            await session.CommitAsync();
            var mediator = session.Get<IMediator>();

            //Acct
            var first = await mediator.Send(new GetAuthorsQuery(1, 1, "Author"));
            var second = await mediator.Send(new GetAuthorsQuery(2, 1, "Author"));
            //Assert
            Assert.Equal(2, first.TotalCount);
            Assert.NotEqual(Assert.Single(first.Items).Id, Assert.Single(second.Items).Id);
            Assert.Empty((await mediator.Send(new GetAuthorsQuery(Text: "'; DROP TABLE Authors;--"))).Items);
            //Acct
            var profile = await mediator.Send(new GetAuthorByIdQuery(other.Id));

            //Assert
            Assert.NotNull(profile);
            Assert.Equal(other.Id, profile.Id);
            Assert.Equal(other.Name, profile.Name);
            Assert.Equal(other.Slug.Value, profile.Slug);
            Assert.Null(profile.Biography);
            Assert.Equal(0, profile.BookCount);
            //Arrange
            await using var editSession = await _database.OpenSession();
            var book = await editSession.Get<IBookRepository>().GetTracking(_database.BookId);
            //Assert
            Assert.NotNull(book);
            //Acct
            book.SetAuthors(new[] { other.Id });
            await editSession.Context.SaveChangesAsync();
            await editSession.CommitAsync();

            //Assert
            Assert.Empty((await mediator.Send(new GetAuthorBooksQuery(_database.AuthorId))).Items);
            Assert.Single((await mediator.Send(new GetAuthorBooksQuery(other.Id))).Items);
        }
    }
}
