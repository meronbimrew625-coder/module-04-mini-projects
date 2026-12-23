using System.Collections.Concurrent;
using Day10.LoggingApi.Models;

namespace Day10.LoggingApi.Services;

/// <summary>In-memory demonstration service.</summary>
public sealed class InMemoryOrderService : IOrderService
{
    private readonly ConcurrentDictionary<Guid, OrderResponse> _orders = new();
    private readonly ILogger<InMemoryOrderService> _logger;

    public InMemoryOrderService(ILogger<InMemoryOrderService> logger) => _logger = logger;

    public IReadOnlyCollection<OrderResponse> GetAll()
    {
        _logger.LogInformation("Retrieved orders Count={OrderCount}", _orders.Count);
        return _orders.Values.OrderByDescending(x => x.CreatedAtUtc).ToArray();
    }

    public OrderResponse? GetById(Guid id)
    {
        var found = _orders.TryGetValue(id, out var order);
        _logger.LogInformation("Order lookup completed Found={Found}", found);
        return order;
    }

    public OrderResponse Create(CreateOrderRequest request)
    {
        var order = new OrderResponse(Guid.NewGuid(), request.CustomerName, request.RestaurantName,
            request.DeliveryArea, request.SubtotalEtb, "Received", DateTimeOffset.UtcNow);
        _orders[order.Id] = order;
        _logger.LogInformation("Order created OrderId={OrderId} Status={Status} SubtotalEtb={SubtotalEtb}",
            order.Id, order.Status, order.SubtotalEtb);
        return order;
    }
}
