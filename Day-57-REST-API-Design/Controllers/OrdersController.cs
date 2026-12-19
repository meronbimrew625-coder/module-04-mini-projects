using Day57RestApiDesign.DTOs;
using Day57RestApiDesign.Services;
using Microsoft.AspNetCore.Mvc;

namespace Day57RestApiDesign.Controllers;

[ApiController]
[Route("api/v1/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    public OrdersController(IOrderService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<OrderDto>), StatusCodes.Status200OK)]
    public ActionResult<PagedResult<OrderDto>> GetOrders([FromQuery] int page = 1, [FromQuery] int limit = 10)
    {
        if (page < 1 || limit < 1 || limit > 50)
            return BadRequest(new { message = "Page must be >= 1 and limit must be 1-50." });
        return Ok(_service.GetOrders(page, limit));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> GetOrder(int id)
    {
        var order = _service.GetOrderById(id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> CreateOrder([FromBody] CreateOrderRequest request)
    {
        if (request.RestaurantId < 1 || string.IsNullOrWhiteSpace(request.CustomerName) ||
            request.Items is null || request.Items.Count == 0 ||
            request.Items.Any(string.IsNullOrWhiteSpace) || request.TotalEtb <= 0)
            return BadRequest(new { message = "Provide a valid restaurantId, customerName, at least one item, and positive totalEtb." });

        var created = _service.CreateOrder(request);
        if (created is null)
            return NotFound(new { message = "Restaurant was not found." });

        return CreatedAtAction(nameof(GetOrder), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        if (!Enum.IsDefined(request.Status))
            return BadRequest(new { message = "Invalid order status." });

        var updated = _service.UpdateStatus(id, request.Status);
        return updated is null ? NotFound() : Ok(updated);
    }
}
