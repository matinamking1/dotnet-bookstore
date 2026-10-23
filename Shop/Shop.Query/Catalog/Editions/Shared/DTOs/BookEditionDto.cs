
namespace Shop.Query.Catalog.Editions.Shared.DTOs
{
    public sealed record BookEditionDto(long Id, long BookId, string? Isbn, string Publisher, string? Translator, string Language, int PublicationYear, int EditionNumber, int PageCount, Shop.Domain.Catalog.Editions.Enums.BookFormat Format);
}
