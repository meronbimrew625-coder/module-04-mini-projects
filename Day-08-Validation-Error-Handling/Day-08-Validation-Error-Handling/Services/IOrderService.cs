using Day08.ValidationErrorHandling.DTOs;
using Day08.ValidationErrorHandling.Infrastructure;
using Day08.ValidationErrorHandling.Models;

namespace Day08.ValidationErrorHandling.Services;
public interface IOrderService
{
    Result<IReadOnlyList<Order>> GetAll(int page, int limit);
    Result<Order> GetById(int id);
    Result<Order> Create(CreateOrderRequest request);
    Result<Order> UpdateStatus(int id, OrderStatus status);
}
