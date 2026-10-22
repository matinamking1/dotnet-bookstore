using System.Linq.Expressions;
using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Editions.Create;
using Shop.Domain.Catalog.Editions;
using Test.Application.Catalog.Editions.Support;

namespace Test.Application.Catalog.Editions.Create
{
    public class CreateBookEditionCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateBookEditionCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateBookEditionCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsExpectedDetailsWithRequestToken(
            CreateBookEditionCommand command)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            context.ExistingBook();
            using var source = new CancellationTokenSource();
            BookEdition? added = null;
            context.Editions.AddAsync(Arg.Do<BookEdition>(value => added = value), source.Token)
                .Returns(Task.CompletedTask);
            context.Editions.Save(source.Token).Returns(_ =>
            {
                var pending = added ?? throw new InvalidOperationException("Save must follow AddAsync.");
                pending.Id.Should().Be(0);
                EditionCommandTestContext.SetId(pending, 84);
                return Task.FromResult(1L);
            });

            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            result.Data.Should().Be(84);
            var edition = added ?? throw new InvalidOperationException("No edition was added.");
            await context.Books.Received(1).GetAsync(42, source.Token);
            await context.Editions.Received(1).AddAsync(Arg.Any<BookEdition>(), source.Token);
            edition.BookId.Should().Be(42);
            edition.Publisher.Should().Be(command.Publisher.Trim());
            edition.Translator.Should().Be(command.Translator?.Trim());
            edition.Language.Should().Be(command.Language.Trim());
            edition.Isbn.Should().Be(BookEdition.NormalizeIsbn(command.Isbn));
            edition.PublicationYear.Should().Be(command.PublicationYear);
            edition.EditionNumber.Should().Be(command.EditionNumber);
            edition.PageCount.Should().Be(command.PageCount);
            edition.Format.Should().Be(command.Format);
            await context.Editions.Received(1).Save(source.Token);
            await context.Editions.Received(command.Isbn == null ? 0 : 1)
                .ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), source.Token);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => CreateBookEditionCommandValidatorTests
            .InvalidCommands()
            .Where(row => (string)row[1] != "BookId");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_ThrowsWithoutSaving(CreateBookEditionCommand command,
            string property)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            context.ExistingBook();

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
            await context.Editions.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<BookEdition>(), default);
        }

        [Theory]
        [InlineData("0306406152")]
        [InlineData(" 978-0-306-40615-7 ")]
        public async Task Handle_WhenCanonicalIsbnIsAlreadyUsed_RejectsDuplicateWithoutSaving(string isbn)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            context.ExistingBook();
            var other = new BookEdition(42, "9780306406157", "Other", null, "en", 2000, 1, 100,
                Shop.Domain.Catalog.Editions.Enums.BookFormat.Paperback);
            EditionCommandTestContext.SetId(other, 85);
            context.Editions.ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), Arg.Any<CancellationToken>())
                .Returns(call =>
                {
                    var predicate = call.Arg<Expression<Func<BookEdition, bool>>>().Compile();
                    predicate(other).Should().BeTrue();
                    return Task.FromResult(predicate(other));
                });
            var command = new EditionCommandInput { Isbn = isbn }.Create();

            //Acct
            var result = await context.CreateHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
            await context.Editions.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<BookEdition>(), default);
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotCallRepositories()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var token = new CancellationToken(true);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringIsbnLookup_DoesNotPersist()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            context.ExistingBook();
            using var source = new CancellationTokenSource();
            context.Editions.ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult(false);
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
            await context.Editions.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<BookEdition>(), default);
        }

        [Fact]
        public async Task Handle_WhenSaveFails_PropagatesOriginalError()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            context.ExistingBook();
            var failure = new IOException("Test persistence failure");
            context.Editions.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Editions.Received(1).Save(default);
        }

        [Fact]
        public async Task Handle_WhenIsbnLookupFails_DoesNotSave()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            context.ExistingBook();
            var failure = new IOException("Test lookup failure");
            context.Editions.ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException<bool>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenBookIsMissingOrHasNoAuthors_DoesNotQueryOrWriteEditions(bool bookExists)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            if (bookExists) context.ExistingBook(false);

            //Acct
            var result = await context.CreateHandler().Handle(context.Create(), default);

            //Assert
            result.Status.Should().Be(bookExists ? OperationResultStatus.Error : OperationResultStatus.NotFound);
            context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenAddFails_DoesNotSaveOrClaimSuccess()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            context.ExistingBook();
            var failure = new IOException("Test add failure");
            context.Editions.AddAsync(Arg.Any<BookEdition>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_DoesNotSave()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            context.ExistingBook();
            using var source = new CancellationTokenSource();
            context.Editions.AddAsync(Arg.Any<BookEdition>(), source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.CompletedTask;
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Editions.Received(1).AddAsync(Arg.Any<BookEdition>(), source.Token);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringBookRead_DoesNotQueryOrWriteEditions()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var book = context.ExistingBook();
            using var source = new CancellationTokenSource();
            context.Books.GetAsync(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Shop.Domain.Catalog.Books.Book?>(book);
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenBookReadFails_PropagatesErrorWithoutWriting()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var failure = new IOException("Test book read failure");
            context.Books.GetAsync(42, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<Shop.Domain.Catalog.Books.Book?>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            context.Editions.ReceivedCalls().Should().BeEmpty();
        }
    }
}