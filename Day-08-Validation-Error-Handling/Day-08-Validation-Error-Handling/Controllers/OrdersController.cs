using Day08.ValidationErrorHandling.DTOs;
using Day08.ValidationErrorHandling.Services;
using Microsoft.AspNetCore.Mvc;

namespace Day08.ValidationErrorHandling.Controllers;

[Route("api/v1/orders")]
public sealed class OrdersController(IOrderService service) : ApiControllerBase
{
    [HttpGet]
    public IActionResult Get([FromQuery] int page = 1, [FromQuery] int limit = 10) =>
        FromResult(service.GetAll(page, limit), items => Ok(items.Select(ToDto)));

    [HttpGet("{id:int:min(1)}")]
    public IActionResult GetById(int id) => FromResult(service.GetById(id), item => Ok(ToDto(item)));

    [HttpPost]
    public IActionResult Create([FromBody] CreateOrderRequest request) =>
        FromResult(service.Create(request), item => CreatedAtAction(nameof(GetById), new { id = item.Id }, ToDto(item)));

    [HttpPatch("{id:int:min(1)}/status")]
    public IActionResult UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request) =>
        FromResult(service.UpdateStatus(id, request.Status!.Value), item => Ok(ToDto(item)));

    private static OrderDto ToDto(Day08.ValidationErrorHandling.Models.Order item) =>
        new(item.Id, item.RestaurantId, item.TotalEtb, item.Status, item.CreatedAtUtc);
}
