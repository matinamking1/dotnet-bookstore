using Common.Application;

namespace Shop.Application.Catalog.Authors.Edit
{
    public record EditAuthorCommand : IBaseCommand
    {
        public long AuthorId { get; private set; }
        public string Name { get; private set; }
        public string Slug { get; private set; }
        public string? Biography { get; private set; } = null;

        public EditAuthorCommand(long authorId, string name, string slug, string? biography)
        {
            AuthorId = authorId;
            Name = name;
            Slug = slug;
            Biography = biography;
        }
    }
}