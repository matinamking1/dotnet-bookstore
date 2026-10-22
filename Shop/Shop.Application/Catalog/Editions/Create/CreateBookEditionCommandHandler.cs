using Common.Application;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Repository;

namespace Shop.Application.Catalog.Editions.Create
{
    public class CreateBookEditionCommandHandler : IBaseCommandHandler<CreateBookEditionCommand, long>
    {
        private readonly IBookRepository _books;
        private readonly IBookEditionRepository _editions;

        public CreateBookEditionCommandHandler(IBookRepository books, IBookEditionRepository editions)
        {
            _books = books;
            _editions = editions;
        }

        public async Task<OperationResult<long>> Handle(CreateBookEditionCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var book = await _books.GetAsync(request.BookId, cancellationToken);
            if (book == null) return OperationResult<long>.NotFound();
            cancellationToken.ThrowIfCancellationRequested();
            if (book.Authors.Count == 0) return OperationResult<long>.Error("نویسنده کتاب مشخص نشده است");
            var edition = new BookEdition(request.BookId, request.Isbn, request.Publisher, request.Translator,
                request.Language, request.PublicationYear, request.EditionNumber, request.PageCount, request.Format);
            if (edition.Isbn != null && await _editions.ExistsAsync(x => x.Isbn == edition.Isbn, cancellationToken))
                return OperationResult<long>.Error("شابک تکراری است");
            cancellationToken.ThrowIfCancellationRequested();
            await _editions.AddAsync(edition, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _editions.Save(cancellationToken);
            return OperationResult<long>.Success(edition.Id);
        }
    }
}