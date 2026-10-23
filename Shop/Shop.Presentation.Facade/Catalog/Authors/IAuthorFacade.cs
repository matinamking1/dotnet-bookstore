using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Catalog.Authors.Requests;
using Shop.Query.Catalog.Authors.Index.DTOs;
using Shop.Query.Catalog.Authors.Show.DTOs;
using Shop.Query.Catalog.Books.Index.DTOs;

namespace Shop.Presentation.Facade.Catalog.Authors
{
    public interface IAuthorFacade
    {
        Task<OperationResult<long>> CreateAuthorAsync(CreateAuthorRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditAuthorAsync(long authorId, EditAuthorRequest request, CancellationToken cancellationToken);
        Task<PagedResult<AuthorSummaryDto>> GetAuthorsAsync(int page, int take, string? text, CancellationToken cancellationToken);
        Task<AuthorDetailsDto?> GetAuthorByIdAsync(long authorId, CancellationToken cancellationToken);
        Task<PagedResult<BookSummaryDto>> GetAuthorBooksAsync(long authorId, int page, int take, CancellationToken cancellationToken);
    }
}
