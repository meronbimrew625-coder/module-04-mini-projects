using Day08.ValidationErrorHandling.DTOs;
using Day08.ValidationErrorHandling.Infrastructure;
using Day08.ValidationErrorHandling.Models;

namespace Day08.ValidationErrorHandling.Services;

public sealed class OrderService(IRestaurantService restaurants) : IOrderService
{
    private readonly List<Order> _orders = [];
    private readonly List<Product> _products =
    [
        new(1, "Doro Wat", 350m),
        new(2, "Injera", 70m),
        new(3, "Vegetable Pizza", 500m),
        new(4, "Shiro", 180m)
    ];
    private int _nextId = 1;

    public Result<IReadOnlyList<Order>> GetAll(int page, int limit)
    {
        if (page < 1) return Result<IReadOnlyList<Order>>.Failure("INVALID_PAGE", "Page must be at least 1.");
        if (limit is < 1 or > 100) return Result<IReadOnlyList<Order>>.Failure("INVALID_LIMIT", "Limit must be between 1 and 100.");
        return Result<IReadOnlyList<Order>>.Success(_orders.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * limit).Take(limit).ToList());
    }

    public Result<Order> GetById(int id)
    {
        var found = _orders.FirstOrDefault(x => x.Id == id);
        return found is null ? Result<Order>.Failure("ORDER_NOT_FOUND", $"Order {id} was not found.") : Result<Order>.Success(found);
    }

    public Result<Order> Create(CreateOrderRequest request)
    {
        var restaurant = restaurants.GetById(request.RestaurantId);
        if (!restaurant.IsSuccess)
            return Result<Order>.Failure(restaurant.ErrorCode!, restaurant.ErrorMessage!);

        var lines = new List<(Product Product, int Quantity)>();
        foreach (var line in request.Lines)
        {
            var product = _products.FirstOrDefault(x => x.Id == line.ProductId);
            if (product is null)
                return Result<Order>.Failure("PRODUCT_NOT_FOUND", $"Product {line.ProductId} was not found.");
            lines.Add((product, line.Quantity));
        }

        // Total is calculated from server-owned product prices and delivery fee.
        var total = lines.Sum(x => x.Product.UnitPriceEtb * x.Quantity) + restaurant.Value!.DeliveryFeeEtb;
        if (total > 1000000m)
            return Result<Order>.Failure("AMOUNT_LIMIT_EXCEEDED", "Calculated order total exceeds the permitted amount.");

        var created = new Order(_nextId++, request.RestaurantId, request.CustomerMobileNumber, total, OrderStatus.Pending, DateTime.UtcNow);
        _orders.Add(created);
        return Result<Order>.Success(created);
    }

    public Result<Order> UpdateStatus(int id, OrderStatus status)
    {
        var index = _orders.FindIndex(x => x.Id == id);
        if (index < 0) return Result<Order>.Failure("ORDER_NOT_FOUND", $"Order {id} was not found.");
        if (_orders[index].Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            return Result<Order>.Failure("ORDER_STATUS_FINAL", "A delivered or cancelled order cannot be changed.");
        var updated = _orders[index] with { Status = status };
        _orders[index] = updated;
        return Result<Order>.Success(updated);
    }
}
