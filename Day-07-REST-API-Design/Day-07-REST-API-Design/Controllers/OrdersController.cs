using Day07.RestApiDesign.DTOs;
using Day07.RestApiDesign.Models;
using Day07.RestApiDesign.Services;
using Microsoft.AspNetCore.Mvc;

namespace Day07.RestApiDesign.Controllers;

[Route("api/v1/orders")]
public sealed class OrdersController(IOrderService orders, IRestaurantService restaurants) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<OrderDto>), StatusCodes.Status200OK)]
    public ActionResult<PagedResult<OrderDto>> GetOrders([FromQuery] OrderQuery query)
    {
        if (query.Page < 1)
            return ProblemResponse(400, "INVALID_PAGE", "Invalid page", "Page must be 1 or greater.");
        if (query.Limit < 1 || query.Limit > 100)
            return ProblemResponse(400, "INVALID_LIMIT", "Invalid limit", "Limit must be between 1 and 100.");

        var total = orders.Count();
        var items = orders.GetAll(query).Select(ToDto).ToList();
        return Ok(new PagedResult<OrderDto>(items, query.Page, query.Limit, total,
            (int)Math.Ceiling(total / (double)query.Limit)));
    }

    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> GetOrder(int id)
    {
        var order = orders.GetById(id);
        return order is null
            ? ProblemResponse(404, "ORDER_NOT_FOUND", "Order not found", $"Order {id} does not exist.")
            : Ok(ToDto(order));
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> CreateOrder([FromBody] CreateOrderRequest request)
    {
        if (request.RestaurantId < 1)
            return ProblemResponse(400, "INVALID_RESTAURANT_ID", "Invalid restaurant id", "restaurantId must be a positive integer.");
        if (restaurants.GetById(request.RestaurantId) is null)
            return ProblemResponse(404, "RESTAURANT_NOT_FOUND", "Restaurant not found", "The selected restaurant does not exist.");
        if (request.Items is null || request.Items.Count == 0 || request.Items.Any(string.IsNullOrWhiteSpace))
            return ProblemResponse(400, "INVALID_ITEMS", "Invalid items", "Provide at least one non-empty item.");
        if (request.TotalEtb <= 0)
            return ProblemResponse(400, "INVALID_AMOUNT", "Invalid amount", "totalEtb must be greater than zero.");

        var created = orders.Create(request);
        return CreatedAtAction(nameof(GetOrder), new { id = created.Id }, ToDto(created));
    }

    [HttpPatch("{id:int:min(1)}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        if (!Enum.IsDefined(request.Status))
            return ProblemResponse(400, "INVALID_ORDER_STATUS", "Invalid order status", "The supplied status is not supported.");
        var updated = orders.UpdateStatus(id, request.Status);
        return updated is null
            ? ProblemResponse(404, "ORDER_NOT_FOUND", "Order not found", $"Order {id} does not exist.")
            : Ok(ToDto(updated));
    }

    [HttpDelete("{id:int:min(1)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult DeleteOrder(int id)
    {
        return orders.Delete(id)
            ? NoContent()
            : ProblemResponse(404, "ORDER_NOT_FOUND", "Order not found", $"Order {id} does not exist.");
    }

    private static OrderDto ToDto(Order order) =>
        new(order.Id, order.RestaurantId, order.Items, order.TotalEtb, order.Status, order.CreatedAtUtc);
}
