using Common.Application;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Shop.Domain.Catalog.Editions.Repository;

namespace Shop.Application.Catalog.Editions
{
    public record CreateBookEditionCommand(long BookId, string? Isbn, string Publisher, string? Translator,
        string Language, int PublicationYear, int EditionNumber, int PageCount, BookFormat Format) : IBaseCommand<long>;
    public record EditBookEditionCommand(long Id, string? Isbn, string Publisher, string? Translator,
        string Language, int PublicationYear, int EditionNumber, int PageCount, BookFormat Format) : IBaseCommand;

    public class BookEditionCommandHandler : IBaseCommandHandler<CreateBookEditionCommand, long>,
        IBaseCommandHandler<EditBookEditionCommand>
    {
        private readonly IBookRepository _books;
        private readonly IBookEditionRepository _editions;
        public BookEditionCommandHandler(IBookRepository books, IBookEditionRepository editions)
        { _books = books; _editions = editions; }

        public async Task<OperationResult<long>> Handle(CreateBookEditionCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var book = await _books.GetAsync(request.BookId, cancellationToken);
            if (book == null) return OperationResult<long>.NotFound();
            if (book.Authors.Count == 0) return OperationResult<long>.Error("نویسنده کتاب مشخص نشده است");
            var edition = new BookEdition(request.BookId, request.Isbn, request.Publisher, request.Translator,
                request.Language, request.PublicationYear, request.EditionNumber, request.PageCount, request.Format);
            if (edition.Isbn != null && await _editions.ExistsAsync(x => x.Isbn == edition.Isbn, cancellationToken))
                return OperationResult<long>.Error("شابک تکراری است");
            await _editions.AddAsync(edition, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _editions.Save(cancellationToken);
            return OperationResult<long>.Success(edition.Id);
        }

        public async Task<OperationResult> Handle(EditBookEditionCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var edition = await _editions.GetTracking(request.Id, cancellationToken);
            if (edition == null) return OperationResult.NotFound();
            var isbn = BookEdition.NormalizeIsbn(request.Isbn);
            if (isbn != null && await _editions.ExistsAsync(x => x.Id != request.Id && x.Isbn == isbn, cancellationToken))
                return OperationResult.Error("شابک تکراری است");
            edition.Edit(isbn, request.Publisher, request.Translator, request.Language,
                request.PublicationYear, request.EditionNumber, request.PageCount, request.Format);
            cancellationToken.ThrowIfCancellationRequested();
            await _editions.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}
