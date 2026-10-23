using Shop.Domain.Catalog.Editions.Enums;

namespace Shop.Presentation.Facade.Catalog.Editions.Requests
{
    public sealed record CreateBookEditionRequest(string? Isbn, string Publisher, string? Translator, string Language, int PublicationYear, int EditionNumber, int PageCount, BookFormat Format)
    {
        public override string ToString() => "CreateBookEditionRequest { [redacted] }";
    }
}
