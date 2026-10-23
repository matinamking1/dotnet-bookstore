
namespace Shop.Presentation.Facade.Catalog.Reviews.Requests
{
    public sealed record EditCommentRequest(long BookId, string Text)
    {
        public override string ToString() => "EditCommentRequest { [redacted] }";
    }
}
