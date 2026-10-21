using Shop.Domain.Shared.ValueObject;
using Common.Application;
using Common.Application.Files;
using NSubstitute;
using Shop.Application.Catalog.Authors.Create;
using Shop.Application.Catalog.Authors.Edit;
using Shop.Application.Catalog.Books.Create;
using Shop.Application.Catalog.Books.Edit;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Test.Application.Catalog
{
    public class AuthorCommandTests
    {
        [Fact]
        public async Task Creating_author_adds_and_saves_one_independent_root()
        {
            var repository = Substitute.For<IAuthorRepository>();
            Author? added = null;
            repository.AddAsync(Arg.Do<Author>(author => added = author)).Returns(Task.CompletedTask);
            var handler = new CreateAuthorCommandHandler(repository, Substitute.For<IAuthorDomainService>());
            var result = await handler.Handle(new CreateAuthorCommand("Author", "author", "Biography"), default);
            Assert.Equal(OperationResultStatus.Success, result.Status);
            Assert.NotNull(added);
            Assert.Equal("Author", added.Name);
            Assert.Equal("Biography", added.Biography);
            await repository.Received(1).Save();
        }

        [Fact]
        public async Task Editing_uses_tracking_and_missing_author_is_not_saved()
        {
            var repository = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var handler = new EditAuthorCommandHandler(repository, service);
            var request = new EditAuthorCommand(10, "Updated", "updated", "Biography");
            Assert.Equal(OperationResultStatus.NotFound, (await handler.Handle(request, default)).Status);
            await repository.DidNotReceive().Save();
            var author = new Author(service, "Original", new Slug("original"));
            repository.GetTracking(10).Returns(author);
            Assert.Equal(OperationResultStatus.Success, (await handler.Handle(request, default)).Status);
            Assert.Equal("Updated", author.Name);
            Assert.Equal(1, author.Version);
            await repository.Received(1).Save();
        }

        [Fact]
        public async Task Book_commands_reject_missing_authors_before_mutating_or_uploading_files()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var books = Substitute.For<IBookRepository>();
            var service = Substitute.For<IBookDomainService>();
            var files = Substitute.For<IFileStorage>();
            var content = Substitute.For<IFileContentValidator>();
            var create = new CreateBookCommand("Book", Substitute.For<IUploadedFile>(), "Description", 1, 2, 3,
                "book", SeoData.CreateEmpty(), new(), new long[] { 999 });
            var edit = new EditBookCommand(1, "Book", null, "Description", 1, 2, 3,
                "book", SeoData.CreateEmpty(), new(), new long[] { 999 });
            //Acct
            var createResult = await new CreateBookCommandHandler(books, service, files, content, authors).Handle(create, default);
            var editResult = await new EditBookCommandHandler(books, service, files, content, authors).Handle(edit, default);

            //Assert
            Assert.Equal(OperationResultStatus.Error, createResult.Status);
            Assert.Equal(OperationResultStatus.Error, editResult.Status);
            Assert.Empty(books.ReceivedCalls());
            Assert.Empty(files.ReceivedCalls());
        }

        [Fact]
        public async Task Author_commands_propagate_pre_cancellation_without_repository_access()
        {
            //Arrange
            var repository = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var token = new CancellationToken(true);
            //Acct
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new CreateAuthorCommandHandler(repository, service)
                .Handle(new CreateAuthorCommand("Name", "slug", null), token));
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new EditAuthorCommandHandler(repository, service)
                .Handle(new EditAuthorCommand(1, "Name", "slug", null), token));
            //Assert
            Assert.Empty(repository.ReceivedCalls());
        }

        [Fact]
        public void Author_validators_reject_invalid_profiles()
        {
            //Arrange
            var create = new CreateAuthorCommandValidator();
            var edit = new EditAuthorCommandValidator();

            //Acct
            var valid = create.Validate(new CreateAuthorCommand("Name", "slug", null));
            var emptyName = create.Validate(new CreateAuthorCommand(" ", "slug", null));
            var longBiography = create.Validate(new CreateAuthorCommand("Name", "slug", new string('b', 20001)));
            var invalidId = edit.Validate(new EditAuthorCommand(0, "Name", "slug", null));
            var emptySlug = edit.Validate(new EditAuthorCommand(1, "Name", " ", null));

            //Assert
            Assert.True(valid.IsValid);
            Assert.False(emptyName.IsValid);
            Assert.False(longBiography.IsValid);
            Assert.False(invalidId.IsValid);
            Assert.False(emptySlug.IsValid);
        }
    }
}
