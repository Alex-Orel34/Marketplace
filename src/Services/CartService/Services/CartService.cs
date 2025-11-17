using CartService.Models;

namespace CartService.Services;

public class CartService : ICartService
{
    public Task<Cart> GetCartAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<CartItem> AddToCartAsync(int userId, AddToCartRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<CartItem?> UpdateCartItemAsync(int userId, int itemId, UpdateCartItemRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RemoveFromCartAsync(int userId, int itemId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ClearCartAsync(int userId)
    {
        throw new NotImplementedException();
    }
}

