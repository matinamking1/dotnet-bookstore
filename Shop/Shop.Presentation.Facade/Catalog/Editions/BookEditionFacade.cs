using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Catalog.Editions.Create;
using Shop.Application.Catalog.Editions.Edit;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Catalog.Editions.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Catalog.Editions.Index;
using Shop.Query.Catalog.Editions.Shared.DTOs;
using Shop.Query.Catalog.Editions.Show;

namespace Shop.Presentation.Facade.Catalog.Editions
{
    internal sealed class BookEditionFacade : IBookEditionFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public BookEditionFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult<long>> CreateBookEditionAsync(long bookId, CreateBookEditionRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateBookEditionCommand(bookId, request.Isbn, request.Publisher, request.Translator, request.Language, request.PublicationYear, request.EditionNumber, request.PageCount, request.Format), cancellationToken);
        }

        public async Task<OperationResult> EditBookEditionAsync(long id, EditBookEditionRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditBookEditionCommand(id, request.Isbn, request.Publisher, request.Translator, request.Language, request.PublicationYear, request.EditionNumber, request.PageCount, request.Format), cancellationToken);
        }

        public async Task<PagedResult<BookEditionDto>> GetBookEditionsAsync(long bookId, int page, int take, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetBookEditionsQuery(bookId, page, take), cancellationToken);
        }

        public async Task<BookEditionDto?> GetBookEditionByIdAsync(long editionId, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetBookEditionByIdQuery(editionId), cancellationToken);
        }

    }
}
