namespace Shop.Query.Catalog.Books.Index.DTOs
{
    public sealed record BookSummaryDto(long Id, string Title, string Slug, string ImageName);
}