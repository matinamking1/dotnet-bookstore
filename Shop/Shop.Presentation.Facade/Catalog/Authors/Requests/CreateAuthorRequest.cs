
namespace Shop.Presentation.Facade.Catalog.Authors.Requests
{
    public sealed record CreateAuthorRequest(string Name, string Slug, string? Biography)
    {
        public override string ToString() => "CreateAuthorRequest { [redacted] }";
    }
}
