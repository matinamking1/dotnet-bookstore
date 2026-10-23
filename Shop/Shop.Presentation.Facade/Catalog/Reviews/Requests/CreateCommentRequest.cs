
namespace Shop.Presentation.Facade.Catalog.Reviews.Requests
{
    public sealed record CreateCommentRequest(string Text)
    {
        public override string ToString() => "CreateCommentRequest { [redacted] }";
    }
}
