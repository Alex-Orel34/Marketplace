using OrderService.Models;

namespace OrderService.Services;

public class OrderService : IOrderService
{
    public Task<Order> CreateOrderAsync(CreateOrderRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<Order?> GetOrderByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Order>> GetUserOrdersAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<List<Order>> GetAllOrdersAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Order?> UpdateOrderStatusAsync(int id, UpdateOrderStatusRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CancelOrderAsync(int id)
    {
        throw new NotImplementedException();
    }
}

