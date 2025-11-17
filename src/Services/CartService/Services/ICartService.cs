using CartService.Models;

namespace CartService.Services;

public interface ICartService
{
    Task<Cart> GetCartAsync(int userId);
    Task<CartItem> AddToCartAsync(int userId, AddToCartRequest request);
    Task<CartItem?> UpdateCartItemAsync(int userId, int itemId, UpdateCartItemRequest request);
    Task<bool> RemoveFromCartAsync(int userId, int itemId);
    Task<bool> ClearCartAsync(int userId);
}

