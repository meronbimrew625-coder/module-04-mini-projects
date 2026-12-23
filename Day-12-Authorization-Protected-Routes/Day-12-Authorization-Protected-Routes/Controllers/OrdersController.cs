using Day12Authorization.Authorization;
using Day12Authorization.Contracts;
using Day12Authorization.Data;
using Day12Authorization.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Day12Authorization.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
[Produces("application/json")]
public sealed class OrdersController(DemoData data, IAuthorizationService authorization) : ControllerBase
{
    /// <summary>Creates an order for the authenticated customer (demo endpoint).</summary>
    /// <response code="201">Order created.</response>
    /// <response code="401">No valid access token.</response>
    /// <response code="403">Caller is not a customer.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public IActionResult Create()
    {
        if (!User.IsInRole("Customer")) return Forbid();
        // Demo: the seed orders are read-only; use this endpoint to demonstrate role gating.
        return StatusCode(201, new { message = "Customer is permitted to create an order in this demo." });
    }

    /// <summary>Reads an order only when the caller owns or is assigned to it.</summary>
    /// <response code="200">Order returned.</response>
    /// <response code="401">No valid access token.</response>
    /// <response code="403">Order belongs to another account or restaurant.</response>
    /// <response code="404">Order does not exist.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = data.FindOrder(id);
        if (order is null) return NotFound();
        if (!await authorization.AuthorizeAsync(User, order, OrderOperations.Read)) return Forbid();
        return Ok(ToResponse(order));
    }

    /// <summary>Cancels an order only for its owning customer while it is still placed.</summary>
    /// <response code="204">Order cancelled.</response>
    /// <response code="401">No valid access token.</response>
    /// <response code="403">Caller does not own this cancellable order.</response>
    /// <response code="404">Order does not exist.</response>
    [HttpPatch("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id, CancelOrderRequest request)
    {
        var order = data.FindOrder(id);
        if (order is null) return NotFound();
        if (!await authorization.AuthorizeAsync(User, order, OrderOperations.Cancel)) return Forbid();
        order.Status = "Cancelled";
        return NoContent();
    }

    /// <summary>Updates an order status for its restaurant owner or assigned courier.</summary>
    /// <response code="204">Order status updated.</response>
    /// <response code="401">No valid access token.</response>
    /// <response code="403">Caller is not the owning restaurant or assigned courier.</response>
    /// <response code="404">Order does not exist.</response>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateOrderStatusRequest request)
    {
        var order = data.FindOrder(id);
        if (order is null) return NotFound();
        if (!await authorization.AuthorizeAsync(User, order, OrderOperations.UpdateStatus)) return Forbid();
        order.Status = request.Status;
        return NoContent();
    }

    private static OrderResponse ToResponse(Order order) =>
        new(order.Id, order.CustomerId, order.RestaurantId, order.CourierId, order.Status, order.TotalEtb);
}
