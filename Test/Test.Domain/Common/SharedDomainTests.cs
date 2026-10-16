using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Utils;

namespace Test.Domain.Common
{
    public class SharedDomainTests
    {
        [Theory]
        [InlineData(null, false)]
        [InlineData("", false)]
        [InlineData("  ", false)]
        [InlineData("123", false)]
        [InlineData("۱۲۳", false)]
        [InlineData("کتاب", true)]
        [InlineData("Book 2", true)]
        public void Text_check_rejects_missing_and_numeric_values(string? value, bool expected) =>
            Assert.Equal(expected, value.IsText());

        [Theory]
        [InlineData("reader@example.com", "r...")]
        [InlineData("r@example.com", "r...")]
        [InlineData("reader", "r...")]
        [InlineData("", "...")]
        [InlineData("@example.com", "...")]
        public void Legacy_email_mask_hides_local_part_and_domain(string value, string expected) =>
            Assert.Equal(expected, value.SetUnReadableEmail());

        [Fact]
        public void Text_transformations_reject_null_explicitly()
        {
            Assert.Throws<ArgumentNullException>(() => TextHelper.SetUnReadableEmail(null!));
            Assert.Throws<ArgumentNullException>(() => TextHelper.ToSlug(null!));
            Assert.Throws<ArgumentNullException>(() => TextHelper.IsUniCode(null!));
        }

        [Theory]
        [InlineData(null, false)]
        [InlineData("", false)]
        [InlineData("reader", false)]
        [InlineData("reader@example.com", true)]
        [InlineData("reader@bücher.de", true)]
        public void Email_validation_handles_missing_and_international_domains(string? value, bool expected) =>
            Assert.Equal(expected, value.IsValidEmail());

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Required_text_uses_domain_exception(string? value) =>
            Assert.Throws<NullOrEmptyDomainException>(() => NullOrEmptyDomainException.CheckString(value, "Title"));

        [Theory]
        [InlineData(" Book Title! ", "book-title")]
        [InlineData("کتاب فارسی", "کتاب-فارسی")]
        [InlineData("A/B+C.D", "abcd")]
        public void Slug_normalization_preserves_existing_persisted_format(string value, string expected) =>
            Assert.Equal(expected, value.ToSlug());

        [Fact]
        public void Failed_event_add_preserves_collection_and_removal_preserves_other_events()
        {
            var root = new TestRoot();
            var first = new TestEvent();
            var second = new TestEvent();
            var events = root.DomainEvents;
            root.AddDomainEvent(first);
            root.AddDomainEvent(second);
            Assert.Throws<ArgumentNullException>(() => root.AddDomainEvent(null!));
            Assert.Equal(2, events.Count);
            root.RemoveDomainEvent(first);
            Assert.Same(second, Assert.Single(events));
            Assert.Equal(DateTimeKind.Utc, root.CreatedAt.Kind);
            Assert.Equal(DateTimeKind.Utc, second.CreatedAt.Kind);
            Assert.Equal(0, root.Id);
        }

        private sealed class TestRoot : AggregateRoot { }
        private sealed class TestEvent : BaseDomainEvent { }
    }
}
