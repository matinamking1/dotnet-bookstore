using Shop.Domain.Catalog.Books;

namespace Test.Domain.Domain.Catalog.Books.Builder
{
    internal sealed class BookImage
    {
        private string _imageName = "gallery.jpg";
        private int _sequence;

        public BookImage SetImageName(string imageName)
        {
            _imageName = imageName;
            return this;
        }

        public BookImage SetSequence(int sequence)
        {
            _sequence = sequence;
            return this;
        }

        public Shop.Domain.Catalog.Books.BookImage Build()
        {
            return new Shop.Domain.Catalog.Books.BookImage(_imageName, _sequence);
        }
    }
}