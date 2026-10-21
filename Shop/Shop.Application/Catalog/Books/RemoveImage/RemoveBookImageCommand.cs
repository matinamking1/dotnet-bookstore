using Common.Application;

namespace Shop.Application.Catalog.Books.RemoveImage
{
    public record RemoveBookImageCommand : IBaseCommand
    {
        public long BookId { get; private set; }
        public long BookImageId { get; private set; }

        public RemoveBookImageCommand(long bookId, long bookImageId)
        {
            BookId = bookId;
            BookImageId = bookImageId;
        }
    }
}