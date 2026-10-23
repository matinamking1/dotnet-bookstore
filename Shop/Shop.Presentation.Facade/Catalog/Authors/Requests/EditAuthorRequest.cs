
namespace Shop.Presentation.Facade.Catalog.Authors.Requests
{
    public sealed record EditAuthorRequest(string Name, string Slug, string? Biography)
    {
        public override string ToString() => "EditAuthorRequest { [redacted] }";
    }
}
