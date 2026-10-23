using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Catalog.Authors.Create;
using Shop.Application.Catalog.Authors.Edit;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Catalog.Authors.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Catalog.Authors.Books.Index;
using Shop.Query.Catalog.Authors.Index;
using Shop.Query.Catalog.Authors.Index.DTOs;
using Shop.Query.Catalog.Authors.Show;
using Shop.Query.Catalog.Authors.Show.DTOs;
using Shop.Query.Catalog.Books.Index.DTOs;

namespace Shop.Presentation.Facade.Catalog.Authors
{
    internal sealed class AuthorFacade : IAuthorFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public AuthorFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult<long>> CreateAuthorAsync(CreateAuthorRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateAuthorCommand(request.Name, request.Slug, request.Biography), cancellationToken);
        }

        public async Task<OperationResult> EditAuthorAsync(long authorId, EditAuthorRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditAuthorCommand(authorId, request.Name, request.Slug, request.Biography), cancellationToken);
        }

        public async Task<PagedResult<AuthorSummaryDto>> GetAuthorsAsync(int page, int take, string? text, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetAuthorsQuery(page, take, text), cancellationToken);
        }

        public async Task<AuthorDetailsDto?> GetAuthorByIdAsync(long authorId, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetAuthorByIdQuery(authorId), cancellationToken);
        }

        public async Task<PagedResult<BookSummaryDto>> GetAuthorBooksAsync(long authorId, int page, int take, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetAuthorBooksQuery(authorId, page, take), cancellationToken);
        }

    }
}
