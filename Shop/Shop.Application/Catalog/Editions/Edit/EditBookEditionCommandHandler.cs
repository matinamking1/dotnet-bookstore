using Common.Application;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Repository;

namespace Shop.Application.Catalog.Editions.Edit
{
    public class EditBookEditionCommandHandler : IBaseCommandHandler<EditBookEditionCommand>
    {
        private readonly IBookRepository _books;
        private readonly IBookEditionRepository _editions;

        public EditBookEditionCommandHandler(IBookRepository books, IBookEditionRepository editions)
        {
            _books = books;
            _editions = editions;
        }


        public async Task<OperationResult> Handle(EditBookEditionCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var edition = await _editions.GetTracking(request.Id, cancellationToken);
            if (edition == null) return OperationResult.NotFound();
            cancellationToken.ThrowIfCancellationRequested();
            var isbn = BookEdition.NormalizeIsbn(request.Isbn);
            if (isbn != null &&
                await _editions.ExistsAsync(x => x.Id != request.Id && x.Isbn == isbn, cancellationToken))
                return OperationResult.Error("شابک تکراری است");
            cancellationToken.ThrowIfCancellationRequested();
            edition.Edit(isbn, request.Publisher, request.Translator, request.Language,
                request.PublicationYear, request.EditionNumber, request.PageCount, request.Format);
            cancellationToken.ThrowIfCancellationRequested();
            await _editions.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}