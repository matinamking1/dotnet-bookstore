using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Enums;
using Test.Domain.Domain.Catalog.Reviews.Builder;

namespace Test.Domain.Domain.Catalog.Reviews
{
    public class CommentTests
    {
        private static readonly DateTime PreviousUpdate = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Constructor_ShouldCreatePendingComment_WithTrimmedTextAndSuppliedOwnerIds()
        {
            //Arrange
            var builder = new CommentBuilder().SetUserId(42).SetBookId(73).SetText("  نظر درباره کتاب  ");

            //Acct
            var comment = builder.Build();

            //Assert
            comment.UserId.Should().Be(42);
            comment.BookId.Should().Be(73);
            comment.Text.Should().Be("نظر درباره کتاب");
            comment.CommentStatus.Should().Be(CommentStatus.Pending);
            comment.Id.Should().Be(0);
        }

        [Theory]
        [InlineData(1, 1, 1)]
        [InlineData(long.MaxValue, long.MaxValue, 4000)]
        public void Constructor_ShouldAcceptBoundaryIdsAndTextLength(long userId, long bookId, int textLength)
        {
            //Arrange
            var text = new string('t', textLength);
            var builder = new CommentBuilder().SetUserId(userId).SetBookId(bookId).SetText($"  {text}  ");

            //Acct
            var comment = builder.Build();

            //Assert
            comment.UserId.Should().Be(userId);
            comment.BookId.Should().Be(bookId);
            comment.Text.Should().Be(text);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(-1, 1)]
        [InlineData(long.MinValue, 1)]
        [InlineData(1, 0)]
        [InlineData(1, -1)]
        [InlineData(1, long.MinValue)]
        public void Constructor_ShouldRejectNonPositiveOwnerIds(long userId, long bookId)
        {
            //Arrange
            var builder = new CommentBuilder().SetUserId(userId).SetBookId(bookId);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        public static IEnumerable<object?[]> InvalidTexts()
        {
            foreach (var edit in new[] { false, true })
            foreach (var text in new[] { null, "", "   ", "\t\r\n", new string('t', 4001) })
                yield return new object?[] { edit, text };
        }

        [Theory]
        [MemberData(nameof(InvalidTexts))]
        public void Comment_ShouldRejectInvalidText_AndPreserveExistingState(bool edit, string? text)
        {
            //Arrange
            var comment = ExistingComment(CommentStatus.Accepted);
            var createdAt = comment.CreatedAt;

            //Acct
            // Null deliberately exercises the runtime domain guard.
            Action act = edit
                ? () => comment.Edit(text!)
                : () => new CommentBuilder().SetText(text!).Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            AssertOriginalComment(comment, CommentStatus.Accepted, createdAt);
        }

        public static IEnumerable<object[]> SuccessfulEdits()
        {
            foreach (var status in new[] { CommentStatus.Pending, CommentStatus.Accepted, CommentStatus.Rejected })
            foreach (var length in new[] { 1, 4000 })
                yield return new object[] { status, length };
        }

        [Theory]
        [MemberData(nameof(SuccessfulEdits))]
        public void Edit_ShouldUpdateText_ResetModerationAndPreserveIdentity(CommentStatus originalStatus, int textLength)
        {
            //Arrange
            var comment = ExistingComment(originalStatus);
            var createdAt = comment.CreatedAt;
            var text = new string('t', textLength);

            //Acct
            comment.Edit($"  {text}  ");

            //Assert
            comment.Text.Should().Be(text);
            comment.CommentStatus.Should().Be(CommentStatus.Pending);
            comment.UpdatedAt.Should().NotBe(PreviousUpdate);
            comment.UpdatedAt.Kind.Should().Be(DateTimeKind.Utc);
            comment.Id.Should().Be(99);
            comment.UserId.Should().Be(42);
            comment.BookId.Should().Be(73);
            comment.CreatedAt.Should().Be(createdAt);
        }

        [Theory]
        [InlineData(CommentStatus.Accepted)]
        [InlineData(CommentStatus.Rejected)]
        public void Edit_ShouldPreserveModerationAndTimestamp_WhenLongTextIsRejected(CommentStatus status)
        {
            //Arrange
            var comment = ExistingComment(status);
            var createdAt = comment.CreatedAt;

            //Acct
            Action act = () => comment.Edit(new string('t', 4001));

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            AssertOriginalComment(comment, status, createdAt);
        }

        public static IEnumerable<object[]> StatusChanges()
        {
            foreach (var original in new[] { CommentStatus.Pending, CommentStatus.Accepted, CommentStatus.Rejected })
            foreach (var target in new[] { CommentStatus.Pending, CommentStatus.Accepted, CommentStatus.Rejected })
                yield return new object[] { original, target };
        }

        [Theory]
        [MemberData(nameof(StatusChanges))]
        public void ChangeStatus_ShouldAcceptDefinedStatus_AndPreserveTextAndIdentity(
            CommentStatus originalStatus, CommentStatus targetStatus)
        {
            //Arrange
            var comment = ExistingComment(originalStatus);
            var createdAt = comment.CreatedAt;

            //Acct
            comment.ChangeStatus(targetStatus);

            //Assert
            comment.CommentStatus.Should().Be(targetStatus);
            comment.Text.Should().Be("Original review");
            comment.UpdatedAt.Should().NotBe(PreviousUpdate);
            comment.UpdatedAt.Kind.Should().Be(DateTimeKind.Utc);
            comment.Id.Should().Be(99);
            comment.UserId.Should().Be(42);
            comment.BookId.Should().Be(73);
            comment.CreatedAt.Should().Be(createdAt);
        }

        public static IEnumerable<object[]> InvalidStatusChanges()
        {
            foreach (var original in new[] { CommentStatus.Pending, CommentStatus.Accepted, CommentStatus.Rejected })
            foreach (var target in new[] { -1, 3, int.MaxValue })
                yield return new object[] { original, target };
        }

        [Theory]
        [MemberData(nameof(InvalidStatusChanges))]
        public void ChangeStatus_ShouldRejectUndefinedStatus_WithoutChangingExistingState(
            CommentStatus originalStatus, int invalidStatus)
        {
            //Arrange
            var comment = ExistingComment(originalStatus);
            var createdAt = comment.CreatedAt;

            //Acct
            Action act = () => comment.ChangeStatus((CommentStatus)invalidStatus);

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            AssertOriginalComment(comment, originalStatus, createdAt);
        }

        [Fact]
        public void Edit_ShouldPreserveInternalWhitespace_AndResetStatusEvenWhenTextIsUnchanged()
        {
            //Arrange
            var comment = ExistingComment(CommentStatus.Accepted);
            var text = comment.Text;

            //Acct
            comment.Edit(text);

            //Assert
            comment.Text.Should().Be(text);
            comment.CommentStatus.Should().Be(CommentStatus.Pending);

            //Acct
            comment.Edit("  First  line\nSecond line  ");

            //Assert
            comment.Text.Should().Be("First  line\nSecond line");
        }

        [Fact]
        public void Comment_ShouldAllowSuccessfulEditAndModeration_AfterRejectedOperations()
        {
            //Arrange
            var comment = ExistingComment(CommentStatus.Rejected);
            Action invalidStatus = () => comment.ChangeStatus((CommentStatus)(-1));

            //Acct
            var error = Record.Exception(invalidStatus);

            //Assert
            error.Should().BeOfType<InvalidDomainException>();
            comment.CommentStatus.Should().Be(CommentStatus.Rejected);

            //Acct
            comment.Edit("Updated review");
            comment.ChangeStatus(CommentStatus.Accepted);

            //Assert
            comment.Text.Should().Be("Updated review");
            comment.CommentStatus.Should().Be(CommentStatus.Accepted);
        }

        private static Comment ExistingComment(CommentStatus status)
        {
            var comment = new CommentBuilder().SetUserId(42).SetBookId(73).SetText("Original review").Build();
            comment.ChangeStatus(status);
            var id = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(id);
            id.SetValue(comment, 99L);
            var updatedAt = typeof(Comment).GetProperty(nameof(Comment.UpdatedAt));
            Assert.NotNull(updatedAt);
            updatedAt.SetValue(comment, PreviousUpdate);
            return comment;
        }

        private static void AssertOriginalComment(Comment comment, CommentStatus status, DateTime createdAt)
        {
            comment.Text.Should().Be("Original review");
            comment.CommentStatus.Should().Be(status);
            comment.UpdatedAt.Should().Be(PreviousUpdate);
            comment.Id.Should().Be(99);
            comment.UserId.Should().Be(42);
            comment.BookId.Should().Be(73);
            comment.CreatedAt.Should().Be(createdAt);
        }
    }
}
