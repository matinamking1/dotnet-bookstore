using Common.Application;
using Shop.Domain.Catalog.Editions.Enums;

namespace Shop.Application.Catalog.Editions.Edit
{
    public record EditBookEditionCommand : IBaseCommand
    {
        public long Id { get; private set; }
        public string? Isbn { get; private set; }
        public string Publisher { get; private set; }
        public string? Translator { get; private set; }
        public string Language { get; private set; }
        public int PublicationYear { get; private set; }
        public int EditionNumber { get; private set; }
        public int PageCount { get; private set; }
        public BookFormat Format { get; private set; }

        public EditBookEditionCommand(
            long id,
            string? isbn,
            string publisher,
            string? translator,
            string language,
            int publicationYear,
            int editionNumber,
            int pageCount,
            BookFormat format
        )
        {
            Id = id;
            Isbn = isbn;
            Publisher = publisher;
            Translator = translator;
            Language = language;
            PublicationYear = publicationYear;
            EditionNumber = editionNumber;
            PageCount = pageCount;
            Format = format;
        }
    }
}