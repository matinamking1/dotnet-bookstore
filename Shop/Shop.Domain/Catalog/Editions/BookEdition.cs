using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Catalog.Editions.Enums;

namespace Shop.Domain.Catalog.Editions
{
    public sealed class BookEdition : AggregateRoot
    {
        public long BookId { get; private set; }
        public string? Isbn { get; private set; }
        public string Publisher { get; private set; } = string.Empty;
        public string? Translator { get; private set; }
        public string Language { get; private set; } = string.Empty;
        public int PublicationYear { get; private set; }
        public int EditionNumber { get; private set; }
        public int PageCount { get; private set; }
        public BookFormat Format { get; private set; }

        private BookEdition()
        {
        }

        public BookEdition(long bookId, string? isbn, string publisher, string? translator, string language,
            int publicationYear, int editionNumber, int pageCount, BookFormat format)
        {
            BookId = DomainGuard.Id(bookId, nameof(BookId));
            Edit(isbn, publisher, translator, language, publicationYear, editionNumber, pageCount, format);
        }

        public void Edit(string? isbn, string publisher, string? translator, string language,
            int publicationYear, int editionNumber, int pageCount, BookFormat format)
        {
            var normalizedIsbn = NormalizeIsbn(isbn);
            var validPublisher = DomainGuard.Text(publisher, nameof(Publisher), 200);
            var validTranslator = translator == null ? null : DomainGuard.Text(translator, nameof(Translator), 200);
            var validLanguage = DomainGuard.Text(language, nameof(Language), 50);
            if (publicationYear is < 1 or > 9999) throw new InvalidDomainException("سال انتشار نامعتبر است");
            DomainGuard.Positive(editionNumber, nameof(EditionNumber));
            DomainGuard.Positive(pageCount, nameof(PageCount));
            DomainGuard.EnumValue(format);
            Isbn = normalizedIsbn;
            Publisher = validPublisher;
            Translator = validTranslator;
            Language = validLanguage;
            PublicationYear = publicationYear;
            EditionNumber = editionNumber;
            PageCount = pageCount;
            Format = format;
        }

        public static string? NormalizeIsbn(string? isbn)
        {
            if (isbn == null) return null; // Older books may have no ISBN.
            var digits = isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant();
            var valid = false;
            if (digits.Length == 13 && digits.All(char.IsAsciiDigit) &&
                (digits.StartsWith("978", StringComparison.Ordinal) ||
                 digits.StartsWith("979", StringComparison.Ordinal)))
            {
                valid = digits.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum() % 10 == 0;
            }
            else if (digits.Length == 10 && digits.Take(9).All(char.IsAsciiDigit) &&
                     (char.IsAsciiDigit(digits[9]) || digits[9] == 'X'))
            {
                valid = digits.Select((c, i) => (c == 'X' ? 10 : c - '0') * (10 - i)).Sum() % 11 == 0;
            }

            if (!valid) throw new InvalidDomainException("شابک نامعتبر است");
            if (digits.Length == 10)
            {
                var prefix = "978" + digits[..9];
                var sum = prefix.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum();
                return prefix + ((10 - sum % 10) % 10);
            }

            return digits;
        }
    }
}