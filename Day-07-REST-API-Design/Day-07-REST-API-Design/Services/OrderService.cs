using Day07.RestApiDesign.DTOs;
using Day07.RestApiDesign.Models;

namespace Day07.RestApiDesign.Services;

public sealed class OrderService(IRestaurantService restaurants) : IOrderService
{
    private readonly List<Order> _orders =
    [
        new(1, 1, new[] { "Doro Wat", "Injera" }, 420m, OrderStatus.Accepted, DateTime.UtcNow.AddHours(-2)),
        new(2, 2, new[] { "Vegetable Pizza" }, 550m, OrderStatus.Pending, DateTime.UtcNow.AddHours(-1))
    ];
    private int _nextId = 3;

    public IReadOnlyList<Order> GetAll(OrderQuery query) =>
        _orders.OrderByDescending(o => o.CreatedAtUtc)
            .Skip((query.Page - 1) * query.Limit)
            .Take(query.Limit)
            .ToList();

    public int Count() => _orders.Count;
    public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public Order Create(CreateOrderRequest request)
    {
        var order = new Order(_nextId++, request.RestaurantId, request.Items!, request.TotalEtb,
            OrderStatus.Pending, DateTime.UtcNow);
        _orders.Add(order);
        return order;
    }

    public Order? UpdateStatus(int id, OrderStatus status)
    {
        var index = _orders.FindIndex(o => o.Id == id);
        if (index < 0) return null;
        var updated = _orders[index] with { Status = status };
        _orders[index] = updated;
        return updated;
    }

    public bool Delete(int id)
    {
        var order = GetById(id);
        return order is not null && _orders.Remove(order);
    }
}
