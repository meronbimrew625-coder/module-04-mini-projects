using Day57RestApiDesign.DTOs;
using Day57RestApiDesign.Models;

namespace Day57RestApiDesign.Services;

public interface IOrderService
{
    PagedResult<OrderDto> GetOrders(int page, int limit);
    OrderDto? GetOrderById(int id);
    OrderDto? CreateOrder(CreateOrderRequest request);
    OrderDto? UpdateStatus(int id, OrderStatus status);
}
