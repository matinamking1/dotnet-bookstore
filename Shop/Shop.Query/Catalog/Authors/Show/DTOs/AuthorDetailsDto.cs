namespace Shop.Query.Catalog.Authors.Show.DTOs
{
    public sealed record AuthorDetailsDto(long Id, string Name, string Slug, string? Biography, int BookCount);
}