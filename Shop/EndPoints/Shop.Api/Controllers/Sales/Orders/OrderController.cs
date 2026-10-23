using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Sales.Orders;
using Shop.Presentation.Facade.Sales.Orders.Requests;
using Shop.Query.Sales.Orders.Index.Filters;

namespace Shop.Api.Controllers.Sales.Orders
{
    [Route("api/v1")]
    public sealed class OrderController : ApiControllerBase
    {
        private readonly IOrderFacade _facade;
        public OrderController(IOrderFacade facade) => _facade = facade;

        [HttpGet("admin/orders")]
        [Authorize(Policy = "ManageOrders")]
        public async Task<IActionResult> GetManagedOrders([FromQuery] OrderFilterParam filter, CancellationToken cancellationToken) =>
            Read(await _facade.GetManagedOrdersAsync(filter, cancellationToken));

        [HttpGet("admin/users/{userId:long}/orders/{orderId:long}")]
        [Authorize(Policy = "ManageOrders")]
        public async Task<IActionResult> GetManagedOrder(long userId, long orderId, CancellationToken cancellationToken) =>
            Read(await _facade.GetManagedOrderAsync(userId, orderId, cancellationToken));

        [HttpPost("users/me/cart/items")]
        [Authorize]
        public async Task<IActionResult> AddOrderItem([FromBody] AddOrderItemRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.AddOrderItemAsync(request, cancellationToken), created: false);

        [HttpPost("orders/{orderId:long}/cancellations")]
        [Authorize]
        public async Task<IActionResult> CancelOrder([FromRoute] long orderId, CancellationToken cancellationToken) =>
            Write(await _facade.CancelOrderAsync(orderId, cancellationToken), created: false);

        [HttpPost("orders/{orderId:long}/checkout")]
        [Authorize]
        public async Task<IActionResult> CheckoutOrder([FromRoute] long orderId, [FromBody] CheckoutOrderRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CheckoutOrderAsync(orderId, request, cancellationToken), created: false);

        [HttpPost("internal/orders/{orderId:long}/payment-confirmations")]
        [Authorize(Policy = "ManageOrders")]
        public async Task<IActionResult> ConfirmOrderPayment([FromRoute] long orderId, [FromBody] ConfirmOrderPaymentRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.ConfirmOrderPaymentAsync(orderId, request, cancellationToken), created: false);

        [HttpPost("users/me/cart/items/{itemId:long}/decreases")]
        [Authorize]
        public async Task<IActionResult> DecreaseOrderItemQuantity([FromRoute] long itemId, [FromBody] DecreaseOrderItemQuantityRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.DecreaseOrderItemQuantityAsync(itemId, request, cancellationToken), created: false);

        [HttpPost("orders/{orderId:long}/shipments/{sellerId:long}/delivery")]
        [Authorize]
        public async Task<IActionResult> DeliverOrder([FromRoute] long orderId, [FromRoute] long sellerId, CancellationToken cancellationToken) =>
            Write(await _facade.DeliverOrderAsync(orderId, sellerId, cancellationToken), created: false);

        [HttpPost("internal/orders/{orderId:long}/reservation-expirations")]
        [Authorize(Policy = "ManageOrders")]
        public async Task<IActionResult> ExpireOrderReservation([FromRoute] long orderId, CancellationToken cancellationToken) =>
            Write(await _facade.ExpireOrderReservationAsync(orderId, cancellationToken), created: false);

        [HttpPost("users/me/cart/items/{itemId:long}/increases")]
        [Authorize]
        public async Task<IActionResult> IncreaseOrderItemQuantity([FromRoute] long itemId, [FromBody] IncreaseOrderItemQuantityRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.IncreaseOrderItemQuantityAsync(itemId, request, cancellationToken), created: false);

        [HttpDelete("users/me/cart/items/{orderItemId:long}")]
        [Authorize]
        public async Task<IActionResult> RemoveOrderItem([FromRoute] long orderItemId, CancellationToken cancellationToken) =>
            Write(await _facade.RemoveOrderItemAsync(orderItemId, cancellationToken), created: false);

        [HttpPost("seller/me/orders/{orderId:long}/shipments")]
        [Authorize]
        public async Task<IActionResult> ShipOrder([FromRoute] long orderId, [FromBody] ShipOrderRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.ShipOrderAsync(orderId, request, cancellationToken), created: false);

        [HttpGet("users/me/orders")]
        [Authorize]
        public async Task<IActionResult> GetOrders(CancellationToken cancellationToken, [FromQuery] OrderFilterParam filter) =>
            Read(await _facade.GetOrdersAsync(filter, cancellationToken));

        [HttpGet("orders/{orderId:long}")]
        [Authorize]
        public async Task<IActionResult> GetOrderById(CancellationToken cancellationToken, [FromRoute] long orderId) =>
            Read(await _facade.GetOrderByIdAsync(orderId, cancellationToken));
    }
}
