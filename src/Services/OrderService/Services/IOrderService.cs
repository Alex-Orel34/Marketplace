using OrderService.Models;

namespace OrderService.Services;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(CreateOrderRequest request);
    Task<Order?> GetOrderByIdAsync(int id);
    Task<List<Order>> GetUserOrdersAsync(int userId);
    Task<List<Order>> GetAllOrdersAsync();
    Task<Order?> UpdateOrderStatusAsync(int id, UpdateOrderStatusRequest request);
    Task<bool> CancelOrderAsync(int id);
}

