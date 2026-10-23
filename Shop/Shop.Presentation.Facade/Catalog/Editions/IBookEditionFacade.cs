using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Catalog.Editions.Requests;
using Shop.Query.Catalog.Editions.Shared.DTOs;

namespace Shop.Presentation.Facade.Catalog.Editions
{
    public interface IBookEditionFacade
    {
        Task<OperationResult<long>> CreateBookEditionAsync(long bookId, CreateBookEditionRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditBookEditionAsync(long id, EditBookEditionRequest request, CancellationToken cancellationToken);
        Task<PagedResult<BookEditionDto>> GetBookEditionsAsync(long bookId, int page, int take, CancellationToken cancellationToken);
        Task<BookEditionDto?> GetBookEditionByIdAsync(long editionId, CancellationToken cancellationToken);
    }
}
