using Common.Application;
using Shop.Presentation.Facade.Sales.Orders.Requests;
using Shop.Query.Sales.Orders.Index.DTOs;
using Shop.Query.Sales.Orders.Index.Filters;
using Shop.Query.Sales.Orders.Show.DTOs;

namespace Shop.Presentation.Facade.Sales.Orders
{
    public interface IOrderFacade
    {
        Task<OperationResult> AddOrderItemAsync(AddOrderItemRequest request, CancellationToken cancellationToken);
        Task<OperationResult> CancelOrderAsync(long orderId, CancellationToken cancellationToken);
        Task<OperationResult> CheckoutOrderAsync(long orderId, CheckoutOrderRequest request, CancellationToken cancellationToken);
        Task<OperationResult> ConfirmOrderPaymentAsync(long orderId, ConfirmOrderPaymentRequest request, CancellationToken cancellationToken);
        Task<OperationResult> DecreaseOrderItemQuantityAsync(long itemId, DecreaseOrderItemQuantityRequest request, CancellationToken cancellationToken);
        Task<OperationResult> DeliverOrderAsync(long orderId, long sellerId, CancellationToken cancellationToken);
        Task<OperationResult> ExpireOrderReservationAsync(long orderId, CancellationToken cancellationToken);
        Task<OperationResult> IncreaseOrderItemQuantityAsync(long itemId, IncreaseOrderItemQuantityRequest request, CancellationToken cancellationToken);
        Task<OperationResult> RemoveOrderItemAsync(long orderItemId, CancellationToken cancellationToken);
        Task<OperationResult> ShipOrderAsync(long orderId, ShipOrderRequest request, CancellationToken cancellationToken);
        Task<OrderFilterResult> GetManagedOrdersAsync(OrderFilterParam filter, CancellationToken cancellationToken);
        Task<OrderDto?> GetManagedOrderAsync(long userId, long orderId, CancellationToken cancellationToken);
        Task<OrderFilterResult> GetOrdersAsync(OrderFilterParam filter, CancellationToken cancellationToken);
        Task<OrderDto?> GetOrderByIdAsync(long orderId, CancellationToken cancellationToken);
    }
}
