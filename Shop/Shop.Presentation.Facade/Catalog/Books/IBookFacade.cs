using Common.Application;
using Common.Query.Pagination;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Presentation.Facade.Catalog.Books.Requests;
using Shop.Query.Catalog.Books.Index.DTOs;
using Shop.Query.Catalog.Books.Index.Search.DTOs;
using Shop.Query.Catalog.Books.Show.DTOs;

namespace Shop.Presentation.Facade.Catalog.Books
{
    public interface IBookFacade
    {
        Task<OperationResult> AddBookImageAsync(long bookId, AddBookImageRequest request, CancellationToken cancellationToken);
        Task<OperationResult> CreateBookAsync(CreateBookRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditBookAsync(long bookId, EditBookRequest request, CancellationToken cancellationToken);
        Task<OperationResult> RemoveBookImageAsync(long bookId, long bookImageId, CancellationToken cancellationToken);
        Task<PagedResult<BookSummaryDto>> GetBooksAsync(int page, int take, string? text, CancellationToken cancellationToken);
        Task<BookDetailsDto?> GetBookByIdAsync(long bookId, CancellationToken cancellationToken);
        Task<PagedResult<BookOfferDto>> SearchBooksAsync(string? text, string? author, string? publisher, string? translator, string? isbn, BookCondition? condition, decimal? maximumPrice, int page, int take, CancellationToken cancellationToken);
    }
}
