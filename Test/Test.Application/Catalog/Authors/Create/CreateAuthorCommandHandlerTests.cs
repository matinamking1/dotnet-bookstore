using Common.Application;
using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Authors.Create;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Catalog.Authors.Create
{
    public class CreateAuthorCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenCommandIsValid_ReturnsAuthorId()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            using var source = new CancellationTokenSource();
            var token = source.Token;
            Author? addedAuthor = null;
            authors.AddAsync(Arg.Do<Author>(author => addedAuthor = author), token)
                .Returns(Task.CompletedTask);
            authors.Save(token).Returns(_ =>
            {
                var author = addedAuthor ?? throw new InvalidOperationException("Save must follow AddAsync.");
                author.Id.Should().Be(0);
                var idProperty = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                                 ?? throw new InvalidOperationException("Entity identity is missing.");
                idProperty.SetValue(author, 42L);
                return Task.FromResult(1L);
            });
            var handler = new CreateAuthorCommandHandler(authors, service);
            var command = new CreateAuthorCommand("Martin Fowler", "Martin Fowler", "Software author and speaker.");

            //Acct
            var result = await handler.Handle(command, token);

            //Assert
            result.Should().BeEquivalentTo(OperationResult<long>.Success(42L));
            addedAuthor.Should().NotBeNull();
            addedAuthor.Should().Match<Author>(author => author.Name == "Martin Fowler"
                                                         && author.Slug.Value == "martin-fowler"
                                                         && author.Biography == "Software author and speaker." &&
                                                         author.Version == 0);
            service.Received(1).SlugIsInUse(Arg.Is<Slug>(slug => slug.Value == "martin-fowler"), 0);
            await authors.Received(1).AddAsync(Arg.Any<Author>(), token);
            await authors.Received(1).Save(token);
            authors.ReceivedCalls().Should().HaveCount(2);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("  Biography  ")]
        public async Task Handle_WhenBiographyIsOptionalOrPadded_PersistsDomainValue(string? biography)
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var handler = new CreateAuthorCommandHandler(authors, Substitute.For<IAuthorDomainService>());
            var command = new CreateAuthorCommand("  Author  ", "author", biography);

            //Acct
            var result = await handler.Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await authors.Received(1).AddAsync(Arg.Is<Author>(author => author.Name == "Author"
                                                                        && author.Biography ==
                                                                        (biography == null ? null : "Biography")),
                default);
            await authors.Received(1).Save(default);
        }

        [Fact]
        public async Task Handle_WhenSlugIsAlreadyInUse_ThrowsWithoutWriting()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            service.SlugIsInUse(Arg.Any<Slug>(), 0).Returns(true);
            var handler = new CreateAuthorCommandHandler(authors, service);

            //Acct
            Func<Task> action = () => handler.Handle(new CreateAuthorCommand("Author", "Author Name", null), default);

            //Assert
            await action.Should().ThrowExactlyAsync<SlugIsDuplicateDomainException>();
            service.Received(1).SlugIsInUse(Arg.Is<Slug>(slug => slug.Value == "author-name"), 0);
            authors.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [MemberData(nameof(CreateAuthorCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateAuthorCommandValidatorTests))]
        public async Task Handle_WhenDomainInputIsInvalid_ThrowsWithoutWriting(CreateAuthorCommand command,
            string property)
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var handler = new CreateAuthorCommandHandler(authors, Substitute.For<IAuthorDomainService>());

            //Acct
            Func<Task> action = () => handler.Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            authors.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenRequestIsAlreadyCanceled_DoesNotCallDependencies()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var handler = new CreateAuthorCommandHandler(authors, service);
            var token = new CancellationToken(true);

            //Acct
            Func<Task> action = () => handler.Handle(new CreateAuthorCommand("Author", "author", null), token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            authors.ReceivedCalls().Should().BeEmpty();
            service.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_DoesNotSave()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            using var source = new CancellationTokenSource();
            authors.AddAsync(Arg.Any<Author>(), source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.CompletedTask;
            });
            var handler = new CreateAuthorCommandHandler(authors, Substitute.For<IAuthorDomainService>());

            //Acct
            Func<Task> action = () => handler.Handle(new CreateAuthorCommand("Author", "author", null), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await authors.Received(1).AddAsync(Arg.Any<Author>(), source.Token);
            await authors.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenRepositoryFails_PropagatesFailureWithoutClaimingSuccess(bool failDuringSave)
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var failure = new IOException("Test storage failure");
            if (failDuringSave)
                authors.Save(default).Returns(Task.FromException<long>(failure));
            else
                authors.AddAsync(Arg.Any<Author>(), default).Returns(Task.FromException(failure));
            var handler = new CreateAuthorCommandHandler(authors, Substitute.For<IAuthorDomainService>());

            //Acct
            Func<Task> action = () => handler.Handle(new CreateAuthorCommand("Author", "author", null), default);

            //Assert
            var exception = await action.Should().ThrowExactlyAsync<IOException>();
            exception.Which.Should().BeSameAs(failure);
            await authors.Received(1).AddAsync(Arg.Any<Author>(), default);
            await authors.Received(failDuringSave ? 1 : 0).Save(default);
        }
    }
}