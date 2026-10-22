using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Catalog.Editions.Create;
using Shop.Application.Catalog.Editions.Edit;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Catalog.Editions.Support
{
    internal sealed class EditionCommandTestContext
    {
        public IBookRepository Books { get; } = Substitute.For<IBookRepository>();
        public IBookEditionRepository Editions { get; } = Substitute.For<IBookEditionRepository>();
        public CreateBookEditionCommand Create() => new EditionCommandInput().Create();
        public EditBookEditionCommand Edit() => new EditionCommandInput().Edit();
        public CreateBookEditionCommandHandler CreateHandler() => new(Books, Editions);
        public EditBookEditionCommandHandler EditHandler() => new(Books, Editions);

        public Book ExistingBook(bool withAuthors = true)
        {
            var domain = Substitute.For<IBookDomainService>();
            domain.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            var book = new Book(domain, "Book", "cover.jpg", "Description", 1, 2, 3, new Slug("book"),
                SeoData.CreateEmpty());
            SetId(book, 42);
            if (withAuthors) book.SetAuthors(new long[] { 10 });
            Books.GetAsync(42, Arg.Any<CancellationToken>()).Returns(book);
            return book;
        }

        public BookEdition ExistingEdition()
        {
            var edition = new BookEdition(42, "9780804429573", "Original publisher", "Original translator", "en", 2000,
                1, 100, BookFormat.Paperback);
            SetId(edition, 84);
            Editions.GetTracking(84, Arg.Any<CancellationToken>()).Returns(edition);
            return edition;
        }

        public static void SetId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Entity identity is missing.");
            property.SetValue(entity, id);
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Books);
            services.AddSingleton(Editions);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}