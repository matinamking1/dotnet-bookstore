using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Shared.ValueObject;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Catalog.Books.Show;
using Test.Query.Support;

namespace Test.Query.Catalog.Books.Show
{
    public class GetBookByIdQueryTests : IAsyncLifetime
    {
        private readonly SqlTestDatabase _database = new();
        public Task InitializeAsync() => _database.InitializeAsync();
        public Task DisposeAsync() => _database.DisposeAsync();

        [SqlServerTheory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenBookExists_MapsHeaderSeoAndEveryCollection(bool populated)
        {
            //Arrange
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var book = await context.Books.AsTracking().SingleAsync(x => x.Id == _database.BookId);
            foreach (var image in book.Images.ToArray()) book.RemoveImage(image.Id);
            book.SetSpecification(new());
            await context.SaveChangesAsync();
            if (populated)
            {
                var author = new Author(scope.ServiceProvider.GetRequiredService<IAuthorDomainService>(),
                    "Z Author", new Slug("second-author"));
                context.Add(author);
                await context.SaveChangesAsync();
                book.SetAuthors(new[] { author.Id, _database.AuthorId });
                book.AddImage(new BookImage("last.jpg", 2));
                book.AddImage(new BookImage("first.jpg", 1));
                book.SetSpecification(new() { new BookSpecification("Z", "Last"), new BookSpecification("A", "First") });
                await context.SaveChangesAsync();
            }
            context.ChangeTracker.Clear();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            var result = await mediator.Send(new GetBookByIdQuery(_database.BookId));

            //Assert
            Assert.NotNull(result);
            Assert.Equal(book.Id, result.Id);
            Assert.Equal(book.Title, result.Title);
            Assert.Equal(book.Slug.Value, result.Slug);
            Assert.Equal(book.Description, result.Description);
            Assert.Equal(book.ImageName, result.ImageName);
            Assert.Equal(book.CategoryId, result.CategoryId);
            Assert.Equal(book.SubCategoryId, result.SubCategoryId);
            Assert.Equal(book.SecondarySubCategoryId, result.SecondarySubCategoryId);
            Assert.Equal(book.SeoData.MetaTitle, result.SeoData.MetaTitle);
            Assert.Equal(book.SeoData.MetaDescription, result.SeoData.MetaDescription);
            Assert.Equal(book.SeoData.MetaKeyWords, result.SeoData.MetaKeyWords);
            Assert.Equal(book.SeoData.IndexPage, result.SeoData.IndexPage);
            Assert.Equal(book.SeoData.Canonical, result.SeoData.Canonical);
            Assert.Equal(book.SeoData.Schema, result.SeoData.Schema);
            Assert.Equal(populated ? 2 : 1, result.Authors.Count);
            Assert.Equal(_database.AuthorId, result.Authors[0].Id);
            Assert.Equal("Author", result.Authors[0].Name);
            Assert.Equal("seed-author", result.Authors[0].Slug);
            if (populated)
            {
                Assert.Equal(new[] { "first.jpg", "last.jpg" }, result.Images.Select(image => image.ImageName));
                Assert.Equal(new[] { 1, 2 }, result.Images.Select(image => image.Sequence));
                Assert.All(result.Images, image => Assert.True(image.Id > 0));
                Assert.Equal(new[] { "A", "Z" }, result.Specifications.Select(item => item.Key));
                Assert.Equal(new[] { "First", "Last" }, result.Specifications.Select(item => item.Value));
            }
            else
            {
                Assert.Empty(result.Images);
                Assert.Empty(result.Specifications);
            }
            Assert.Empty(context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Handle_WhenBookMissing_ReturnsNull()
        {
            //Arrange
            using var scope = _database.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            var result = await mediator.Send(new GetBookByIdQuery(long.MaxValue));

            //Assert
            Assert.Null(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task Handle_WhenIdInvalid_RejectsBeforeConnection(long id)
        {
            //Arrange
            var handler = new GetBookByIdQueryHandler(new DapperContext(
                "Server=MustNotConnect;Database=MustNotConnect;Integrated Security=true"));

            //Acct
            Func<Task> action = () => handler.Handle(new GetBookByIdQuery(id), default);

            //Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(action);
        }

        [Fact]
        public async Task Handle_WhenCanceled_RejectsBeforeConnection()
        {
            //Arrange
            var handler = new GetBookByIdQueryHandler(new DapperContext(
                "Server=MustNotConnect;Database=MustNotConnect;Integrated Security=true"));
            using var source = new CancellationTokenSource();
            source.Cancel();

            //Acct
            Func<Task> action = () => handler.Handle(new GetBookByIdQuery(1), source.Token);

            //Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(action);
        }
    }
}
