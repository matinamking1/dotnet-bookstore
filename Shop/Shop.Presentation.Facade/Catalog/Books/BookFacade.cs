using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Catalog.Books.AddImage;
using Shop.Application.Catalog.Books.Create;
using Shop.Application.Catalog.Books.Edit;
using Shop.Application.Catalog.Books.RemoveImage;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Presentation.Facade.Catalog.Books.Requests;
using Shop.Presentation.Facade.Files;
using Shop.Presentation.Facade.Security;
using Shop.Query.Catalog.Books.Index;
using Shop.Query.Catalog.Books.Index.DTOs;
using Shop.Query.Catalog.Books.Index.Search;
using Shop.Query.Catalog.Books.Index.Search.DTOs;
using Shop.Query.Catalog.Books.Show;
using Shop.Query.Catalog.Books.Show.DTOs;

namespace Shop.Presentation.Facade.Catalog.Books
{
    internal sealed class BookFacade : IBookFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public BookFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> AddBookImageAsync(long bookId, AddBookImageRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new AddBookImageCommand(bookId, request.ImageName == null ? null : new FormFileAdapter(request.ImageName), request.Sequence), cancellationToken);
        }

        public async Task<OperationResult> CreateBookAsync(CreateBookRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateBookCommand(request.Title, new FormFileAdapter(request.ImageName), request.Description, request.CategoryId, request.SubCategoryId, request.SecondarySubCategoryId, request.Slug, request.SeoData.ToDomain(), request.BookSpecifications, request.AuthorIds), cancellationToken);
        }

        public async Task<OperationResult> EditBookAsync(long bookId, EditBookRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditBookCommand(bookId, request.Title, request.ImageName == null ? null : new FormFileAdapter(request.ImageName), request.Description, request.CategoryId, request.SubCategoryId, request.SecondarySubCategoryId, request.Slug, request.SeoData.ToDomain(), request.BookSpecifications, request.AuthorIds), cancellationToken);
        }

        public async Task<OperationResult> RemoveBookImageAsync(long bookId, long bookImageId, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            return await _sender.Send(new RemoveBookImageCommand(bookId, bookImageId), cancellationToken);
        }

        public async Task<PagedResult<BookSummaryDto>> GetBooksAsync(int page, int take, string? text, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            return await _sender.Send(new GetBooksQuery(page, take, text), cancellationToken);
        }

        public async Task<BookDetailsDto?> GetBookByIdAsync(long bookId, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetBookByIdQuery(bookId), cancellationToken);
        }

        public async Task<PagedResult<BookOfferDto>> SearchBooksAsync(string? text, string? author, string? publisher, string? translator, string? isbn, BookCondition? condition, decimal? maximumPrice, int page, int take, CancellationToken cancellationToken)
        {
            return await _sender.Send(new SearchBooksQuery(text, author, publisher, translator, isbn, condition, maximumPrice, page, take), cancellationToken);
        }

    }
}
