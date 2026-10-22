using Common.Application;
using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Authors.Edit;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Catalog.Authors.Edit
{
    public class EditAuthorCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditAuthorCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditAuthorCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_UpdatesTrackedAuthorAndSavesOnce(EditAuthorCommand command)
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            using var source = new CancellationTokenSource();
            var author = ExistingAuthor();
            authors.GetTracking(42, source.Token).Returns(author);
            var handler = new EditAuthorCommandHandler(authors, service);

            //Acct
            var result = await handler.Handle(command, source.Token);

            //Assert
            result.Should().BeEquivalentTo(OperationResult.Success());
            author.Name.Should().Be(command.Name.Trim());
            author.Slug.Should().Be(new Slug(command.Slug));
            author.Biography.Should().Be(command.Biography?.Trim());
            author.Id.Should().Be(42);
            author.Version.Should().Be(1);
            service.Received(1).SlugIsInUse(Arg.Is<Slug>(slug => slug.Value == author.Slug.Value), 42);
            await authors.Received(1).GetTracking(42, source.Token);
            await authors.Received(1).Save(source.Token);
            authors.ReceivedCalls().Should().HaveCount(2);
        }

        [Fact]
        public async Task Handle_WhenAuthorDoesNotExist_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var handler = new EditAuthorCommandHandler(authors, service);

            //Acct
            var result = await handler.Handle(new EditAuthorCommand(42, "Updated", "updated", null), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await authors.Received(1).GetTracking(42, default);
            authors.ReceivedCalls().Should().HaveCount(1);
            service.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenKeepingOwnSlug_ExcludesCurrentAuthorFromUniquenessCheck()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var author = ExistingAuthor();
            var slug = author.Slug;
            service.SlugIsInUse(slug, 0).Returns(true);
            authors.GetTracking(42).Returns(author);
            var handler = new EditAuthorCommandHandler(authors, service);

            //Acct
            var result = await handler.Handle(new EditAuthorCommand(42, "Updated", slug.Value, null), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            author.Slug.Should().Be(slug);
            author.Biography.Should().BeNull();
            author.Version.Should().Be(1);
            service.Received(1).SlugIsInUse(slug, 42);
            service.DidNotReceive().SlugIsInUse(slug, 0);
            await authors.Received(1).Save(default);
        }

        [Fact]
        public async Task Handle_WhenSlugBelongsToAnotherAuthor_ThrowsWithoutMutationOrSave()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var author = ExistingAuthor();
            authors.GetTracking(42).Returns(author);
            service.SlugIsInUse(Arg.Any<Slug>(), 42).Returns(true);
            var handler = new EditAuthorCommandHandler(authors, service);

            //Acct
            Func<Task> action = () => handler.Handle(new EditAuthorCommand(42, "Updated", "taken", "Changed"), default);

            //Assert
            await action.Should().ThrowExactlyAsync<SlugIsDuplicateDomainException>();
            AssertOriginalState(author);
            await authors.DidNotReceiveWithAnyArgs().Save(default);
            service.Received(1).SlugIsInUse(Arg.Is<Slug>(slug => slug.Value == "taken"), 42);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() =>
            EditAuthorCommandValidatorTests.InvalidCommands()
                .Where(row => (string)row[1] != nameof(EditAuthorCommand.AuthorId));

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_ThrowsWithoutMutationOrSave(EditAuthorCommand command,
            string property)
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var author = ExistingAuthor();
            authors.GetTracking(42).Returns(author);
            var handler = new EditAuthorCommandHandler(authors, Substitute.For<IAuthorDomainService>());

            //Acct
            Func<Task> action = () => handler.Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            AssertOriginalState(author);
            await authors.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenRequestIsAlreadyCanceled_DoesNotCallDependencies()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var handler = new EditAuthorCommandHandler(authors, service);
            var token = new CancellationToken(true);

            //Acct
            Func<Task> action = () => handler.Handle(new EditAuthorCommand(42, "Updated", "updated", null), token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            authors.ReceivedCalls().Should().BeEmpty();
            service.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var author = ExistingAuthor();
            using var source = new CancellationTokenSource();
            authors.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Author?>(author);
            });
            var handler = new EditAuthorCommandHandler(authors, service);

            //Acct
            Func<Task> action = () =>
                handler.Handle(new EditAuthorCommand(42, "Updated", "updated", null), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            AssertOriginalState(author);
            await authors.Received(1).GetTracking(42, source.Token);
            await authors.DidNotReceiveWithAnyArgs().Save(default);
            service.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenRepositoryFails_PropagatesFailure(bool failDuringSave)
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var author = ExistingAuthor();
            var failure = new IOException("Test storage failure");
            if (failDuringSave)
            {
                authors.GetTracking(42).Returns(author);
                authors.Save(default).Returns(Task.FromException<long>(failure));
            }
            else
                authors.GetTracking(42).Returns(Task.FromException<Author?>(failure));

            var handler = new EditAuthorCommandHandler(authors, service);

            //Acct
            Func<Task> action = () => handler.Handle(new EditAuthorCommand(42, "Updated", "updated", null), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await authors.Received(failDuringSave ? 1 : 0).Save(default);
            author.Version.Should().Be(failDuringSave ? 1 : 0);

            if (!failDuringSave) service.ReceivedCalls().Should().BeEmpty();
        }

        internal static Author ExistingAuthor()
        {
            var author = new Author(Substitute.For<IAuthorDomainService>(), "Original", new Slug("original"),
                "Original biography");
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Entity identity is missing.");
            property.SetValue(author, 42L);
            return author;
        }

        private static void AssertOriginalState(Author author)
        {
            author.Name.Should().Be("Original");
            author.Slug.Value.Should().Be("original");
            author.Biography.Should().Be("Original biography");
            author.Version.Should().Be(0);
        }
    }
}