using Common.Application;
using Common.Application.Files;

namespace Shop.Application.Catalog.Books.AddImage
{
    public record AddBookImageCommand : IBaseCommand
    {
        public long BookId { get; private set; }
        public IUploadedFile? ImageName { get; private set; }
        public int Sequence { get; private set; }

        public AddBookImageCommand(long bookId, IUploadedFile? imageName, int sequence)
        {
            BookId = bookId;
            ImageName = imageName;
            Sequence = sequence;
        }
    }
}