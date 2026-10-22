using System.Linq.Expressions;
using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Editions.Edit;
using Shop.Domain.Catalog.Editions;
using Test.Application.Catalog.Editions.Support;

namespace Test.Application.Catalog.Editions.Edit
{
    public class EditBookEditionCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditBookEditionCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditBookEditionCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsExpectedDetailsWithRequestToken(
            EditBookEditionCommand command)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var edition = context.ExistingEdition();
            using var source = new CancellationTokenSource();


            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            context.Books.ReceivedCalls().Should().BeEmpty();
            await context.Editions.Received(1).GetTracking(84, source.Token);
            await context.Editions.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<BookEdition>(), default);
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

        public static IEnumerable<object[]> InvalidDomainCommands() => EditBookEditionCommandValidatorTests
            .InvalidCommands()
            .Where(row => (string)row[1] != "Id");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_ThrowsWithoutSaving(EditBookEditionCommand command,
            string property)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var edition = context.ExistingEdition();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
            await context.Editions.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<BookEdition>(), default);
            edition.Publisher.Should().Be("Original publisher");
            edition.Translator.Should().Be("Original translator");
            edition.Language.Should().Be("en");
            edition.Isbn.Should().Be("9780804429573");
            edition.PageCount.Should().Be(100);
        }

        [Theory]
        [InlineData("0306406152")]
        [InlineData(" 978-0-306-40615-7 ")]
        public async Task Handle_WhenCanonicalIsbnIsAlreadyUsed_RejectsDuplicateWithoutSaving(string isbn)
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var edition = context.ExistingEdition();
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
            var command = new EditionCommandInput { Isbn = isbn }.Edit();

            //Acct
            var result = await context.EditHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
            await context.Editions.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<BookEdition>(), default);
            edition.Publisher.Should().Be("Original publisher");
            edition.Translator.Should().Be("Original translator");
            edition.Language.Should().Be("en");
            edition.Isbn.Should().Be("9780804429573");
            edition.PageCount.Should().Be(100);
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotCallRepositories()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var token = new CancellationToken(true);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), token);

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
            var edition = context.ExistingEdition();
            using var source = new CancellationTokenSource();
            context.Editions.ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult(false);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
            await context.Editions.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<BookEdition>(), default);
            edition.Publisher.Should().Be("Original publisher");
            edition.Translator.Should().Be("Original translator");
            edition.Language.Should().Be("en");
            edition.Isbn.Should().Be("9780804429573");
            edition.PageCount.Should().Be(100);
        }

        [Fact]
        public async Task Handle_WhenSaveFails_PropagatesOriginalError()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var edition = context.ExistingEdition();
            var failure = new IOException("Test persistence failure");
            context.Editions.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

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
            var edition = context.ExistingEdition();
            var failure = new IOException("Test lookup failure");
            context.Editions.ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException<bool>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenEditionDoesNotExist_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new EditionCommandTestContext();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Editions.Received(1).GetTracking(84, default);
            context.Editions.ReceivedCalls().Should().HaveCount(1);
            context.Books.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenKeepingEquivalentOwnIsbn_ExcludesCurrentEditionFromDuplicateLookup()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var edition = context.ExistingEdition();
            var other = new BookEdition(42, "9780804429573", "Other", null, "en", 2000, 1, 100,
                Shop.Domain.Catalog.Editions.Enums.BookFormat.Paperback);
            EditionCommandTestContext.SetId(other, 85);
            context.Editions.ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), Arg.Any<CancellationToken>())
                .Returns(call =>
                {
                    var predicate = call.Arg<Expression<Func<BookEdition, bool>>>().Compile();
                    predicate(edition).Should().BeFalse();
                    predicate(other).Should().BeTrue();
                    return Task.FromResult(predicate(edition));
                });
            var command = new EditionCommandInput { Isbn = "0-8044-2957-x" }.Edit();

            //Acct
            var result = await context.EditHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            edition.Isbn.Should().Be("9780804429573");
            edition.BookId.Should().Be(42);
            await context.Editions.Received(1).Save(default);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var edition = context.ExistingEdition();
            using var source = new CancellationTokenSource();
            context.Editions.GetTracking(84, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<BookEdition?>(edition);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            edition.Publisher.Should().Be("Original publisher");
            edition.Isbn.Should().Be("9780804429573");
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
            await context.Editions.DidNotReceiveWithAnyArgs()
                .ExistsAsync(Arg.Any<Expression<Func<BookEdition, bool>>>(), default);
        }

        [Fact]
        public async Task Handle_WhenEditionReadFails_PropagatesErrorWithoutSaving()
        {
            //Arrange
            var context = new EditionCommandTestContext();
            var failure = new IOException("Test edition read failure");
            context.Editions.GetTracking(84, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<BookEdition?>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Editions.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}