using Day07.RestApiDesign.DTOs;
using Day07.RestApiDesign.Models;

namespace Day07.RestApiDesign.Services;

public interface IOrderService
{
    IReadOnlyList<Order> GetAll(OrderQuery query);
    int Count();
    Order? GetById(int id);
    Order Create(CreateOrderRequest request);
    Order? UpdateStatus(int id, OrderStatus status);
    bool Delete(int id);
}
