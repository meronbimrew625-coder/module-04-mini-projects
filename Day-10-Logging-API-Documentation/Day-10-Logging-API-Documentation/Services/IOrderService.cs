using Day10.LoggingApi.Models;

namespace Day10.LoggingApi.Services;

public interface IOrderService
{
    IReadOnlyCollection<OrderResponse> GetAll();
    OrderResponse? GetById(Guid id);
    OrderResponse Create(CreateOrderRequest request);
}
