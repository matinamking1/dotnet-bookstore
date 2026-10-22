using Common.Application.Files;
using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Catalog.Books.Create;
using Shop.Application.Catalog.Books.Edit;
using Shop.Application.Catalog.Books.AddImage;
using Shop.Application.Catalog.Books.RemoveImage;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Catalog.Books.Support
{
    internal sealed class BookCommandTestContext
    {
        public IBookRepository Books { get; } = Substitute.For<IBookRepository>();
        public IAuthorRepository Authors { get; } = Substitute.For<IAuthorRepository>();
        public IBookDomainService Domain { get; } = Substitute.For<IBookDomainService>();
        public IFileStorage Files { get; } = Substitute.For<IFileStorage>();
        public IFileContentValidator Content { get; } = Substitute.For<IFileContentValidator>();
        public IUploadedFile Image { get; } = Substitute.For<IUploadedFile>();

        public BookCommandTestContext()
        {
            Authors.AllExistAsync(Arg.Any<IReadOnlyCollection<long>>(), Arg.Any<CancellationToken>()).Returns(true);
            Domain.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            Content.IsImageAsync(Arg.Any<IUploadedFile>(), Arg.Any<CancellationToken>()).Returns(true);
            Files.SaveAsync(Arg.Any<IUploadedFile>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns("new.jpg");
        }

        public CreateBookCommand Create() => new BookCommandInput().Create(Image);
        public EditBookCommand Edit(bool withImage = true) => new BookCommandInput().Edit(withImage ? Image : null);
        public CreateBookCommandHandler CreateHandler() => new(Books, Domain, Files, Content, Authors);
        public EditBookCommandHandler EditHandler() => new(Books, Domain, Files, Content, Authors);
        public AddBookImageCommandHandler AddImageHandler() => new(Books, Files, Content);
        public RemoveBookImageCommandHandler RemoveImageHandler() => new(Books, Files);

        public Book ExistingBook(bool withGallery = false)
        {
            var book = new Book(Domain, "Original", "old.jpg", "Original description", 1, 2, 3,
                new Slug("original"), SeoData.CreateEmpty());
            SetId(book, 42);
            book.SetAuthors(new long[] { 10 });
            book.SetSpecification(new List<BookSpecification> { new("Old", "Value") });
            if (withGallery)
            {
                book.AddImage(new BookImage("gallery.jpg", 0));
                SetId(book.Images[0], 7);
            }

            Books.GetTracking(42, Arg.Any<CancellationToken>()).Returns(book);
            Domain.ClearReceivedCalls();
            return book;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Books);
            services.AddSingleton(Authors);
            services.AddSingleton(Domain);
            services.AddSingleton(Files);
            services.AddSingleton(Content);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }

        public static void SetId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Entity identity is missing.");
            property.SetValue(entity, id);
        }
    }
}