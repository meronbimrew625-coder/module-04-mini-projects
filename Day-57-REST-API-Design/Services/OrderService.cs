using Day57RestApiDesign.DTOs;
using Day57RestApiDesign.Models;

namespace Day57RestApiDesign.Services;

public sealed class OrderService : IOrderService
{
    private readonly List<Order> _orders = [];
    private readonly IRestaurantService _restaurants;
    private int _nextId = 1;

    public OrderService(IRestaurantService restaurants) => _restaurants = restaurants;

    public PagedResult<OrderDto> GetOrders(int page, int limit)
    {
        page = Math.Max(1, page);
        limit = Math.Clamp(limit, 1, 50);
        var all = _orders.OrderByDescending(o => o.CreatedAtUtc).ToList();
        var items = all.Skip((page - 1) * limit).Take(limit).Select(ToDto).ToList();
        return new PagedResult<OrderDto>(items, page, limit, all.Count,
            all.Count == 0 ? 0 : (int)Math.Ceiling(all.Count / (double)limit));
    }

    public OrderDto? GetOrderById(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        return order is null ? null : ToDto(order);
    }

    public OrderDto? CreateOrder(CreateOrderRequest request)
    {
        if (_restaurants.GetRestaurantById(request.RestaurantId) is null)
            return null;

        var order = new Order
        {
            Id = _nextId++,
            RestaurantId = request.RestaurantId,
            CustomerName = request.CustomerName.Trim(),
            Items = request.Items,
            TotalEtb = request.TotalEtb,
            Status = OrderStatus.Pending
        };
        _orders.Add(order);
        return ToDto(order);
    }

    public OrderDto? UpdateStatus(int id, OrderStatus status)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null) return null;
        order.Status = status;
        return ToDto(order);
    }

    private static OrderDto ToDto(Order order) =>
        new(order.Id, order.RestaurantId, order.CustomerName, order.Items.ToArray(),
            order.TotalEtb, order.Status, order.CreatedAtUtc);
}
