using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;

namespace Test.Domain.Domain.Catalog.Editions.Builder
{
    internal sealed class BookEditionBuilder
    {
        private long _bookId = 1;
        private string? _isbn;
        private string _publisher = "Test Publisher";
        private string? _translator;
        private string _language = "fa";
        private int _publicationYear = 1403;
        private int _editionNumber = 1;
        private int _pageCount = 100;
        private BookFormat _format = BookFormat.Paperback;

        public BookEditionBuilder SetBookId(long bookId)
        {
            _bookId = bookId;
            return this;
        }

        public BookEditionBuilder SetIsbn(string? isbn)
        {
            _isbn = isbn;
            return this;
        }

        public BookEditionBuilder SetPublisher(string publisher)
        {
            _publisher = publisher;
            return this;
        }

        public BookEditionBuilder SetTranslator(string? translator)
        {
            _translator = translator;
            return this;
        }

        public BookEditionBuilder SetLanguage(string language)
        {
            _language = language;
            return this;
        }

        public BookEditionBuilder SetPublicationYear(int publicationYear)
        {
            _publicationYear = publicationYear;
            return this;
        }

        public BookEditionBuilder SetEditionNumber(int editionNumber)
        {
            _editionNumber = editionNumber;
            return this;
        }

        public BookEditionBuilder SetPageCount(int pageCount)
        {
            _pageCount = pageCount;
            return this;
        }

        public BookEditionBuilder SetFormat(BookFormat format)
        {
            _format = format;
            return this;
        }

        public BookEdition Build()
        {
            return new BookEdition(_bookId, _isbn, _publisher, _translator, _language,
                _publicationYear, _editionNumber, _pageCount, _format);
        }
    }
}