using Day10.LoggingApi.Models;
using Day10.LoggingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Day10.LoggingApi.Controllers;

/// <summary>Operations for Addis Eats delivery orders.</summary>
[ApiController]
[Route("api/orders")]
[Tags("Orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orders, ILogger<OrdersController> logger)
    {
        _orders = orders;
        _logger = logger;
    }

    /// <summary>Returns all orders, newest first.</summary>
    /// <response code="200">Returns the order collection.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<OrderResponse>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<OrderResponse>> GetAll()
    {
        _logger.LogInformation("Orders list endpoint requested");
        return Ok(_orders.GetAll());
    }

    /// <summary>Returns one order by its identifier.</summary>
    /// <param name="id">Order identifier.</param>
    /// <response code="200">Returns the matching order.</response>
    /// <response code="404">The order was not found.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<OrderResponse> GetById(Guid id)
    {
        var order = _orders.GetById(id);
        if (order is null)
        {
            _logger.LogWarning("Order not found OrderId={OrderId}", id);
            return NotFound(new ApiErrorResponse("order_not_found",
                "The requested order was not found.", CorrelationId));
        }
        return Ok(order);
    }

    /// <summary>Creates a new delivery order.</summary>
    /// <remarks>Example: Abebe Kebede orders from Yod Abyssinia for delivery in Bole, Addis Ababa.</remarks>
    /// <response code="201">The order was created.</response>
    /// <response code="400">The request failed validation.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<OrderResponse> Create([FromBody] CreateOrderRequest request)
    {
        var order = _orders.Create(request);
        _logger.LogInformation("Order creation completed OrderId={OrderId}", order.Id);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    private string CorrelationId =>
        HttpContext.Items[Day10.LoggingApi.Middleware.CorrelationIdMiddleware.HeaderName]?.ToString()
        ?? HttpContext.TraceIdentifier;
}
