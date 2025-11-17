using CartService.Models;
using CartService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CartService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetCart(int userId)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpPost("{userId}/items")]
    public async Task<IActionResult> AddToCart(int userId, [FromBody] AddToCartRequest request)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpPut("{userId}/items/{itemId}")]
    public async Task<IActionResult> UpdateCartItem(int userId, int itemId, [FromBody] UpdateCartItemRequest request)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpDelete("{userId}/items/{itemId}")]
    public async Task<IActionResult> RemoveFromCart(int userId, int itemId)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> ClearCart(int userId)
    {
        // TODO: Implement
        return Ok();
    }
}

