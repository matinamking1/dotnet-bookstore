using Common.Application;
using MediatR;
using Shop.Application.Sales.Orders.AddItem;
using Shop.Application.Sales.Orders.Cancel;
using Shop.Application.Sales.Orders.Checkout;
using Shop.Application.Sales.Orders.ConfirmPayment;
using Shop.Application.Sales.Orders.DecreaseItemQuantity;
using Shop.Application.Sales.Orders.Deliver;
using Shop.Application.Sales.Orders.ExpireReservation;
using Shop.Application.Sales.Orders.IncreaseItemQuantity;
using Shop.Application.Sales.Orders.RemoveItem;
using Shop.Application.Sales.Orders.Ship;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Sales.Orders.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Sales.Orders.Index;
using Shop.Query.Sales.Orders.Index.DTOs;
using Shop.Query.Sales.Orders.Index.Filters;
using Shop.Query.Sales.Orders.Show;
using Shop.Query.Sales.Orders.Show.DTOs;

namespace Shop.Presentation.Facade.Sales.Orders
{
    internal sealed class OrderFacade : IOrderFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public OrderFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> AddOrderItemAsync(AddOrderItemRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new AddOrderItemCommand(_actor.RequireUserId(), request.ListingId, request.Count), cancellationToken);
        }

        public async Task<OperationResult> CancelOrderAsync(long orderId, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new CancelOrderCommand(_actor.RequireUserId(), orderId), cancellationToken);
        }

        public async Task<OperationResult> CheckoutOrderAsync(long orderId, CheckoutOrderRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CheckoutOrderCommand(_actor.RequireUserId(), orderId, request.CityId, request.PostalCode, request.PostalAddress, request.PhoneNumber, request.Name, request.Family, request.NationalCode), cancellationToken);
        }

        public async Task<OperationResult> ConfirmOrderPaymentAsync(long orderId, ConfirmOrderPaymentRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageOrders);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new ConfirmOrderPaymentCommand(orderId, request.PaymentReference), cancellationToken);
        }

        public async Task<OperationResult> DecreaseOrderItemQuantityAsync(long itemId, DecreaseOrderItemQuantityRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new DecreaseOrderItemQuantityCommand(_actor.RequireUserId(), itemId, request.Count), cancellationToken);
        }

        public async Task<OperationResult> DeliverOrderAsync(long orderId, long sellerId, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new DeliverOrderCommand(_actor.RequireUserId(), orderId, sellerId), cancellationToken);
        }

        public async Task<OperationResult> ExpireOrderReservationAsync(long orderId, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageOrders);
            return await _sender.Send(new ExpireOrderReservationCommand(orderId), cancellationToken);
        }

        public async Task<OperationResult> IncreaseOrderItemQuantityAsync(long itemId, IncreaseOrderItemQuantityRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new IncreaseOrderItemQuantityCommand(_actor.RequireUserId(), itemId, request.Count), cancellationToken);
        }

        public async Task<OperationResult> RemoveOrderItemAsync(long orderItemId, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new RemoveOrderItemCommand(_actor.RequireUserId(), orderItemId), cancellationToken);
        }

        public async Task<OperationResult> ShipOrderAsync(long orderId, ShipOrderRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireSellerId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new ShipOrderCommand(_actor.RequireUserId(), orderId, _actor.RequireSellerId(), request.TrackingCode), cancellationToken);
        }

        public Task<OrderFilterResult> GetManagedOrdersAsync(OrderFilterParam filter, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageOrders);
            ArgumentNullException.ThrowIfNull(filter);
            return _sender.Send(new GetOrdersQuery(filter), cancellationToken);
        }

        public Task<OrderDto?> GetManagedOrderAsync(long userId, long orderId, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageOrders);
            return _sender.Send(new GetOrderByIdQuery(orderId, userId), cancellationToken);
        }

        public async Task<OrderFilterResult> GetOrdersAsync(OrderFilterParam filter, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(filter);
            filter = new OrderFilterParam { UserId = _actor.RequireUserId(), PageId = filter.PageId, Take = filter.Take, StartDate = filter.StartDate, EndDate = filter.EndDate, OrderStatus = filter.OrderStatus };
            return await _sender.Send(new GetOrdersQuery(filter), cancellationToken);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(long orderId, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new GetOrderByIdQuery(orderId, _actor.RequireUserId()), cancellationToken);
        }

    }
}
