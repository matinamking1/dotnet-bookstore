using Common.Application;

namespace Shop.Application.Catalog.Authors.Create
{
    public record CreateAuthorCommand : IBaseCommand<long>
    {
        public string Name { get; private set; }
        public string Slug { get; private set; }
        public string? Biography { get; private set; } = null;

        public CreateAuthorCommand(string name, string slug, string? biography)
        {
            Name = name;
            Slug = slug;
            Biography = biography;
        }
    }
}