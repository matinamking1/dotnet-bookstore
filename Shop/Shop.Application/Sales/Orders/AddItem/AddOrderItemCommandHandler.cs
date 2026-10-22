using Common.Application;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Repository;
using Shop.Domain.Sales.Orders.ValueObject;

namespace Shop.Application.Sales.Orders.AddItem
{
    public class AddOrderItemCommandHandler : IBaseCommandHandler<AddOrderItemCommand>
    {
        private readonly IOrderRepository _orders;
        private readonly IListingRepository _listings;
        private readonly IBookEditionRepository _editions;
        private readonly IBookRepository _books;
        private readonly ISellerRepository _sellers;
        private readonly TimeProvider _time;

        public AddOrderItemCommandHandler(IOrderRepository orders, IListingRepository listings,
            IBookEditionRepository editions, IBookRepository books, ISellerRepository sellers, TimeProvider time)
        {
            _orders = orders;
            _listings = listings;
            _editions = editions;
            _books = books;
            _sellers = sellers;
            _time = time;
        }

        public async Task<OperationResult> Handle(AddOrderItemCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var listing = await _listings.GetAsync(request.ListingId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (listing == null) return OperationResult.NotFound();
            var seller = await _sellers.GetAsync(listing.SellerId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (seller?.SellerStatus != SellerStatus.Accepted || !listing.IsActive)
                return OperationResult.Error("عرضه یا فروشنده فعال نیست");
            var edition = await _editions.GetAsync(listing.BookEditionId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (edition == null) return OperationResult.NotFound();
            var book = await _books.GetAsync(edition.BookId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (book == null) return OperationResult.NotFound();
            var order = await _orders.CurrentOrderBy(request.UserId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            var isNew = order == null;
            order ??= new Order(request.UserId);
            var existingCount = order.OrderItems.FirstOrDefault(x => x.ListingId == listing.Id)?.Count ?? 0;
            if ((long)existingCount + request.Count > listing.AvailableCount(_time.GetUtcNow().UtcDateTime))
                return OperationResult.Error("موجودی کافی نیست");
            var snapshot = new PurchasedBook(book.Id, edition.Id, seller.Id, book.Title, edition.Isbn,
                edition.Publisher, edition.Translator, seller.ShopName, book.Slug,
                listing.ActualImageName ?? book.ImageName, listing.Condition, listing.ConditionDescription);
            cancellationToken.ThrowIfCancellationRequested();
            order.AddItem(listing.Id, listing.SalePrice, request.Count, snapshot);
            if (isNew) await _orders.AddAsync(order, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _orders.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}